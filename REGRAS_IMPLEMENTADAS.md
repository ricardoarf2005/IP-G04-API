# Regras de Segurança e Negócio Implementadas — AssetLog API

Este documento descreve em detalhe todas as regras de autorização, validação e integridade de negócio implementadas no backend (`AssetLog.Api`), explicando **o objetivo de cada regra**, **onde foi aplicada**, **como foi construída no código** e **que respostas HTTP devolve**.

---

## Ficheiros Alterados

| Ficheiro | Responsabilidade das alterações |
| :--- | :--- |
| `Services/UserService/TokenService.cs` | Inclusão da claim `"department"` no JWT. |
| `Program.cs` | Definição da política de autorização `"ItManager"` (`MANAGER` + `IT`). |
| `DTOs/EquipmentDto.cs` | Validação declarativa (`[Range]`) contra valores negativos de `Stock` e `MinStock`. |
| `Services/EquipmentService/IEquipmentService.cs` | Atualização da assinatura de `UpdateEquipment` com parâmetro `canModifyStock`. |
| `Services/EquipmentService/EquipmentService.cs` | Bloqueio de valores negativos de stock/minStock e restrição de edição de stock/minStock a Manager de IT. |
| `Controllers/EquipmentController.cs` | Proteção com `[Authorize]` / `[Authorize(Policy = "ItManager")]` e mapeamento de exceções para `400`/`403`/`404`. |
| `Services/OrderService/IOrderService.cs` | Atualização da assinatura de `MarkNotificationAsReadAsync` com `currentUserId`. |
| `Services/OrderService/OrderService.cs` | Máquina de estados completa, estados terminais imutáveis, comentários obrigatórios, validação de stock/datas e titularidade de notificações. |
| `Controllers/OrderController.cs` | Proteção com `[Authorize]` e validação de titularidade nos 3 endpoints de notificações. |
| `DTOs/Users/UserDtos.cs` | Validação declarativa (`[Required]`) de palavra-passe obrigatória em `CreateUserDto`. |
| `Services/UserService/UserServices.cs` | Validação de password não vazia e regras de contrato (`PERMANENT` vs `TEMPORARY`) para `EndDate`. |
| `Controllers/UserController.cs` | Bloqueio de auto-eliminação (`DELETE /api/users/{userId}`) e tratamento de erros de validação (`400`/`404`). |

---

## 1. Claim `department` no JWT e Política `"ItManager"`

### Objetivo
Permitir que o backend verifique o departamento do utilizador autenticado diretamente a partir do token JWT (sem consultas adicionais à base de dados), possibilitando restrições combinadas de **perfil (`Role`) + departamento (`Department`)**.

### Como foi implementado

1. **Emissão da claim no JWT** (`Services/UserService/TokenService.cs`, linhas 13–20):
   Foi adicionada a claim `"department"` ao array de claims geradas no método `Generate(User user)`:
   ```csharp
   var claims = new[]
   {
       new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
       new Claim(ClaimTypes.Name, user.Name),
       new Claim(ClaimTypes.Email, user.Email),
       new Claim(ClaimTypes.Role, user.Role.ToString()),
       new Claim("department", user.Department.ToString())
   };
   ```

2. **Política de autorização reutilizável** (`Program.cs`, linhas 56–59):
   Substituiu-se `AddAuthorization()` por `AddAuthorizationBuilder()` com a política `"ItManager"`, que exige em simultâneo a role `MANAGER` e a claim `"department"` igual a `"IT"`:
   ```csharp
   builder.Services.AddAuthorizationBuilder()
       .AddPolicy("ItManager", policy =>
           policy.RequireRole(RoleEnum.MANAGER.ToString())
                 .RequireClaim("department", DepartmentEnum.IT.ToString()));
   ```

> **Nota operacional:** tokens emitidos antes desta alteração não contêm a claim `"department"`. É necessário efetuar um novo `POST /api/auth/login` para obter um token válido para a política `"ItManager"`.

---

## 2. Controlo de Escrita em Equipamentos

### Objetivo
* Restringir `PUT /api/equipment/{id}/activate` e `PUT /api/equipment/{id}/deactivate` exclusivamente a **Manager de IT** (`role === 'MANAGER' && department === 'IT'`).
* Restringir qualquer alteração aos campos `stock` e `minStock` em `PUT /api/equipment/{id}` apenas a **Manager de IT**, continuando a permitir que outros perfis autorizados editem `name`, `description` ou `category` sem mexer no stock.

### Como foi implementado

1. **Ativar / Desativar equipamento** (`Controllers/EquipmentController.cs`, linhas 97–130):
   * Ambos os endpoints foram anotados com `[Authorize(Policy = "ItManager")]`.
   * Foi adicionado `try/catch (KeyNotFoundException)` para devolver `404 Not Found` quando o equipamento não existe.

2. **Proteção seletiva de `stock` e `minStock` na edição** (`Controllers/EquipmentController.cs`, linhas 57–85; `Services/EquipmentService/EquipmentService.cs`, linhas 45–61):
   * O endpoint `PUT /api/equipment/{id}` exige `[Authorize]` e avalia se o utilizador autenticado é Manager de IT a partir das claims do JWT:
     ```csharp
     var isItManager = User.IsInRole(RoleEnum.MANAGER.ToString()) &&
         string.Equals(User.FindFirstValue("department"), DepartmentEnum.IT.ToString(), StringComparison.OrdinalIgnoreCase);
     ```
   * Esse booleano (`canModifyStock`) é passado para `equipmentService.UpdateEquipment(id, updateDto, isItManager, cancellationToken)`.
   * No serviço, compara-se o valor enviado com o valor atual na base de dados:
     ```csharp
     var isChangingStock = updatedEquipment.Stock.HasValue && updatedEquipment.Stock.Value != equipment.Stock;
     var isChangingMinStock = updatedEquipment.MinStock.HasValue && updatedEquipment.MinStock.Value != equipment.MinStock;

     if (!canModifyStock && (isChangingStock || isChangingMinStock))
     {
         throw new UnauthorizedAccessException("Only an IT Manager can modify equipment stock or minimum stock.");
     }
     ```
   * **Decisão técnica:** comparar com `!= equipment.Stock` / `!= equipment.MinStock` garante compatibilidade com formulários de frontend que reenviam o objeto completo do equipamento (com `stock` e `minStock` inalterados) ao editar apenas nome/descrição/categoria, bloqueando estritamente qualquer modificação efetiva desses valores.
   * No controller, `UnauthorizedAccessException` é traduzida em `403 Forbidden`, `ArgumentException` em `400 Bad Request` e `KeyNotFoundException` em `404 Not Found`.

### Respostas HTTP esperadas
* Sem token JWT: `401 Unauthorized`.
* Utilizador não-IT ou não-Manager em `/activate`, `/deactivate`, ou a alterar `stock`/`minStock` no `PUT /api/equipment/{id}`: `403 Forbidden`.
* Equipamento inexistente: `404 Not Found`.

---

## 3. Notificações Próprias (Proteção contra IDOR)

### Objetivo
Garantir que nenhum utilizador consegue consultar ou marcar como lidas notificações pertencentes a outro colaborador nos 3 endpoints de notificações:
* `GET /api/order/notification/user/{userId}`
* `PUT /api/order/notification/{notificationId}/read`
* `PUT /api/order/notification/user/{userId}/read`

### Como foi implementado

1. **Extração do utilizador autenticado** (`Controllers/OrderController.cs`, linhas 212–216):
   Foi criado o método auxiliar `TryGetCurrentUserId(out int userId)` que lê `ClaimTypes.NameIdentifier` do JWT.

2. **Endpoints por `userId`** (`Controllers/OrderController.cs`, linhas 141–160 e 191–210):
   * Ambos exigem `[Authorize]`.
   * Se `TryGetCurrentUserId` falhar → devolve `401 Unauthorized`.
   * Se `userId != currentUserId` → devolve `403 Forbidden` antes de aceder ao serviço.

3. **Endpoint por `notificationId`** (`Controllers/OrderController.cs`, linhas 163–188; `Services/OrderService/OrderService.cs`, linhas 363–383):
   * O endpoint exige `[Authorize]` e passa `currentUserId` a `orderService.MarkNotificationAsReadAsync(notificationId, currentUserId, cancellationToken)`.
   * No `OrderService`, após carregar a notificação da base de dados:
     * Se não existir → retorna `null` (controller devolve `404 Not Found`).
     * Se `notification.UserId != currentUserId` → lança `UnauthorizedAccessException` (controller devolve `403 Forbidden`).
     * Apenas se pertencer ao próprio utilizador é marcada como `IsRead = true`.

---

## 4. Máquina de Estados dos Pedidos, Estados Terminais e Comentários Obrigatórios

### Objetivo
* Tornar os estados terminais (`CLOSED`, `REJECTED`, `RETURNREJECTED`) completamente imutáveis, bloqueando qualquer nova mudança de estado ou de data de entrega expectável.
* Fechar a matriz de transições do aprovador IT para impedir saltos inválidos (como `OPENED → ONGOING` sem descontar stock, retrocessos ou reabertura de pedidos fechados).
* Exigir comentário preenchido (não nulo nem espaços em branco) no cancelamento pelo requisitante, na rejeição de pedido e na rejeição de devolução.

### Como foi implementado

1. **Definição da matriz de transições e estados terminais** (`Services/OrderService/OrderService.cs`, linhas 14–25):
   ```csharp
   private static readonly Dictionary<StatusEnum, HashSet<StatusEnum>> AllowedItTransitions = new()
   {
       [StatusEnum.OPENED] = [StatusEnum.PENDING, StatusEnum.APPROVED, StatusEnum.REJECTED],
       [StatusEnum.PENDING] = [StatusEnum.APPROVED, StatusEnum.REJECTED],
       [StatusEnum.BLOCKED] = [StatusEnum.APPROVED, StatusEnum.REJECTED],
       [StatusEnum.APPROVED] = [StatusEnum.ONGOING, StatusEnum.CLOSED],
       [StatusEnum.ONGOING] = [StatusEnum.RETURNED],
       [StatusEnum.RETURNED] = [StatusEnum.CLOSED, StatusEnum.RETURNREJECTED]
   };

   private static bool IsTerminalStatus(StatusEnum status) =>
       status is StatusEnum.CLOSED or StatusEnum.REJECTED or StatusEnum.RETURNREJECTED;
   ```
   > **Nota:** `BLOCKED` não consta como destino manual na matriz porque é atribuído automaticamente quando o aprovador tenta transitar para `APPROVED` e não existe stock suficiente (lógica já existente nas linhas 188–210).

2. **Bloqueio de estados terminais** (`Services/OrderService/OrderService.cs`):
   * Em `UpdateOrderStatusAsync` (linhas 132–135): valida `if (IsTerminalStatus(previousStatus))` logo no início e lança `InvalidOperationException`.
   * Em `UpdateExpectedDeliveryDateAsync` (linhas 293–296): valida `if (IsTerminalStatus(order.Status))` e lança `InvalidOperationException`.

3. **Validação estrita das transições por ator** (`Services/OrderService/OrderService.cs`, linhas 137–184):
   * **Requisitante (`approver.Id == order.UserId`):** continua restrito a `OPENED | PENDING | BLOCKED → CLOSED`.
   * **Aprovador IT (`approver.Id != order.UserId`):** além das validações de departamento/perfil e exclusividade do aprovador atribuído, verifica:
     ```csharp
     if (!AllowedItTransitions.TryGetValue(previousStatus, out var allowedTargets) ||
         !allowedTargets.Contains(targetStatus))
     {
         throw new InvalidOperationException($"Transição de estado inválida de {previousStatus} para {targetStatus}.");
     }
     ```

4. **Comentário obrigatório** (`Services/OrderService/OrderService.cs`, linhas 148–151 e 172–180):
   * Cancelamento pelo requisitante (`isRequesterCancelling && targetStatus == CLOSED`): exige `!string.IsNullOrWhiteSpace(request.Comments)`.
   * Rejeição de pedido (`targetStatus == REJECTED`): exige `!string.IsNullOrWhiteSpace(request.Comments)`.
   * Rejeição de devolução (`targetStatus == RETURNREJECTED`): exige `!string.IsNullOrWhiteSpace(request.Comments)`.
   * Em falha, lança `ArgumentException`, devolvida pelo `OrderController` como `400 Bad Request`.

---

## 5. Validações de Catálogo, Stock e Datas de Pedidos

### 5.1 Equipamentos sem valores negativos (`stock >= 0`, `minStock >= 0`)

* **Camada de DTO** (`DTOs/EquipmentDto.cs`, linhas 24–27 e 36–39):
  Adicionado `[Range(0, int.MaxValue)]` em `MinStock` e `Stock` tanto em `CreateEquipmentDto` como em `UpdateEquipmentDto` (em propriedades `int?`, o `[Range]` só valida quando o valor é fornecido, permitindo omissão).
* **Camada de Serviço** (`Services/EquipmentService/EquipmentService.cs`, linhas 17–24 e 63–70):
  Adicionadas validações defensivas explícitas (`< 0` → `ArgumentException`) tanto em `CreateEquipment` como em `UpdateEquipment`, mantendo também a regra `Stock >= MinStock` na criação.

### 5.2 Bloqueio de pedidos com equipamentos fora de stock (`stock <= 0`)

* **Em `OrderService.CreateOrderAsync`** (`Services/OrderService/OrderService.cs`, linhas 86–90):
  Imediatamente após a verificação de equipamentos inativos, verifica se algum equipamento solicitado tem `Stock <= 0`:
  ```csharp
  var outOfStockEquipments = equipments.Where(e => e.Stock <= 0).ToList();
  if (outOfStockEquipments.Count > 0)
  {
      throw new InvalidOperationException($"Cannot order out-of-stock equipment(s): {string.Join(", ", outOfStockEquipments.Select(e => e.Name))}.");
  }
  ```
  Devolve `400 Bad Request` listando os equipamentos sem stock.

### 5.3 Validação de `expectedDeliveryDate >= data atual`

* **Na criação de pedido (`POST /api/order`)** (`Services/OrderService/OrderService.cs`, linhas 92–96):
  ```csharp
  var now = DateTime.UtcNow;
  if (request.ExpectedDeliveryDate.HasValue && request.ExpectedDeliveryDate.Value.Date < now.Date)
  {
      throw new ArgumentException("A data de entrega expectável não pode ser anterior à data atual.");
  }
  ```
  Se omitida, mantém o comportamento por omissão de `now.AddDays(7)`.

* **Na alteração da data expectável (`PUT /api/order/{id}/expected-delivery-date`)** (`Services/OrderService/OrderService.cs`, linhas 317–321):
  ```csharp
  var now = DateTime.UtcNow;
  if (request.ExpectedDeliveryDate.Date < now.Date)
  {
      throw new ArgumentException("A nova data de entrega expectável não pode ser anterior à data atual.");
  }
  ```
* **Decisão técnica:** a comparação é feita ao nível da data civil (`.Date < now.Date`) para que pedidos com data igual ao dia atual enviados por um `<input type="date">` (ex.: `2026-12-03T00:00:00`) sejam aceites, enquanto qualquer dia anterior é rejeitado com `400 Bad Request`.

---

## 6. Validações de Utilizadores e Contratos (`POST/PUT/DELETE /api/users`)

### 6.1 Auto-eliminação proibida (`DELETE /api/users/{userId}`)

* **Implementação** (`Controllers/UserController.cs`, linhas 105–123):
  Antes de chamar `userService.DeleteUser(userId)`, o controller extrai o `Id` do utilizador autenticado da claim `ClaimTypes.NameIdentifier` e compara com o `userId` da rota:
  ```csharp
  var currentUserClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
  if (int.TryParse(currentUserClaim, out int currentUserId) && currentUserId == userId)
  {
      return BadRequest(new { message = "Não pode eliminar a sua própria conta." });
  }
  ```
  Adicionalmente, `CreateUser`, `UpdateUser` e `DeleteUser` passaram a tratar `ArgumentException`, `InvalidOperationException` (`400 Bad Request`) e `KeyNotFoundException` (`404 Not Found`), evitando respostas `500 Internal Server Error` em erros de validação.

### 6.2 Palavra-passe obrigatória na criação (`POST /api/users`)

* **Camada de DTO** (`DTOs/Users/UserDtos.cs`, linha 24):
  Adicionado `[Required(AllowEmptyStrings = false, ErrorMessage = "A palavra-passe é obrigatória.")]` em `CreateUserDto.Password`.
* **Camada de Serviço** (`Services/UserService/UserServices.cs`, linhas 25–28):
  Validação defensiva `if (string.IsNullOrWhiteSpace(dto.Password))` para impedir palavras-passe compostas apenas por espaços em branco antes do hash com BCrypt.

### 6.3 Regras de contrato (`PERMANENT` vs `TEMPORARY`)

* **Implementação** (`Services/UserService/UserServices.cs`, linhas 36–39, 62–65 e 86–118):
  Foi criado o método auxiliar `ResolveContractEndDate(TypeOfContractEnum typeOfContract, DateTime? endDate)`, aplicado após a regra existente que força `TRAINEE → TEMPORARY`, tanto na criação (`CreateUser`) como na edição (`UpdateUser`):
  ```csharp
  private static DateTime ResolveContractEndDate(TypeOfContractEnum typeOfContract, DateTime? endDate)
  {
      if (typeOfContract == TypeOfContractEnum.PERMANENT)
      {
          return DateTime.MaxValue;
      }

      if (!endDate.HasValue || endDate.Value == default || endDate.Value == DateTime.MaxValue)
      {
          throw new ArgumentException("Contratos temporários exigem uma data de fim (endDate) obrigatória e válida.");
      }

      return endDate.Value;
  }
  ```
* **Mapeamento na resposta (`MapToUserDto`, linhas 101–118):**
  ```csharp
  DateTime? dtoEndDate = user.TypeOfContract == TypeOfContractEnum.PERMANENT
      ? null
      : (user.EndDate == default || user.EndDate == DateTime.MaxValue ? null : user.EndDate);
  ```
* **Decisão técnica:** como a coluna `Users.EndDate` na base de dados MySQL está definida como `NOT NULL` (`DateTime` em `Models/User.cs`), optou-se por guardar o valor sentinela `DateTime.MaxValue` internamente para contratos `PERMANENT` e devolver sempre `endDate: null` no `UserDto` da API. Desta forma, a regra é garantida em todos os endpoints sem exigir migração imediata da base de dados.

---

## Guia Rápido de Verificação (Swagger / Postman)

1. **Login e Claim:** fazer `POST /api/auth/login` com um `MANAGER` de `IT` (ex.: `admin@example.com` / `123`) e outro utilizador (ex.: `joana_araujo@natixis.com`, IT `EMPLOYEE`, ou `ricardo_fernandes@natixis.com`, HR `EMPLOYEE`).
2. **Equipamentos:**
   * Tentar `PUT /api/equipment/{id}/deactivate` com `EMPLOYEE` de IT → deve devolver **`403`**.
   * Tentar `PUT /api/equipment/{id}` com `EMPLOYEE` de IT alterando `stock` → deve devolver **`403`**; alterando apenas `description` → **`200`**.
   * Tentar `POST /api/equipment` ou `PUT /api/equipment/{id}` com `stock: -1` ou `minStock: -1` → deve devolver **`400`**.
3. **Notificações:**
   * Autenticado como utilizador A, chamar `GET /api/order/notification/user/{idUtilizadorB}` → deve devolver **`403`**.
   * Chamar `PUT /api/order/notification/{idNotificacaoDeB}/read` → deve devolver **`403`**.
4. **Pedidos:**
   * `POST /api/order` com equipamento de `stock = 0` → **`400`**.
   * `POST /api/order` ou `PUT /api/order/{id}/expected-delivery-date` com data de ontem → **`400`**.
   * `PUT /api/order/{id}/status` de `OPENED` diretamente para `ONGOING` → **`400`**.
   * `PUT /api/order/{id}/status` para `REJECTED` (ou cancelamento para `CLOSED`) sem `comments` → **`400`**.
   * Alterar estado ou data expectável de um pedido já em `CLOSED`, `REJECTED` ou `RETURNREJECTED` → **`400`**.
5. **Utilizadores:**
   * `DELETE /api/users/{meuProprioId}` → **`400`**.
   * `POST /api/users` com `password: ""` ou `"   "` → **`400`**.
   * `POST /api/users` ou `PUT /api/users/{id}` com `typeOfContract: "TEMPORARY"` e `endDate: null` → **`400`**.
   * `POST /api/users` ou `PUT /api/users/{id}` com `typeOfContract: "PERMANENT"` e uma `endDate` preenchida → devolve **`endDate: null`**.
