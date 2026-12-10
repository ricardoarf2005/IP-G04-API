-- ============================================================================
-- AssetLog (IP-G04-API) - Script Completo de Dados Mock Realistas (OLTP + OLAP)
-- ============================================================================
-- Objetivo:
--   1. Limpar (TRUNCATE) TODOS os dados atuais da BD, incluindo Users (reset IDs).
--   2. Recriar obrigatoriamente os 5 utilizadores base (admin, Ricardo, Beatriz,
--      Joana, Francisca) com os seus roles e departamentos originais + 10 novos
--      utilizadores de todos os departamentos (incluindo IT), todos com password
--      "123" em hash BCrypt (total: 15 utilizadores nos 6 departamentos).
--   3. Popular a BD com 44 pedidos realistas dispersos entre 01/10/2026 e
--      04/12/2026, respeitando 100% das regras de negócio da API.
--   4. Recarregar automaticamente o Star Schema OLAP (CALL sp_refresh_olap()).
--
-- Pré-requisitos:
--   1. Ter as migrations aplicadas (incluindo a coluna Trackings.UserId).
--   2. Executar Data/Olap/sp_refresh_olap.sql (para criar sp_refresh_olap).
--
-- Compatível com MariaDB 10.4+ (XAMPP) e MySQL 8.0+ (Workbench).
-- ============================================================================

SET NAMES utf8mb4;

-- ----------------------------------------------------------------------------
-- 1. Limpar TODOS os dados atuais da BD (incluindo Users) e resetar IDs
-- ----------------------------------------------------------------------------
SET FOREIGN_KEY_CHECKS = 0;

TRUNCATE TABLE `fact_order_items`;
TRUNCATE TABLE `fact_orders`;
TRUNCATE TABLE `dim_equipment`;
TRUNCATE TABLE `dim_user`;
TRUNCATE TABLE `dim_date`;
TRUNCATE TABLE `dim_department`;
TRUNCATE TABLE `dim_order_status`;
TRUNCATE TABLE `dim_return_condition`;

TRUNCATE TABLE `StockNotifications`;
TRUNCATE TABLE `Trackings`;
TRUNCATE TABLE `OrderItems`;
TRUNCATE TABLE `Orders`;
TRUNCATE TABLE `Equipments`;
TRUNCATE TABLE `Users`;

SET FOREIGN_KEY_CHECKS = 1;

START TRANSACTION;

-- ----------------------------------------------------------------------------
-- 2. Utilizadores (15 users nos 6 departamentos — todos com password "123")
--    Enums:
--      RoleEnum:       0=TRAINEE, 1=EMPLOYEE, 2=MANAGER
--      DepartmentEnum: 0=IT, 1=DEV, 2=HR, 3=ACCOUNTING, 4=SALES, 5=MARKETING
--      TypeOfContract: 0=TEMPORARY, 1=PERMANENT
--    Regras respeitadas:
--      - TRAINEE tem sempre TypeOfContract = 0 (TEMPORARY)
--      - PERMANENT guarda EndDate = '9999-12-31 23:59:59' (DTO devolve null)
--      - TEMPORARY guarda EndDate obrigatória e futura válida
--      - Utilizadores obrigatórios (Ricardo, Beatriz, Joana, Francisca + admin)
--        mantêm exatamente os seus roles e departamentos originais.
-- ----------------------------------------------------------------------------
SET @pwd_123 = '$2a$11$iq1RgmCAFIv4y.n/alDo6Oiyk8Qi5Nz9mT4ht3GworvfqZ7IDtNkm';

-- 5 utilizadores base (Program.cs)
INSERT INTO `Users` (`Name`, `Email`, `Role`, `PasswordHash`, `Department`, `IsActive`, `EndDate`, `TypeOfContract`) VALUES
('admin', 'admin@example.com', 2, @pwd_123, 0, 1, '9999-12-31 23:59:59', 1);
SET @u_admin = LAST_INSERT_ID();

INSERT INTO `Users` (`Name`, `Email`, `Role`, `PasswordHash`, `Department`, `IsActive`, `EndDate`, `TypeOfContract`) VALUES
('Ricardo Fernandes', 'ricardo_fernandes@natixis.com', 1, @pwd_123, 2, 1, '9999-12-31 23:59:59', 1);
SET @u_ricardo = LAST_INSERT_ID();

INSERT INTO `Users` (`Name`, `Email`, `Role`, `PasswordHash`, `Department`, `IsActive`, `EndDate`, `TypeOfContract`) VALUES
('Beatriz Neves', 'beatriz_neves@natixis.com', 2, @pwd_123, 0, 1, '9999-12-31 23:59:59', 1);
SET @u_beatriz = LAST_INSERT_ID();

INSERT INTO `Users` (`Name`, `Email`, `Role`, `PasswordHash`, `Department`, `IsActive`, `EndDate`, `TypeOfContract`) VALUES
('Joana Araújo', 'joana_araujo@natixis.com', 1, @pwd_123, 0, 1, '9999-12-31 23:59:59', 1);
SET @u_joana = LAST_INSERT_ID();

INSERT INTO `Users` (`Name`, `Email`, `Role`, `PasswordHash`, `Department`, `IsActive`, `EndDate`, `TypeOfContract`) VALUES
('Francisca Andrade', 'francisca_andrade@natixis.com', 0, @pwd_123, 1, 1, '2027-06-30 00:00:00', 0);
SET @u_francisca = LAST_INSERT_ID();

-- Novos utilizadores de IT (Department = 0)
INSERT INTO `Users` (`Name`, `Email`, `Role`, `PasswordHash`, `Department`, `IsActive`, `EndDate`, `TypeOfContract`) VALUES
('André Ferreira', 'andre_ferreira@natixis.com', 1, @pwd_123, 0, 1, '9999-12-31 23:59:59', 1);
SET @u_andre = LAST_INSERT_ID();

INSERT INTO `Users` (`Name`, `Email`, `Role`, `PasswordHash`, `Department`, `IsActive`, `EndDate`, `TypeOfContract`) VALUES
('Rafael Mendes', 'rafael_mendes@natixis.com', 0, @pwd_123, 0, 1, '2027-05-31 00:00:00', 0);
SET @u_rafael = LAST_INSERT_ID();

-- Novos utilizadores de DEV (Department = 1)
INSERT INTO `Users` (`Name`, `Email`, `Role`, `PasswordHash`, `Department`, `IsActive`, `EndDate`, `TypeOfContract`) VALUES
('Tiago Silva', 'tiago_silva@natixis.com', 2, @pwd_123, 1, 1, '9999-12-31 23:59:59', 1);
SET @u_tiago = LAST_INSERT_ID();

INSERT INTO `Users` (`Name`, `Email`, `Role`, `PasswordHash`, `Department`, `IsActive`, `EndDate`, `TypeOfContract`) VALUES
('Inês Costa', 'ines_costa@natixis.com', 1, @pwd_123, 1, 1, '9999-12-31 23:59:59', 1);
SET @u_ines = LAST_INSERT_ID();

-- Novos utilizadores de ACCOUNTING (Department = 3)
INSERT INTO `Users` (`Name`, `Email`, `Role`, `PasswordHash`, `Department`, `IsActive`, `EndDate`, `TypeOfContract`) VALUES
('Diogo Martins', 'diogo_martins@natixis.com', 2, @pwd_123, 3, 1, '9999-12-31 23:59:59', 1);
SET @u_diogo = LAST_INSERT_ID();

INSERT INTO `Users` (`Name`, `Email`, `Role`, `PasswordHash`, `Department`, `IsActive`, `EndDate`, `TypeOfContract`) VALUES
('Sofia Pereira', 'sofia_pereira@natixis.com', 1, @pwd_123, 3, 1, '2027-06-30 00:00:00', 0);
SET @u_sofia = LAST_INSERT_ID();

-- Novos utilizadores de SALES (Department = 4)
INSERT INTO `Users` (`Name`, `Email`, `Role`, `PasswordHash`, `Department`, `IsActive`, `EndDate`, `TypeOfContract`) VALUES
('Miguel Oliveira', 'miguel_oliveira@natixis.com', 2, @pwd_123, 4, 1, '9999-12-31 23:59:59', 1);
SET @u_miguel = LAST_INSERT_ID();

INSERT INTO `Users` (`Name`, `Email`, `Role`, `PasswordHash`, `Department`, `IsActive`, `EndDate`, `TypeOfContract`) VALUES
('Catarina Rocha', 'catarina_rocha@natixis.com', 1, @pwd_123, 4, 1, '2027-03-31 00:00:00', 0);
SET @u_catarina = LAST_INSERT_ID();

-- Novos utilizadores de MARKETING (Department = 5)
INSERT INTO `Users` (`Name`, `Email`, `Role`, `PasswordHash`, `Department`, `IsActive`, `EndDate`, `TypeOfContract`) VALUES
('Pedro Sousa', 'pedro_sousa@natixis.com', 2, @pwd_123, 5, 1, '9999-12-31 23:59:59', 1);
SET @u_pedro = LAST_INSERT_ID();

INSERT INTO `Users` (`Name`, `Email`, `Role`, `PasswordHash`, `Department`, `IsActive`, `EndDate`, `TypeOfContract`) VALUES
('Mariana Almeida', 'mariana_almeida@natixis.com', 0, @pwd_123, 5, 1, '2027-08-31 00:00:00', 0);
SET @u_mariana = LAST_INSERT_ID();

-- Nomes para mensagens de notificação
SET @n_admin     = 'admin';
SET @n_ricardo   = 'Ricardo Fernandes';
SET @n_beatriz   = 'Beatriz Neves';
SET @n_joana     = 'Joana Araújo';
SET @n_francisca = 'Francisca Andrade';
SET @n_andre     = 'André Ferreira';
SET @n_rafael    = 'Rafael Mendes';
SET @n_tiago     = 'Tiago Silva';
SET @n_ines      = 'Inês Costa';
SET @n_diogo     = 'Diogo Martins';
SET @n_sofia     = 'Sofia Pereira';
SET @n_miguel    = 'Miguel Oliveira';
SET @n_catarina  = 'Catarina Rocha';
SET @n_pedro     = 'Pedro Sousa';
SET @n_mariana   = 'Mariana Almeida';

-- ----------------------------------------------------------------------------
-- 3. Equipamentos (todas as 7 categorias 0..6, Stock inicial >= MinStock >= 0)
--    CategoryEnum: 0=PERIPHERALS, 1=MONITORS, 2=AUDIO, 3=LAPTOPS,
--                  4=SMARTPHONES, 5=CONECTIVITY, 6=OTHERS
-- ----------------------------------------------------------------------------
INSERT INTO `Equipments` (`Name`, `Description`, `Category`, `IsActive`, `MinStock`, `Stock`) VALUES
('Rato Logitech MX Master 3S', 'Rato ergonómico sem fios Bluetooth/USB-C com sensor 8000 DPI', 0, 1, 4, 24);
SET @eq_rato = LAST_INSERT_ID();

INSERT INTO `Equipments` (`Name`, `Description`, `Category`, `IsActive`, `MinStock`, `Stock`) VALUES
('Teclado Mecânico Dell KB700', 'Teclado sem fios multi-dispositivo layout PT-PT', 0, 1, 4, 18);
SET @eq_teclado = LAST_INSERT_ID();

INSERT INTO `Equipments` (`Name`, `Description`, `Category`, `IsActive`, `MinStock`, `Stock`) VALUES
('Webcam Logitech Brio 4K', 'Webcam 4K Ultra HD com microfone duplo para videoconferência', 0, 1, 3, 12);
SET @eq_webcam = LAST_INSERT_ID();

INSERT INTO `Equipments` (`Name`, `Description`, `Category`, `IsActive`, `MinStock`, `Stock`) VALUES
('Monitor Dell UltraSharp 27"', 'Monitor IPS QHD 27 polegadas com hub USB-C 90W', 1, 1, 3, 18);
SET @eq_mon27 = LAST_INSERT_ID();

INSERT INTO `Equipments` (`Name`, `Description`, `Category`, `IsActive`, `MinStock`, `Stock`) VALUES
('Monitor Samsung ViewFinity 32"', 'Monitor 4K UHD 32 polegadas ergonomicamente ajustável', 1, 1, 2, 12);
SET @eq_mon32 = LAST_INSERT_ID();

INSERT INTO `Equipments` (`Name`, `Description`, `Category`, `IsActive`, `MinStock`, `Stock`) VALUES
('Auscultadores Sony WH-1000XM5', 'Auscultadores Bluetooth com cancelamento ativo de ruído', 2, 1, 3, 14);
SET @eq_sony = LAST_INSERT_ID();

INSERT INTO `Equipments` (`Name`, `Description`, `Category`, `IsActive`, `MinStock`, `Stock`) VALUES
('Headset Jabra Evolve2 65', 'Headset profissional certificado Microsoft Teams com dongle USB', 2, 1, 4, 18);
SET @eq_jabra = LAST_INSERT_ID();

INSERT INTO `Equipments` (`Name`, `Description`, `Category`, `IsActive`, `MinStock`, `Stock`) VALUES
('Portátil Lenovo ThinkPad X1 Carbon', 'Intel Core Ultra 7, 32GB RAM, 1TB SSD, 14" WUXGA', 3, 1, 3, 16);
SET @eq_lenovo = LAST_INSERT_ID();

INSERT INTO `Equipments` (`Name`, `Description`, `Category`, `IsActive`, `MinStock`, `Stock`) VALUES
('Portátil MacBook Pro 14" M3', 'Apple M3 Pro, 18GB RAM, 512GB SSD, layout PT', 3, 1, 2, 6);
SET @eq_macbook = LAST_INSERT_ID();

INSERT INTO `Equipments` (`Name`, `Description`, `Category`, `IsActive`, `MinStock`, `Stock`) VALUES
('iPhone 15 Pro 256GB', 'Smartphone corporativo 256GB com eSIM e gestão MDM', 4, 1, 2, 5);
SET @eq_iphone = LAST_INSERT_ID();

INSERT INTO `Equipments` (`Name`, `Description`, `Category`, `IsActive`, `MinStock`, `Stock`) VALUES
('Samsung Galaxy S24 Enterprise', 'Smartphone Android Enterprise 256GB com Knox Suite', 4, 1, 2, 10);
SET @eq_galaxy = LAST_INSERT_ID();

INSERT INTO `Equipments` (`Name`, `Description`, `Category`, `IsActive`, `MinStock`, `Stock`) VALUES
('Docking Station HP Thunderbolt G4', 'Dock USB-C/Thunderbolt 4 com alimentação 120W e RJ45', 5, 1, 3, 16);
SET @eq_dock = LAST_INSERT_ID();

INSERT INTO `Equipments` (`Name`, `Description`, `Category`, `IsActive`, `MinStock`, `Stock`) VALUES
('Carregador USB-C HP 65W', 'Adaptador de corrente USB-C universal 65W original', 5, 1, 5, 22);
SET @eq_charger = LAST_INSERT_ID();

INSERT INTO `Equipments` (`Name`, `Description`, `Category`, `IsActive`, `MinStock`, `Stock`) VALUES
('Cabo USB-C 2m 100W', 'Cabo trançado USB-C para USB-C Power Delivery 100W', 5, 1, 6, 30);
SET @eq_cable = LAST_INSERT_ID();

INSERT INTO `Equipments` (`Name`, `Description`, `Category`, `IsActive`, `MinStock`, `Stock`) VALUES
('Mochila Executiva Samsonite 15.6"', 'Mochila acolchoada resistente à água para portátil até 15.6"', 6, 1, 3, 14);
SET @eq_backpack = LAST_INSERT_ID();

-- Equipamento inativo (sem pedidos, respeitando a regra de catálogo)
INSERT INTO `Equipments` (`Name`, `Description`, `Category`, `IsActive`, `MinStock`, `Stock`) VALUES
('Suporte Ergonómico Alumínio (Descontinuado)', 'Modelo antigo substituído por braços articulados', 6, 0, 2, 2);
SET @eq_inactive = LAST_INSERT_ID();

-- ============================================================================
-- 4. 44 ORDERS CRONOLÓGICAS (01/10/2026 a 04/12/2026) — TODOS OS 6 DEPARTAMENTOS
--    Aprovadores IT válidos (Department=0, Role IN (1,2)):
--      admin, Beatriz Neves, Joana Araújo, André Ferreira (nunca auto-aprovação)
--    Rafael Mendes é IT Trainee -> apenas requisitante (nunca aprovador!)
--    StatusEnum: 0=OPENED, 1=PENDING, 2=APPROVED, 3=ONGOING, 4=REJECTED,
--                5=BLOCKED, 6=RETURNED, 7=RETURNREJECTED, 8=CLOSED
-- ============================================================================

-- ==================== OUTUBRO 2026 (15 pedidos) =============================

-- Order 1 | 2026-10-01 | HR (Ricardo) | Beatriz | CLOSED (devolvido bom estado)
INSERT INTO `Orders` (`UserId`, `ApproverId`, `CreationDate`, `Status`, `ExpectedDeliveryDate`)
VALUES (@u_ricardo, @u_beatriz, '2026-10-01 09:00:00', 8, '2026-10-06 09:00:00');
SET @o1 = LAST_INSERT_ID();
INSERT INTO `OrderItems` (`OrderId`, `EquipmentId`, `Quantity`) VALUES
(@o1, @eq_lenovo, 1), (@o1, @eq_rato, 1), (@o1, @eq_backpack, 1);
INSERT INTO `Trackings` (`UserId`, `ApproverId`, `OrderId`, `Date`, `Status`, `Comments`, `IsRead`, `NotificationMessage`) VALUES
(@u_ricardo, @u_beatriz, @o1, '2026-10-01 10:00:00', 1, 'Pedido em análise pela equipa de IT.', 1, CONCAT('Order #', @o1, ' status updated to PENDING by ', @n_beatriz, '.')),
(@u_ricardo, @u_beatriz, @o1, '2026-10-01 13:30:00', 2, 'Stock confirmado e reservado.', 1, CONCAT('Order #', @o1, ' status updated to APPROVED by ', @n_beatriz, '.')),
(@u_ricardo, @u_beatriz, @o1, '2026-10-02 10:15:00', 3, 'Entregue no posto de trabalho.', 1, CONCAT('Order #', @o1, ' status updated to ONGOING by ', @n_beatriz, '.')),
(@u_ricardo, @u_beatriz, @o1, '2026-10-23 16:00:00', 6, 'Devolvido após campanha de recrutamento.', 1, CONCAT('Order #', @o1, ' items were returned and status updated to RETURNED by ', @n_beatriz, '.')),
(@u_ricardo, @u_beatriz, @o1, '2026-10-26 09:30:00', 8, 'Verificado em bom estado. Stock reposto.', 1, CONCAT('Order #', @o1, ' items were verified in good condition, stock replenished, and status updated to CLOSED by ', @n_beatriz, '.'));

-- Order 2 | 2026-10-03 (Sáb) | ACCOUNTING (Sofia) | Joana | CLOSED (devolvido bom estado)
INSERT INTO `Orders` (`UserId`, `ApproverId`, `CreationDate`, `Status`, `ExpectedDeliveryDate`)
VALUES (@u_sofia, @u_joana, '2026-10-03 11:00:00', 8, '2026-10-09 11:00:00');
SET @o2 = LAST_INSERT_ID();
INSERT INTO `OrderItems` (`OrderId`, `EquipmentId`, `Quantity`) VALUES
(@o2, @eq_mon27, 1), (@o2, @eq_dock, 1), (@o2, @eq_cable, 2);
INSERT INTO `Trackings` (`UserId`, `ApproverId`, `OrderId`, `Date`, `Status`, `Comments`, `IsRead`, `NotificationMessage`) VALUES
(@u_sofia, @u_joana, @o2, '2026-10-05 09:30:00', 2, 'Aprovado na segunda-feira para fecho contabilístico Q3.', 1, CONCAT('Order #', @o2, ' status updated to APPROVED by ', @n_joana, '.')),
(@u_sofia, @u_joana, @o2, '2026-10-06 14:00:00', 3, 'Instalado na sala de Contabilidade.', 1, CONCAT('Order #', @o2, ' status updated to ONGOING by ', @n_joana, '.')),
(@u_sofia, @u_joana, @o2, '2026-10-30 15:30:00', 6, 'Devolvido após auditoria trimestral.', 1, CONCAT('Order #', @o2, ' items were returned and status updated to RETURNED by ', @n_joana, '.')),
(@u_sofia, @u_joana, @o2, '2026-11-02 10:00:00', 8, 'Tudo limpo e funcional.', 1, CONCAT('Order #', @o2, ' items were verified in good condition, stock replenished, and status updated to CLOSED by ', @n_joana, '.'));

-- Order 3 | 2026-10-05 | IT (André Ferreira) | Beatriz | CLOSED (devolvido bom estado)
INSERT INTO `Orders` (`UserId`, `ApproverId`, `CreationDate`, `Status`, `ExpectedDeliveryDate`)
VALUES (@u_andre, @u_beatriz, '2026-10-05 09:30:00', 8, '2026-10-09 09:30:00');
SET @o3 = LAST_INSERT_ID();
INSERT INTO `OrderItems` (`OrderId`, `EquipmentId`, `Quantity`) VALUES
(@o3, @eq_lenovo, 1), (@o3, @eq_dock, 1);
INSERT INTO `Trackings` (`UserId`, `ApproverId`, `OrderId`, `Date`, `Status`, `Comments`, `IsRead`, `NotificationMessage`) VALUES
(@u_andre, @u_beatriz, @o3, '2026-10-05 11:00:00', 2, 'Aprovado para migração de servidores no datacenter.', 1, CONCAT('Order #', @o3, ' status updated to APPROVED by ', @n_beatriz, '.')),
(@u_andre, @u_beatriz, @o3, '2026-10-06 09:00:00', 3, 'Levantado pelo técnico IT.', 1, CONCAT('Order #', @o3, ' status updated to ONGOING by ', @n_beatriz, '.')),
(@u_andre, @u_beatriz, @o3, '2026-10-27 15:00:00', 6, 'Migração concluída, material devolvido.', 1, CONCAT('Order #', @o3, ' items were returned and status updated to RETURNED by ', @n_beatriz, '.')),
(@u_andre, @u_beatriz, @o3, '2026-10-28 09:30:00', 8, 'Inspecionado sem anomalias.', 1, CONCAT('Order #', @o3, ' items were verified in good condition, stock replenished, and status updated to CLOSED by ', @n_beatriz, '.'));

-- Order 4 | 2026-10-06 | IT (Joana) | admin | CLOSED (devolvido bom estado)
INSERT INTO `Orders` (`UserId`, `ApproverId`, `CreationDate`, `Status`, `ExpectedDeliveryDate`)
VALUES (@u_joana, @u_admin, '2026-10-06 10:00:00', 8, '2026-10-12 10:00:00');
SET @o4 = LAST_INSERT_ID();
INSERT INTO `OrderItems` (`OrderId`, `EquipmentId`, `Quantity`) VALUES
(@o4, @eq_webcam, 1), (@o4, @eq_jabra, 1);
INSERT INTO `Trackings` (`UserId`, `ApproverId`, `OrderId`, `Date`, `Status`, `Comments`, `IsRead`, `NotificationMessage`) VALUES
(@u_joana, @u_admin, @o4, '2026-10-06 11:15:00', 1, 'A aguardar validação.', 1, CONCAT('Order #', @o4, ' status updated to PENDING by ', @n_admin, '.')),
(@u_joana, @u_admin, @o4, '2026-10-06 15:00:00', 2, 'Aprovado para sessões remotas.', 1, CONCAT('Order #', @o4, ' status updated to APPROVED by ', @n_admin, '.')),
(@u_joana, @u_admin, @o4, '2026-10-07 09:45:00', 3, 'Levantado no armazém IT.', 1, CONCAT('Order #', @o4, ' status updated to ONGOING by ', @n_admin, '.')),
(@u_joana, @u_admin, @o4, '2026-10-28 17:00:00', 6, 'Devolvido após formação.', 1, CONCAT('Order #', @o4, ' items were returned and status updated to RETURNED by ', @n_admin, '.')),
(@u_joana, @u_admin, @o4, '2026-10-29 09:15:00', 8, 'Sem danos.', 1, CONCAT('Order #', @o4, ' items were verified in good condition, stock replenished, and status updated to CLOSED by ', @n_admin, '.'));

-- Order 5 | 2026-10-08 | MARKETING (Mariana - Trainee) | admin | REJECTED
INSERT INTO `Orders` (`UserId`, `ApproverId`, `CreationDate`, `Status`, `ExpectedDeliveryDate`)
VALUES (@u_mariana, @u_admin, '2026-10-08 15:00:00', 4, '2026-10-15 15:00:00');
SET @o5 = LAST_INSERT_ID();
INSERT INTO `OrderItems` (`OrderId`, `EquipmentId`, `Quantity`) VALUES
(@o5, @eq_iphone, 2);
INSERT INTO `Trackings` (`UserId`, `ApproverId`, `OrderId`, `Date`, `Status`, `Comments`, `IsRead`, `NotificationMessage`) VALUES
(@u_mariana, @u_admin, @o5, '2026-10-08 16:30:00', 1, 'Em avaliação de elegibilidade.', 1, CONCAT('Order #', @o5, ' status updated to PENDING by ', @n_admin, '.')),
(@u_mariana, @u_admin, @o5, '2026-10-09 10:00:00', 4, 'Política interna não permite atribuição de 2 smartphones a estagiários.', 1, CONCAT('Order #', @o5, ' status updated to REJECTED by ', @n_admin, '. Comments: Política interna não permite atribuição de 2 smartphones a estagiários.'));

-- Order 6 | 2026-10-11 (Dom) | SALES (Miguel) | Beatriz | REJECTED
INSERT INTO `Orders` (`UserId`, `ApproverId`, `CreationDate`, `Status`, `ExpectedDeliveryDate`)
VALUES (@u_miguel, @u_beatriz, '2026-10-11 18:00:00', 4, '2026-10-18 18:00:00');
SET @o6 = LAST_INSERT_ID();
INSERT INTO `OrderItems` (`OrderId`, `EquipmentId`, `Quantity`) VALUES
(@o6, @eq_mon32, 3);
INSERT INTO `Trackings` (`UserId`, `ApproverId`, `OrderId`, `Date`, `Status`, `Comments`, `IsRead`, `NotificationMessage`) VALUES
(@u_miguel, @u_beatriz, @o6, '2026-10-12 09:30:00', 4, 'Quantidade acima do limite por colaborador; submeter pedido departamental separado.', 1, CONCAT('Order #', @o6, ' status updated to REJECTED by ', @n_beatriz, '. Comments: Quantidade acima do limite por colaborador; submeter pedido departamental separado.'));

-- Order 7 | 2026-10-13 | MARKETING (Pedro) | Joana | CLOSED (devolvido bom estado)
INSERT INTO `Orders` (`UserId`, `ApproverId`, `CreationDate`, `Status`, `ExpectedDeliveryDate`)
VALUES (@u_pedro, @u_joana, '2026-10-13 10:30:00', 8, '2026-10-19 10:30:00');
SET @o7 = LAST_INSERT_ID();
INSERT INTO `OrderItems` (`OrderId`, `EquipmentId`, `Quantity`) VALUES
(@o7, @eq_sony, 1), (@o7, @eq_charger, 1);
INSERT INTO `Trackings` (`UserId`, `ApproverId`, `OrderId`, `Date`, `Status`, `Comments`, `IsRead`, `NotificationMessage`) VALUES
(@u_pedro, @u_joana, @o7, '2026-10-13 12:10:00', 2, 'Aprovado para edição de vídeo da campanha.', 1, CONCAT('Order #', @o7, ' status updated to APPROVED by ', @n_joana, '.')),
(@u_pedro, @u_joana, @o7, '2026-10-14 14:30:00', 3, 'Entregue ao departamento de Marketing.', 1, CONCAT('Order #', @o7, ' status updated to ONGOING by ', @n_joana, '.')),
(@u_pedro, @u_joana, @o7, '2026-11-04 16:00:00', 6, 'Devolvido após gravação da campanha.', 1, CONCAT('Order #', @o7, ' items were returned and status updated to RETURNED by ', @n_joana, '.')),
(@u_pedro, @u_joana, @o7, '2026-11-05 10:00:00', 8, 'Sem marcas de uso.', 1, CONCAT('Order #', @o7, ' items were verified in good condition, stock replenished, and status updated to CLOSED by ', @n_joana, '.'));

-- Order 8 | 2026-10-15 | IT (Beatriz) | admin | CLOSED (devolvido bom estado)
INSERT INTO `Orders` (`UserId`, `ApproverId`, `CreationDate`, `Status`, `ExpectedDeliveryDate`)
VALUES (@u_beatriz, @u_admin, '2026-10-15 08:30:00', 8, '2026-10-21 08:30:00');
SET @o8 = LAST_INSERT_ID();
INSERT INTO `OrderItems` (`OrderId`, `EquipmentId`, `Quantity`) VALUES
(@o8, @eq_galaxy, 1), (@o8, @eq_cable, 1);
INSERT INTO `Trackings` (`UserId`, `ApproverId`, `OrderId`, `Date`, `Status`, `Comments`, `IsRead`, `NotificationMessage`) VALUES
(@u_beatriz, @u_admin, @o8, '2026-10-15 10:15:00', 1, 'A validar perfil MDM.', 1, CONCAT('Order #', @o8, ' status updated to PENDING by ', @n_admin, '.')),
(@u_beatriz, @u_admin, @o8, '2026-10-15 14:30:00', 2, 'Aprovado para testes Android Enterprise.', 1, CONCAT('Order #', @o8, ' status updated to APPROVED by ', @n_admin, '.')),
(@u_beatriz, @u_admin, @o8, '2026-10-16 10:00:00', 3, 'Entregue.', 1, CONCAT('Order #', @o8, ' status updated to ONGOING by ', @n_admin, '.')),
(@u_beatriz, @u_admin, @o8, '2026-11-09 11:30:00', 6, 'Testes concluídos, equipamento devolvido.', 1, CONCAT('Order #', @o8, ' items were returned and status updated to RETURNED by ', @n_admin, '.')),
(@u_beatriz, @u_admin, @o8, '2026-11-09 16:00:00', 8, 'Reset de fábrica efetuado e stock reposto.', 1, CONCAT('Order #', @o8, ' items were verified in good condition, stock replenished, and status updated to CLOSED by ', @n_admin, '.'));

-- Order 9 | 2026-10-16 | IT (Rafael Mendes - Trainee) | André Ferreira | ONGOING (em posse)
INSERT INTO `Orders` (`UserId`, `ApproverId`, `CreationDate`, `Status`, `ExpectedDeliveryDate`)
VALUES (@u_rafael, @u_andre, '2026-10-16 09:00:00', 3, '2026-10-21 09:00:00');
SET @o9 = LAST_INSERT_ID();
INSERT INTO `OrderItems` (`OrderId`, `EquipmentId`, `Quantity`) VALUES
(@o9, @eq_lenovo, 1), (@o9, @eq_mon27, 1), (@o9, @eq_rato, 1);
INSERT INTO `Trackings` (`UserId`, `ApproverId`, `OrderId`, `Date`, `Status`, `Comments`, `IsRead`, `NotificationMessage`) VALUES
(@u_rafael, @u_andre, @o9, '2026-10-16 10:20:00', 2, 'Kit de onboarding aprovado para estagiário IT.', 1, CONCAT('Order #', @o9, ' status updated to APPROVED by ', @n_andre, '.')),
(@u_rafael, @u_andre, @o9, '2026-10-19 09:30:00', 3, 'Entregue na equipa de Helpdesk IT.', 1, CONCAT('Order #', @o9, ' status updated to ONGOING by ', @n_andre, '.'));

-- Order 10 | 2026-10-18 (Dom) | ACCOUNTING (Diogo) | NULL | CLOSED (cancelado pelo próprio em OPENED)
INSERT INTO `Orders` (`UserId`, `ApproverId`, `CreationDate`, `Status`, `ExpectedDeliveryDate`)
VALUES (@u_diogo, NULL, '2026-10-18 11:00:00', 8, '2026-10-25 11:00:00');
SET @o10 = LAST_INSERT_ID();
INSERT INTO `OrderItems` (`OrderId`, `EquipmentId`, `Quantity`) VALUES
(@o10, @eq_backpack, 1);
INSERT INTO `Trackings` (`UserId`, `ApproverId`, `OrderId`, `Date`, `Status`, `Comments`, `IsRead`, `NotificationMessage`) VALUES
(@u_diogo, @u_diogo, @o10, '2026-10-18 12:45:00', 8, 'Pedido duplicado por engano, já não é necessário.', 1, CONCAT('Order #', @o10, ' status updated to CLOSED by ', @n_diogo, '. Comments: Pedido duplicado por engano, já não é necessário.'));

-- Order 11 | 2026-10-20 | DEV (Inês) | admin | RETURNREJECTED (danificado — stock não reposto)
INSERT INTO `Orders` (`UserId`, `ApproverId`, `CreationDate`, `Status`, `ExpectedDeliveryDate`)
VALUES (@u_ines, @u_admin, '2026-10-20 09:30:00', 7, '2026-10-26 09:30:00');
SET @o11 = LAST_INSERT_ID();
INSERT INTO `OrderItems` (`OrderId`, `EquipmentId`, `Quantity`) VALUES
(@o11, @eq_sony, 1);
INSERT INTO `Trackings` (`UserId`, `ApproverId`, `OrderId`, `Date`, `Status`, `Comments`, `IsRead`, `NotificationMessage`) VALUES
(@u_ines, @u_admin, @o11, '2026-10-20 13:00:00', 2, 'Aprovado.', 1, CONCAT('Order #', @o11, ' status updated to APPROVED by ', @n_admin, '.')),
(@u_ines, @u_admin, @o11, '2026-10-21 10:00:00', 3, 'Entregue.', 1, CONCAT('Order #', @o11, ' status updated to ONGOING by ', @n_admin, '.')),
(@u_ines, @u_admin, @o11, '2026-11-12 15:00:00', 6, 'Devolvido pelo colaborador.', 1, CONCAT('Order #', @o11, ' items were returned and status updated to RETURNED by ', @n_admin, '.')),
(@u_ines, @u_admin, @o11, '2026-11-13 09:45:00', 7, 'Haste partida e auscultador esquerdo sem som; enviado para abate.', 1, CONCAT('Order #', @o11, ' status updated to RETURNREJECTED by ', @n_admin, '. Comments: Haste partida e auscultador esquerdo sem som; enviado para abate.'));

-- Order 12 | 2026-10-22 | ACCOUNTING (Diogo) | Beatriz | CLOSED antes da entrega (APPROVED -> CLOSED)
INSERT INTO `Orders` (`UserId`, `ApproverId`, `CreationDate`, `Status`, `ExpectedDeliveryDate`)
VALUES (@u_diogo, @u_beatriz, '2026-10-22 10:00:00', 8, '2026-10-28 10:00:00');
SET @o12 = LAST_INSERT_ID();
INSERT INTO `OrderItems` (`OrderId`, `EquipmentId`, `Quantity`) VALUES
(@o12, @eq_mon27, 1);
INSERT INTO `Trackings` (`UserId`, `ApproverId`, `OrderId`, `Date`, `Status`, `Comments`, `IsRead`, `NotificationMessage`) VALUES
(@u_diogo, @u_beatriz, @o12, '2026-10-22 12:30:00', 2, 'Aprovado.', 1, CONCAT('Order #', @o12, ' status updated to APPROVED by ', @n_beatriz, '.')),
(@u_diogo, @u_beatriz, @o12, '2026-10-23 09:15:00', 8, 'Colaborador desistiu antes da entrega; stock reposto.', 1, CONCAT('Order #', @o12, ' was closed before delivery, stock replenished, and status updated to CLOSED by ', @n_beatriz, '.'));

-- Order 13 | 2026-10-25 (Dom) | DEV (Tiago) | Beatriz | ONGOING (em posse)
INSERT INTO `Orders` (`UserId`, `ApproverId`, `CreationDate`, `Status`, `ExpectedDeliveryDate`)
VALUES (@u_tiago, @u_beatriz, '2026-10-25 14:00:00', 3, '2026-10-30 14:00:00');
SET @o13 = LAST_INSERT_ID();
INSERT INTO `OrderItems` (`OrderId`, `EquipmentId`, `Quantity`) VALUES
(@o13, @eq_macbook, 1), (@o13, @eq_mon27, 1), (@o13, @eq_rato, 1);
INSERT INTO `Trackings` (`UserId`, `ApproverId`, `OrderId`, `Date`, `Status`, `Comments`, `IsRead`, `NotificationMessage`) VALUES
(@u_tiago, @u_beatriz, @o13, '2026-10-26 10:30:00', 2, 'Aprovado para equipa mobile/iOS.', 1, CONCAT('Order #', @o13, ' status updated to APPROVED by ', @n_beatriz, '.')),
(@u_tiago, @u_beatriz, @o13, '2026-10-27 14:00:00', 3, 'Kit completo entregue.', 1, CONCAT('Order #', @o13, ' status updated to ONGOING by ', @n_beatriz, '.'));

-- Order 14 | 2026-10-28 | SALES (Catarina) | Beatriz | RETURNREJECTED (danificado — stock não reposto)
INSERT INTO `Orders` (`UserId`, `ApproverId`, `CreationDate`, `Status`, `ExpectedDeliveryDate`)
VALUES (@u_catarina, @u_beatriz, '2026-10-28 11:00:00', 7, '2026-11-03 11:00:00');
SET @o14 = LAST_INSERT_ID();
INSERT INTO `OrderItems` (`OrderId`, `EquipmentId`, `Quantity`) VALUES
(@o14, @eq_iphone, 1), (@o14, @eq_charger, 1);
INSERT INTO `Trackings` (`UserId`, `ApproverId`, `OrderId`, `Date`, `Status`, `Comments`, `IsRead`, `NotificationMessage`) VALUES
(@u_catarina, @u_beatriz, @o14, '2026-10-28 12:00:00', 1, 'A configurar eSIM comercial.', 1, CONCAT('Order #', @o14, ' status updated to PENDING by ', @n_beatriz, '.')),
(@u_catarina, @u_beatriz, @o14, '2026-10-28 14:30:00', 2, 'Aprovado.', 1, CONCAT('Order #', @o14, ' status updated to APPROVED by ', @n_beatriz, '.')),
(@u_catarina, @u_beatriz, @o14, '2026-10-29 10:00:00', 3, 'Entregue.', 1, CONCAT('Order #', @o14, ' status updated to ONGOING by ', @n_beatriz, '.')),
(@u_catarina, @u_beatriz, @o14, '2026-11-19 16:00:00', 6, 'Devolvido após deslocação comercial.', 1, CONCAT('Order #', @o14, ' items were returned and status updated to RETURNED by ', @n_beatriz, '.')),
(@u_catarina, @u_beatriz, @o14, '2026-11-20 09:30:00', 7, 'Ecrã partido por queda acidental; encaminhado para reparação externa.', 1, CONCAT('Order #', @o14, ' status updated to RETURNREJECTED by ', @n_beatriz, '. Comments: Ecrã partido por queda acidental; encaminhado para reparação externa.'));

-- Order 15 | 2026-10-30 | MARKETING (Pedro) | André Ferreira | CLOSED (devolvido bom estado)
INSERT INTO `Orders` (`UserId`, `ApproverId`, `CreationDate`, `Status`, `ExpectedDeliveryDate`)
VALUES (@u_pedro, @u_andre, '2026-10-30 09:45:00', 8, '2026-11-04 09:45:00');
SET @o15 = LAST_INSERT_ID();
INSERT INTO `OrderItems` (`OrderId`, `EquipmentId`, `Quantity`) VALUES
(@o15, @eq_charger, 2), (@o15, @eq_cable, 2);
INSERT INTO `Trackings` (`UserId`, `ApproverId`, `OrderId`, `Date`, `Status`, `Comments`, `IsRead`, `NotificationMessage`) VALUES
(@u_pedro, @u_andre, @o15, '2026-10-30 11:00:00', 2, 'Aprovado para stand em conferência.', 1, CONCAT('Order #', @o15, ' status updated to APPROVED by ', @n_andre, '.')),
(@u_pedro, @u_andre, @o15, '2026-11-02 09:00:00', 3, 'Entregue.', 1, CONCAT('Order #', @o15, ' status updated to ONGOING by ', @n_andre, '.')),
(@u_pedro, @u_andre, @o15, '2026-11-16 16:00:00', 6, 'Devolvido após evento.', 1, CONCAT('Order #', @o15, ' items were returned and status updated to RETURNED by ', @n_andre, '.')),
(@u_pedro, @u_andre, @o15, '2026-11-16 17:30:00', 8, 'Todos os cabos e carregadores completos.', 1, CONCAT('Order #', @o15, ' items were verified in good condition, stock replenished, and status updated to CLOSED by ', @n_andre, '.'));

-- ==================== NOVEMBRO 2026 (21 pedidos) ============================

-- Order 16 | 2026-11-02 | ACCOUNTING (Sofia) | Joana | CLOSED (devolvido bom estado)
INSERT INTO `Orders` (`UserId`, `ApproverId`, `CreationDate`, `Status`, `ExpectedDeliveryDate`)
VALUES (@u_sofia, @u_joana, '2026-11-02 09:15:00', 8, '2026-11-06 09:15:00');
SET @o16 = LAST_INSERT_ID();
INSERT INTO `OrderItems` (`OrderId`, `EquipmentId`, `Quantity`) VALUES
(@o16, @eq_teclado, 1), (@o16, @eq_rato, 1);
INSERT INTO `Trackings` (`UserId`, `ApproverId`, `OrderId`, `Date`, `Status`, `Comments`, `IsRead`, `NotificationMessage`) VALUES
(@u_sofia, @u_joana, @o16, '2026-11-02 10:00:00', 2, 'Aprovação rápida.', 1, CONCAT('Order #', @o16, ' status updated to APPROVED by ', @n_joana, '.')),
(@u_sofia, @u_joana, @o16, '2026-11-03 10:30:00', 3, 'Entregue.', 1, CONCAT('Order #', @o16, ' status updated to ONGOING by ', @n_joana, '.')),
(@u_sofia, @u_joana, @o16, '2026-11-20 15:00:00', 6, 'Devolvido.', 1, CONCAT('Order #', @o16, ' items were returned and status updated to RETURNED by ', @n_joana, '.')),
(@u_sofia, @u_joana, @o16, '2026-11-23 09:30:00', 8, 'Em perfeito estado.', 1, CONCAT('Order #', @o16, ' items were verified in good condition, stock replenished, and status updated to CLOSED by ', @n_joana, '.'));

-- Order 17 | 2026-11-03 | HR (Ricardo) | admin | CLOSED (devolvido bom estado)
INSERT INTO `Orders` (`UserId`, `ApproverId`, `CreationDate`, `Status`, `ExpectedDeliveryDate`)
VALUES (@u_ricardo, @u_admin, '2026-11-03 10:00:00', 8, '2026-11-09 10:00:00');
SET @o17 = LAST_INSERT_ID();
INSERT INTO `OrderItems` (`OrderId`, `EquipmentId`, `Quantity`) VALUES
(@o17, @eq_mon32, 1), (@o17, @eq_dock, 1);
INSERT INTO `Trackings` (`UserId`, `ApproverId`, `OrderId`, `Date`, `Status`, `Comments`, `IsRead`, `NotificationMessage`) VALUES
(@u_ricardo, @u_admin, @o17, '2026-11-03 16:00:00', 2, 'Aprovado para sala de entrevistas.', 1, CONCAT('Order #', @o17, ' status updated to APPROVED by ', @n_admin, '.')),
(@u_ricardo, @u_admin, @o17, '2026-11-05 10:00:00', 3, 'Instalado na sala HR-2.', 1, CONCAT('Order #', @o17, ' status updated to ONGOING by ', @n_admin, '.')),
(@u_ricardo, @u_admin, @o17, '2026-11-24 17:00:00', 6, 'Devolvido após fecho da campanha.', 1, CONCAT('Order #', @o17, ' items were returned and status updated to RETURNED by ', @n_admin, '.')),
(@u_ricardo, @u_admin, @o17, '2026-11-25 09:45:00', 8, 'Inspeção aprovada.', 1, CONCAT('Order #', @o17, ' items were verified in good condition, stock replenished, and status updated to CLOSED by ', @n_admin, '.'));

-- Order 18 | 2026-11-05 | IT (Joana) | Beatriz | RETURNREJECTED (danificado — stock não reposto)
INSERT INTO `Orders` (`UserId`, `ApproverId`, `CreationDate`, `Status`, `ExpectedDeliveryDate`)
VALUES (@u_joana, @u_beatriz, '2026-11-05 09:30:00', 7, '2026-11-10 09:30:00');
SET @o18 = LAST_INSERT_ID();
INSERT INTO `OrderItems` (`OrderId`, `EquipmentId`, `Quantity`) VALUES
(@o18, @eq_dock, 1), (@o18, @eq_cable, 1);
INSERT INTO `Trackings` (`UserId`, `ApproverId`, `OrderId`, `Date`, `Status`, `Comments`, `IsRead`, `NotificationMessage`) VALUES
(@u_joana, @u_beatriz, @o18, '2026-11-05 11:30:00', 2, 'Aprovado.', 1, CONCAT('Order #', @o18, ' status updated to APPROVED by ', @n_beatriz, '.')),
(@u_joana, @u_beatriz, @o18, '2026-11-06 09:00:00', 3, 'Entregue.', 1, CONCAT('Order #', @o18, ' status updated to ONGOING by ', @n_beatriz, '.')),
(@u_joana, @u_beatriz, @o18, '2026-11-26 14:00:00', 6, 'Devolvido com anomalia elétrica.', 1, CONCAT('Order #', @o18, ' items were returned and status updated to RETURNED by ', @n_beatriz, '.')),
(@u_joana, @u_beatriz, @o18, '2026-11-27 11:00:00', 7, 'Porta Thunderbolt danificada por pico de tensão; fora de garantia.', 0, CONCAT('Order #', @o18, ' status updated to RETURNREJECTED by ', @n_beatriz, '. Comments: Porta Thunderbolt danificada por pico de tensão; fora de garantia.'));

-- Order 19 | 2026-11-06 | ACCOUNTING (Diogo) | André Ferreira | ONGOING (em posse)
INSERT INTO `Orders` (`UserId`, `ApproverId`, `CreationDate`, `Status`, `ExpectedDeliveryDate`)
VALUES (@u_diogo, @u_andre, '2026-11-06 10:00:00', 3, '2026-11-12 10:00:00');
SET @o19 = LAST_INSERT_ID();
INSERT INTO `OrderItems` (`OrderId`, `EquipmentId`, `Quantity`) VALUES
(@o19, @eq_lenovo, 1), (@o19, @eq_jabra, 1), (@o19, @eq_dock, 1);
INSERT INTO `Trackings` (`UserId`, `ApproverId`, `OrderId`, `Date`, `Status`, `Comments`, `IsRead`, `NotificationMessage`) VALUES
(@u_diogo, @u_andre, @o19, '2026-11-06 11:20:00', 2, 'Aprovado.', 1, CONCAT('Order #', @o19, ' status updated to APPROVED by ', @n_andre, '.')),
(@u_diogo, @u_andre, @o19, '2026-11-09 09:30:00', 3, 'Entregue no escritório.', 1, CONCAT('Order #', @o19, ' status updated to ONGOING by ', @n_andre, '.'));

-- Order 20 | 2026-11-08 (Dom) | SALES (Miguel) | admin | ONGOING (em posse)
INSERT INTO `Orders` (`UserId`, `ApproverId`, `CreationDate`, `Status`, `ExpectedDeliveryDate`)
VALUES (@u_miguel, @u_admin, '2026-11-08 16:00:00', 3, '2026-11-13 16:00:00');
SET @o20 = LAST_INSERT_ID();
INSERT INTO `OrderItems` (`OrderId`, `EquipmentId`, `Quantity`) VALUES
(@o20, @eq_iphone, 2), (@o20, @eq_cable, 2);
INSERT INTO `Trackings` (`UserId`, `ApproverId`, `OrderId`, `Date`, `Status`, `Comments`, `IsRead`, `NotificationMessage`) VALUES
(@u_miguel, @u_admin, @o20, '2026-11-09 10:00:00', 2, 'Aprovado para equipa comercial externa.', 1, CONCAT('Order #', @o20, ' status updated to APPROVED by ', @n_admin, '.')),
(@u_miguel, @u_admin, @o20, '2026-11-10 11:30:00', 3, 'Entregue com cartões SIM corporativos.', 1, CONCAT('Order #', @o20, ' status updated to ONGOING by ', @n_admin, '.'));

-- Order 21 | 2026-11-09 | IT (André Ferreira) | Joana | ONGOING (em posse)
INSERT INTO `Orders` (`UserId`, `ApproverId`, `CreationDate`, `Status`, `ExpectedDeliveryDate`)
VALUES (@u_andre, @u_joana, '2026-11-09 11:00:00', 3, '2026-11-14 11:00:00');
SET @o21 = LAST_INSERT_ID();
INSERT INTO `OrderItems` (`OrderId`, `EquipmentId`, `Quantity`) VALUES
(@o21, @eq_mon32, 1), (@o21, @eq_jabra, 1), (@o21, @eq_cable, 2);
INSERT INTO `Trackings` (`UserId`, `ApproverId`, `OrderId`, `Date`, `Status`, `Comments`, `IsRead`, `NotificationMessage`) VALUES
(@u_andre, @u_joana, @o21, '2026-11-09 12:15:00', 2, 'Aprovado para monitorização de infraestruturas.', 1, CONCAT('Order #', @o21, ' status updated to APPROVED by ', @n_joana, '.')),
(@u_andre, @u_joana, @o21, '2026-11-10 15:00:00', 3, 'Instalado no posto NOC/IT.', 1, CONCAT('Order #', @o21, ' status updated to ONGOING by ', @n_joana, '.'));

-- Order 22 | 2026-11-10 | MARKETING (Pedro) | admin | ONGOING (BLOCKED -> APPROVED -> ONGOING)
INSERT INTO `Orders` (`UserId`, `ApproverId`, `CreationDate`, `Status`, `ExpectedDeliveryDate`)
VALUES (@u_pedro, @u_admin, '2026-11-10 09:00:00', 3, '2026-11-18 09:00:00');
SET @o22 = LAST_INSERT_ID();
INSERT INTO `OrderItems` (`OrderId`, `EquipmentId`, `Quantity`) VALUES
(@o22, @eq_macbook, 2), (@o22, @eq_backpack, 2);
INSERT INTO `Trackings` (`UserId`, `ApproverId`, `OrderId`, `Date`, `Status`, `Comments`, `IsRead`, `NotificationMessage`) VALUES
(@u_pedro, @u_admin, @o22, '2026-11-10 11:30:00', 5, 'A aguardar reposição de lote de MacBooks.', 1, CONCAT('Order #', @o22, ' was blocked due to insufficient stock.')),
(@u_pedro, @u_admin, @o22, '2026-11-12 10:00:00', 2, 'Novo lote recebido; pedido desbloqueado e aprovado.', 1, CONCAT('Order #', @o22, ' status updated to APPROVED by ', @n_admin, '.')),
(@u_pedro, @u_admin, @o22, '2026-11-13 15:00:00', 3, 'Entregue à equipa criativa de Marketing.', 1, CONCAT('Order #', @o22, ' status updated to ONGOING by ', @n_admin, '.'));

-- Order 23 | 2026-11-11 | DEV (Francisca) | Joana | RETURNREJECTED (danificado — stock não reposto)
INSERT INTO `Orders` (`UserId`, `ApproverId`, `CreationDate`, `Status`, `ExpectedDeliveryDate`)
VALUES (@u_francisca, @u_joana, '2026-11-11 09:10:00', 7, '2026-11-16 09:10:00');
SET @o23 = LAST_INSERT_ID();
INSERT INTO `OrderItems` (`OrderId`, `EquipmentId`, `Quantity`) VALUES
(@o23, @eq_teclado, 1);
INSERT INTO `Trackings` (`UserId`, `ApproverId`, `OrderId`, `Date`, `Status`, `Comments`, `IsRead`, `NotificationMessage`) VALUES
(@u_francisca, @u_joana, @o23, '2026-11-11 10:05:00', 2, 'Aprovado.', 1, CONCAT('Order #', @o23, ' status updated to APPROVED by ', @n_joana, '.')),
(@u_francisca, @u_joana, @o23, '2026-11-12 11:00:00', 3, 'Entregue.', 1, CONCAT('Order #', @o23, ' status updated to ONGOING by ', @n_joana, '.')),
(@u_francisca, @u_joana, @o23, '2026-11-28 16:00:00', 6, 'Devolvido após derrame de líquido.', 1, CONCAT('Order #', @o23, ' items were returned and status updated to RETURNED by ', @n_joana, '.')),
(@u_francisca, @u_joana, @o23, '2026-11-30 10:15:00', 7, 'Teclado com dano por líquido e teclas coladas; sem recuperação.', 0, CONCAT('Order #', @o23, ' status updated to RETURNREJECTED by ', @n_joana, '. Comments: Teclado com dano por líquido e teclas coladas; sem recuperação.'));

-- Order 24 | 2026-11-13 | DEV (Tiago) | admin | REJECTED após BLOCKED
INSERT INTO `Orders` (`UserId`, `ApproverId`, `CreationDate`, `Status`, `ExpectedDeliveryDate`)
VALUES (@u_tiago, @u_admin, '2026-11-13 10:00:00', 4, '2026-11-20 10:00:00');
SET @o24 = LAST_INSERT_ID();
INSERT INTO `OrderItems` (`OrderId`, `EquipmentId`, `Quantity`) VALUES
(@o24, @eq_macbook, 3);
INSERT INTO `Trackings` (`UserId`, `ApproverId`, `OrderId`, `Date`, `Status`, `Comments`, `IsRead`, `NotificationMessage`) VALUES
(@u_tiago, @u_admin, @o24, '2026-11-13 11:30:00', 5, 'Sem stock suficiente para 3 unidades em simultâneo.', 1, CONCAT('Order #', @o24, ' was blocked due to insufficient stock.')),
(@u_tiago, @u_admin, @o24, '2026-11-16 10:30:00', 4, 'Orçamento Q4 fechado para novas compras MacBook; reabrir em Q1.', 1, CONCAT('Order #', @o24, ' status updated to REJECTED by ', @n_admin, '. Comments: Orçamento Q4 fechado para novas compras MacBook; reabrir em Q1.'));

-- Order 25 | 2026-11-14 (Sáb) | SALES (Catarina) | Beatriz | CLOSED (devolvido bom estado)
INSERT INTO `Orders` (`UserId`, `ApproverId`, `CreationDate`, `Status`, `ExpectedDeliveryDate`)
VALUES (@u_catarina, @u_beatriz, '2026-11-14 10:00:00', 8, '2026-11-20 10:00:00');
SET @o25 = LAST_INSERT_ID();
INSERT INTO `OrderItems` (`OrderId`, `EquipmentId`, `Quantity`) VALUES
(@o25, @eq_backpack, 1), (@o25, @eq_rato, 1);
INSERT INTO `Trackings` (`UserId`, `ApproverId`, `OrderId`, `Date`, `Status`, `Comments`, `IsRead`, `NotificationMessage`) VALUES
(@u_catarina, @u_beatriz, @o25, '2026-11-16 09:45:00', 2, 'Aprovado na segunda-feira.', 1, CONCAT('Order #', @o25, ' status updated to APPROVED by ', @n_beatriz, '.')),
(@u_catarina, @u_beatriz, @o25, '2026-11-17 10:00:00', 3, 'Entregue.', 1, CONCAT('Order #', @o25, ' status updated to ONGOING by ', @n_beatriz, '.')),
(@u_catarina, @u_beatriz, @o25, '2026-11-30 14:30:00', 6, 'Devolvido.', 1, CONCAT('Order #', @o25, ' items were returned and status updated to RETURNED by ', @n_beatriz, '.')),
(@u_catarina, @u_beatriz, @o25, '2026-12-01 09:00:00', 8, 'Em boas condições.', 0, CONCAT('Order #', @o25, ' items were verified in good condition, stock replenished, and status updated to CLOSED by ', @n_beatriz, '.'));

-- Order 26 | 2026-11-16 | DEV (Inês) | admin | ONGOING (em posse)
INSERT INTO `Orders` (`UserId`, `ApproverId`, `CreationDate`, `Status`, `ExpectedDeliveryDate`)
VALUES (@u_ines, @u_admin, '2026-11-16 09:30:00', 3, '2026-11-23 09:30:00');
SET @o26 = LAST_INSERT_ID();
INSERT INTO `OrderItems` (`OrderId`, `EquipmentId`, `Quantity`) VALUES
(@o26, @eq_lenovo, 1), (@o26, @eq_mon27, 2), (@o26, @eq_dock, 1);
INSERT INTO `Trackings` (`UserId`, `ApproverId`, `OrderId`, `Date`, `Status`, `Comments`, `IsRead`, `NotificationMessage`) VALUES
(@u_ines, @u_admin, @o26, '2026-11-16 11:00:00', 1, 'A validar necessidade de duplo monitor.', 1, CONCAT('Order #', @o26, ' status updated to PENDING by ', @n_admin, '.')),
(@u_ines, @u_admin, @o26, '2026-11-16 14:00:00', 2, 'Aprovado para ambiente de desenvolvimento.', 1, CONCAT('Order #', @o26, ' status updated to APPROVED by ', @n_admin, '.')),
(@u_ines, @u_admin, @o26, '2026-11-18 10:00:00', 3, 'Entregue e instalado.', 0, CONCAT('Order #', @o26, ' status updated to ONGOING by ', @n_admin, '.'));

-- Order 27 | 2026-11-18 | MARKETING (Mariana) | Joana | ONGOING (em posse)
INSERT INTO `Orders` (`UserId`, `ApproverId`, `CreationDate`, `Status`, `ExpectedDeliveryDate`)
VALUES (@u_mariana, @u_joana, '2026-11-18 14:00:00', 3, '2026-11-24 14:00:00');
SET @o27 = LAST_INSERT_ID();
INSERT INTO `OrderItems` (`OrderId`, `EquipmentId`, `Quantity`) VALUES
(@o27, @eq_mon32, 1), (@o27, @eq_teclado, 1), (@o27, @eq_webcam, 1);
INSERT INTO `Trackings` (`UserId`, `ApproverId`, `OrderId`, `Date`, `Status`, `Comments`, `IsRead`, `NotificationMessage`) VALUES
(@u_mariana, @u_joana, @o27, '2026-11-18 14:40:00', 2, 'Aprovado para design gráfico.', 1, CONCAT('Order #', @o27, ' status updated to APPROVED by ', @n_joana, '.')),
(@u_mariana, @u_joana, @o27, '2026-11-19 11:00:00', 3, 'Montado no posto.', 1, CONCAT('Order #', @o27, ' status updated to ONGOING by ', @n_joana, '.'));

-- Order 28 | 2026-11-19 | ACCOUNTING (Sofia) | André Ferreira | CLOSED (cancelado pela própria em PENDING)
INSERT INTO `Orders` (`UserId`, `ApproverId`, `CreationDate`, `Status`, `ExpectedDeliveryDate`)
VALUES (@u_sofia, @u_andre, '2026-11-19 14:00:00', 8, '2026-11-26 14:00:00');
SET @o28 = LAST_INSERT_ID();
INSERT INTO `OrderItems` (`OrderId`, `EquipmentId`, `Quantity`) VALUES
(@o28, @eq_galaxy, 1);
INSERT INTO `Trackings` (`UserId`, `ApproverId`, `OrderId`, `Date`, `Status`, `Comments`, `IsRead`, `NotificationMessage`) VALUES
(@u_sofia, @u_andre, @o28, '2026-11-19 15:10:00', 1, 'A aguardar aprovação da equipa.', 1, CONCAT('Order #', @o28, ' status updated to PENDING by ', @n_andre, '.')),
(@u_sofia, @u_sofia, @o28, '2026-11-20 09:00:00', 8, 'Projeto adiado para 2027, cancelo o pedido.', 1, CONCAT('Order #', @o28, ' status updated to CLOSED by ', @n_sofia, '. Comments: Projeto adiado para 2027, cancelo o pedido.'));

-- Order 29 | 2026-11-20 | MARKETING (Pedro) | Beatriz | RETURNED (aguarda inspeção IT)
INSERT INTO `Orders` (`UserId`, `ApproverId`, `CreationDate`, `Status`, `ExpectedDeliveryDate`)
VALUES (@u_pedro, @u_beatriz, '2026-11-20 10:00:00', 6, '2026-11-25 10:00:00');
SET @o29 = LAST_INSERT_ID();
INSERT INTO `OrderItems` (`OrderId`, `EquipmentId`, `Quantity`) VALUES
(@o29, @eq_macbook, 1), (@o29, @eq_charger, 1);
INSERT INTO `Trackings` (`UserId`, `ApproverId`, `OrderId`, `Date`, `Status`, `Comments`, `IsRead`, `NotificationMessage`) VALUES
(@u_pedro, @u_beatriz, @o29, '2026-11-20 13:10:00', 2, 'Aprovado.', 1, CONCAT('Order #', @o29, ' status updated to APPROVED by ', @n_beatriz, '.')),
(@u_pedro, @u_beatriz, @o29, '2026-11-23 09:30:00', 3, 'Entregue.', 1, CONCAT('Order #', @o29, ' status updated to ONGOING by ', @n_beatriz, '.')),
(@u_pedro, @u_beatriz, @o29, '2026-12-02 16:45:00', 6, 'Recebido na receção IT; aguarda inspeção técnica.', 0, CONCAT('Order #', @o29, ' items were returned and status updated to RETURNED by ', @n_beatriz, '.'));

-- Order 30 | 2026-11-22 (Dom) | SALES (Miguel) | Joana | CLOSED (devolvido bom estado)
INSERT INTO `Orders` (`UserId`, `ApproverId`, `CreationDate`, `Status`, `ExpectedDeliveryDate`)
VALUES (@u_miguel, @u_joana, '2026-11-22 15:00:00', 8, '2026-11-27 15:00:00');
SET @o30 = LAST_INSERT_ID();
INSERT INTO `OrderItems` (`OrderId`, `EquipmentId`, `Quantity`) VALUES
(@o30, @eq_jabra, 1), (@o30, @eq_webcam, 1);
INSERT INTO `Trackings` (`UserId`, `ApproverId`, `OrderId`, `Date`, `Status`, `Comments`, `IsRead`, `NotificationMessage`) VALUES
(@u_miguel, @u_joana, @o30, '2026-11-23 09:30:00', 2, 'Aprovado.', 1, CONCAT('Order #', @o30, ' status updated to APPROVED by ', @n_joana, '.')),
(@u_miguel, @u_joana, @o30, '2026-11-24 10:00:00', 3, 'Entregue.', 1, CONCAT('Order #', @o30, ' status updated to ONGOING by ', @n_joana, '.')),
(@u_miguel, @u_joana, @o30, '2026-12-02 15:00:00', 6, 'Devolvido.', 1, CONCAT('Order #', @o30, ' items were returned and status updated to RETURNED by ', @n_joana, '.')),
(@u_miguel, @u_joana, @o30, '2026-12-03 09:30:00', 8, 'Sem defeitos detetados.', 0, CONCAT('Order #', @o30, ' items were verified in good condition, stock replenished, and status updated to CLOSED by ', @n_joana, '.'));

-- Order 31 | 2026-11-23 | IT (admin) | Joana | ONGOING (em posse)
INSERT INTO `Orders` (`UserId`, `ApproverId`, `CreationDate`, `Status`, `ExpectedDeliveryDate`)
VALUES (@u_admin, @u_joana, '2026-11-23 11:00:00', 3, '2026-11-27 11:00:00');
SET @o31 = LAST_INSERT_ID();
INSERT INTO `OrderItems` (`OrderId`, `EquipmentId`, `Quantity`) VALUES
(@o31, @eq_galaxy, 1), (@o31, @eq_sony, 1);
INSERT INTO `Trackings` (`UserId`, `ApproverId`, `OrderId`, `Date`, `Status`, `Comments`, `IsRead`, `NotificationMessage`) VALUES
(@u_admin, @u_joana, @o31, '2026-11-23 11:55:00', 2, 'Aprovado.', 1, CONCAT('Order #', @o31, ' status updated to APPROVED by ', @n_joana, '.')),
(@u_admin, @u_joana, @o31, '2026-11-24 15:00:00', 3, 'Entregue.', 0, CONCAT('Order #', @o31, ' status updated to ONGOING by ', @n_joana, '.'));

-- Order 32 | 2026-11-24 | IT (Rafael Mendes - Trainee) | André Ferreira | CLOSED (devolvido bom estado)
INSERT INTO `Orders` (`UserId`, `ApproverId`, `CreationDate`, `Status`, `ExpectedDeliveryDate`)
VALUES (@u_rafael, @u_andre, '2026-11-24 10:00:00', 8, '2026-11-28 10:00:00');
SET @o32 = LAST_INSERT_ID();
INSERT INTO `OrderItems` (`OrderId`, `EquipmentId`, `Quantity`) VALUES
(@o32, @eq_webcam, 1), (@o32, @eq_teclado, 1);
INSERT INTO `Trackings` (`UserId`, `ApproverId`, `OrderId`, `Date`, `Status`, `Comments`, `IsRead`, `NotificationMessage`) VALUES
(@u_rafael, @u_andre, @o32, '2026-11-24 11:30:00', 2, 'Aprovado para suporte a workshops internos.', 1, CONCAT('Order #', @o32, ' status updated to APPROVED by ', @n_andre, '.')),
(@u_rafael, @u_andre, @o32, '2026-11-25 09:15:00', 3, 'Entregue.', 1, CONCAT('Order #', @o32, ' status updated to ONGOING by ', @n_andre, '.')),
(@u_rafael, @u_andre, @o32, '2026-12-02 14:00:00', 6, 'Devolvido após conclusão dos workshops.', 1, CONCAT('Order #', @o32, ' items were returned and status updated to RETURNED by ', @n_andre, '.')),
(@u_rafael, @u_andre, @o32, '2026-12-03 10:00:00', 8, 'Verificado em ótimo estado.', 0, CONCAT('Order #', @o32, ' items were verified in good condition, stock replenished, and status updated to CLOSED by ', @n_andre, '.'));

-- Order 33 | 2026-11-25 | DEV (Francisca) | Joana | RETURNED (aguarda inspeção IT)
INSERT INTO `Orders` (`UserId`, `ApproverId`, `CreationDate`, `Status`, `ExpectedDeliveryDate`)
VALUES (@u_francisca, @u_joana, '2026-11-25 09:00:00', 6, '2026-11-30 09:00:00');
SET @o33 = LAST_INSERT_ID();
INSERT INTO `OrderItems` (`OrderId`, `EquipmentId`, `Quantity`) VALUES
(@o33, @eq_iphone, 1), (@o33, @eq_webcam, 1);
INSERT INTO `Trackings` (`UserId`, `ApproverId`, `OrderId`, `Date`, `Status`, `Comments`, `IsRead`, `NotificationMessage`) VALUES
(@u_francisca, @u_joana, @o33, '2026-11-25 10:15:00', 2, 'Aprovado para testes QA.', 1, CONCAT('Order #', @o33, ' status updated to APPROVED by ', @n_joana, '.')),
(@u_francisca, @u_joana, @o33, '2026-11-26 14:00:00', 3, 'Entregue.', 1, CONCAT('Order #', @o33, ' status updated to ONGOING by ', @n_joana, '.')),
(@u_francisca, @u_joana, @o33, '2026-12-03 17:00:00', 6, 'Devolvido no final do sprint; aguarda verificação.', 0, CONCAT('Order #', @o33, ' items were returned and status updated to RETURNED by ', @n_joana, '.'));

-- Order 34 | 2026-11-26 | SALES (Catarina) | Beatriz | ONGOING (em posse)
INSERT INTO `Orders` (`UserId`, `ApproverId`, `CreationDate`, `Status`, `ExpectedDeliveryDate`)
VALUES (@u_catarina, @u_beatriz, '2026-11-26 11:30:00', 3, '2026-12-02 11:30:00');
SET @o34 = LAST_INSERT_ID();
INSERT INTO `OrderItems` (`OrderId`, `EquipmentId`, `Quantity`) VALUES
(@o34, @eq_galaxy, 1), (@o34, @eq_backpack, 1), (@o34, @eq_charger, 1);
INSERT INTO `Trackings` (`UserId`, `ApproverId`, `OrderId`, `Date`, `Status`, `Comments`, `IsRead`, `NotificationMessage`) VALUES
(@u_catarina, @u_beatriz, @o34, '2026-11-26 15:00:00', 2, 'Aprovado para visitas a clientes.', 1, CONCAT('Order #', @o34, ' status updated to APPROVED by ', @n_beatriz, '.')),
(@u_catarina, @u_beatriz, @o34, '2026-11-27 10:30:00', 3, 'Entregue no piso 3.', 0, CONCAT('Order #', @o34, ' status updated to ONGOING by ', @n_beatriz, '.'));

-- Order 35 | 2026-11-28 (Sáb) | ACCOUNTING (Diogo) | admin | ONGOING (em posse)
INSERT INTO `Orders` (`UserId`, `ApproverId`, `CreationDate`, `Status`, `ExpectedDeliveryDate`)
VALUES (@u_diogo, @u_admin, '2026-11-28 10:00:00', 3, '2026-12-04 10:00:00');
SET @o35 = LAST_INSERT_ID();
INSERT INTO `OrderItems` (`OrderId`, `EquipmentId`, `Quantity`) VALUES
(@o35, @eq_lenovo, 1), (@o35, @eq_cable, 2);
INSERT INTO `Trackings` (`UserId`, `ApproverId`, `OrderId`, `Date`, `Status`, `Comments`, `IsRead`, `NotificationMessage`) VALUES
(@u_diogo, @u_admin, @o35, '2026-11-30 09:30:00', 2, 'Aprovado.', 1, CONCAT('Order #', @o35, ' status updated to APPROVED by ', @n_admin, '.')),
(@u_diogo, @u_admin, @o35, '2026-12-01 11:00:00', 3, 'Entregue.', 0, CONCAT('Order #', @o35, ' status updated to ONGOING by ', @n_admin, '.'));

-- Order 36 | 2026-11-30 | HR (Ricardo) | Beatriz | REJECTED
INSERT INTO `Orders` (`UserId`, `ApproverId`, `CreationDate`, `Status`, `ExpectedDeliveryDate`)
VALUES (@u_ricardo, @u_beatriz, '2026-11-30 14:15:00', 4, '2026-12-07 14:15:00');
SET @o36 = LAST_INSERT_ID();
INSERT INTO `OrderItems` (`OrderId`, `EquipmentId`, `Quantity`) VALUES
(@o36, @eq_sony, 2);
INSERT INTO `Trackings` (`UserId`, `ApproverId`, `OrderId`, `Date`, `Status`, `Comments`, `IsRead`, `NotificationMessage`) VALUES
(@u_ricardo, @u_beatriz, @o36, '2026-11-30 16:00:00', 1, 'A confirmar política de áudio.', 1, CONCAT('Order #', @o36, ' status updated to PENDING by ', @n_beatriz, '.')),
(@u_ricardo, @u_beatriz, @o36, '2026-12-01 10:30:00', 4, 'Permitido apenas 1 par de auscultadores por colaborador.', 0, CONCAT('Order #', @o36, ' status updated to REJECTED by ', @n_beatriz, '. Comments: Permitido apenas 1 par de auscultadores por colaborador.'));

-- ==================== DEZEMBRO 2026 (8 pedidos: dias 1 a 4) =================

-- Order 37 | 2026-12-01 | MARKETING (Pedro) | admin | APPROVED (com alteração de data expectável)
INSERT INTO `Orders` (`UserId`, `ApproverId`, `CreationDate`, `Status`, `ExpectedDeliveryDate`)
VALUES (@u_pedro, @u_admin, '2026-12-01 09:30:00', 2, '2026-12-09 09:30:00');
SET @o37 = LAST_INSERT_ID();
INSERT INTO `OrderItems` (`OrderId`, `EquipmentId`, `Quantity`) VALUES
(@o37, @eq_macbook, 1), (@o37, @eq_rato, 1), (@o37, @eq_teclado, 1);
INSERT INTO `Trackings` (`UserId`, `ApproverId`, `OrderId`, `Date`, `Status`, `Comments`, `IsRead`, `NotificationMessage`) VALUES
(@u_pedro, @u_admin, @o37, '2026-12-01 12:00:00', 2, 'Aprovado e em preparação de imagem corporativa.', 1, CONCAT('Order #', @o37, ' status updated to APPROVED by ', @n_admin, '.')),
(@u_pedro, @u_admin, @o37, '2026-12-02 10:00:00', 2, 'Entrega ajustada para 2026-12-09 por agenda de configuração.', 0, CONCAT('Order #', @o37, ' expected delivery date updated to 2026-12-09 by ', @n_admin, '.'));

-- Order 38 | 2026-12-01 | DEV (Tiago) | Joana | BLOCKED (pede 3x MacBook, stock final = 1)
INSERT INTO `Orders` (`UserId`, `ApproverId`, `CreationDate`, `Status`, `ExpectedDeliveryDate`)
VALUES (@u_tiago, @u_joana, '2026-12-01 15:00:00', 5, '2026-12-10 15:00:00');
SET @o38 = LAST_INSERT_ID();
INSERT INTO `OrderItems` (`OrderId`, `EquipmentId`, `Quantity`) VALUES
(@o38, @eq_macbook, 3);
INSERT INTO `Trackings` (`UserId`, `ApproverId`, `OrderId`, `Date`, `Status`, `Comments`, `IsRead`, `NotificationMessage`) VALUES
(@u_tiago, @u_joana, @o38, '2026-12-01 16:20:00', 5, 'A aguardar entrada de novo lote de MacBook Pro.', 0, CONCAT('Order #', @o38, ' was blocked due to insufficient stock for: Portátil MacBook Pro 14" M3 (requested: 3, available: 1).'));

-- Order 39 | 2026-12-02 | ACCOUNTING (Sofia) | André Ferreira | APPROVED (aguarda levantamento)
INSERT INTO `Orders` (`UserId`, `ApproverId`, `CreationDate`, `Status`, `ExpectedDeliveryDate`)
VALUES (@u_sofia, @u_andre, '2026-12-02 10:15:00', 2, '2026-12-08 10:15:00');
SET @o39 = LAST_INSERT_ID();
INSERT INTO `OrderItems` (`OrderId`, `EquipmentId`, `Quantity`) VALUES
(@o39, @eq_mon27, 1), (@o39, @eq_jabra, 1);
INSERT INTO `Trackings` (`UserId`, `ApproverId`, `OrderId`, `Date`, `Status`, `Comments`, `IsRead`, `NotificationMessage`) VALUES
(@u_sofia, @u_andre, @o39, '2026-12-02 12:00:00', 2, 'Pronto para levantamento no piso 2.', 0, CONCAT('Order #', @o39, ' status updated to APPROVED by ', @n_andre, '.'));

-- Order 40 | 2026-12-02 | SALES (Miguel) | Beatriz | BLOCKED (pede 2x iPhone, stock final = 1)
INSERT INTO `Orders` (`UserId`, `ApproverId`, `CreationDate`, `Status`, `ExpectedDeliveryDate`)
VALUES (@u_miguel, @u_beatriz, '2026-12-02 14:00:00', 5, '2026-12-11 14:00:00');
SET @o40 = LAST_INSERT_ID();
INSERT INTO `OrderItems` (`OrderId`, `EquipmentId`, `Quantity`) VALUES
(@o40, @eq_iphone, 2);
INSERT INTO `Trackings` (`UserId`, `ApproverId`, `OrderId`, `Date`, `Status`, `Comments`, `IsRead`, `NotificationMessage`) VALUES
(@u_miguel, @u_beatriz, @o40, '2026-12-02 15:00:00', 1, 'A verificar disponibilidade de iPhones.', 1, CONCAT('Order #', @o40, ' status updated to PENDING by ', @n_beatriz, '.')),
(@u_miguel, @u_beatriz, @o40, '2026-12-02 16:30:00', 5, 'Apenas 1 unidade disponível em stock; encomenda ao fornecedor em curso.', 0, CONCAT('Order #', @o40, ' was blocked due to insufficient stock for: iPhone 15 Pro 256GB (requested: 2, available: 1).'));

-- Order 41 | 2026-12-03 | MARKETING (Mariana) | Beatriz | PENDING
INSERT INTO `Orders` (`UserId`, `ApproverId`, `CreationDate`, `Status`, `ExpectedDeliveryDate`)
VALUES (@u_mariana, @u_beatriz, '2026-12-03 10:00:00', 1, '2026-12-12 10:00:00');
SET @o41 = LAST_INSERT_ID();
INSERT INTO `OrderItems` (`OrderId`, `EquipmentId`, `Quantity`) VALUES
(@o41, @eq_sony, 1), (@o41, @eq_charger, 1), (@o41, @eq_cable, 2);
INSERT INTO `Trackings` (`UserId`, `ApproverId`, `OrderId`, `Date`, `Status`, `Comments`, `IsRead`, `NotificationMessage`) VALUES
(@u_mariana, @u_beatriz, @o41, '2026-12-03 11:15:00', 1, 'Pedido em revisão pela equipa de IT.', 0, CONCAT('Order #', @o41, ' status updated to PENDING by ', @n_beatriz, '.'));

-- Order 42 | 2026-12-03 | IT (Rafael Mendes - Trainee) | André Ferreira | PENDING
INSERT INTO `Orders` (`UserId`, `ApproverId`, `CreationDate`, `Status`, `ExpectedDeliveryDate`)
VALUES (@u_rafael, @u_andre, '2026-12-03 15:30:00', 1, '2026-12-14 15:30:00');
SET @o42 = LAST_INSERT_ID();
INSERT INTO `OrderItems` (`OrderId`, `EquipmentId`, `Quantity`) VALUES
(@o42, @eq_dock, 1), (@o42, @eq_charger, 1);
INSERT INTO `Trackings` (`UserId`, `ApproverId`, `OrderId`, `Date`, `Status`, `Comments`, `IsRead`, `NotificationMessage`) VALUES
(@u_rafael, @u_andre, @o42, '2026-12-03 16:45:00', 1, 'A confirmar disponibilidade para o posto de suporte IT.', 0, CONCAT('Order #', @o42, ' status updated to PENDING by ', @n_andre, '.'));

-- Order 43 | 2026-12-04 | HR (Ricardo) | NULL | OPENED (novo pedido, sem aprovador)
INSERT INTO `Orders` (`UserId`, `ApproverId`, `CreationDate`, `Status`, `ExpectedDeliveryDate`)
VALUES (@u_ricardo, NULL, '2026-12-04 09:15:00', 0, '2026-12-15 09:15:00');
SET @o43 = LAST_INSERT_ID();
INSERT INTO `OrderItems` (`OrderId`, `EquipmentId`, `Quantity`) VALUES
(@o43, @eq_webcam, 1), (@o43, @eq_rato, 1), (@o43, @eq_backpack, 1);

-- Order 44 | 2026-12-04 | IT (André Ferreira) | NULL | OPENED (novo pedido, sem aprovador)
INSERT INTO `Orders` (`UserId`, `ApproverId`, `CreationDate`, `Status`, `ExpectedDeliveryDate`)
VALUES (@u_andre, NULL, '2026-12-04 11:30:00', 0, '2026-12-16 11:30:00');
SET @o44 = LAST_INSERT_ID();
INSERT INTO `OrderItems` (`OrderId`, `EquipmentId`, `Quantity`) VALUES
(@o44, @eq_mon32, 1), (@o44, @eq_cable, 2);

-- ----------------------------------------------------------------------------
-- 5. Atualizar Stock real dos equipamentos conforme regras do OrderService:
--    Deduz stock apenas para pedidos aprovados que ainda não foram repostos:
--      Status 2 (APPROVED), 3 (ONGOING), 6 (RETURNED), 7 (RETURNREJECTED)
-- ----------------------------------------------------------------------------
UPDATE `Equipments` e
INNER JOIN (
    SELECT oi.`EquipmentId`, SUM(oi.`Quantity`) AS `DeductedQty`
    FROM `OrderItems` oi
    INNER JOIN `Orders` o ON o.`Id` = oi.`OrderId`
    WHERE o.`Status` IN (2, 3, 6, 7)
    GROUP BY oi.`EquipmentId`
) d ON d.`EquipmentId` = e.`Id`
SET e.`Stock` = e.`Stock` - d.`DeductedQty`
WHERE e.`Id` > 0;

-- ----------------------------------------------------------------------------
-- 6. Notificações de Stock (alertas de stock baixo e pedidos bloqueados)
-- ----------------------------------------------------------------------------
INSERT INTO `StockNotifications` (`ApproverId`, `EquipmentId`, `Message`, `IsRead`) VALUES
(@u_admin,   @eq_macbook, CONCAT('Low stock alert for ''Portátil MacBook Pro 14" M3''. Current stock: ', (SELECT `Stock` FROM `Equipments` WHERE `Id` = @eq_macbook), ' (MinStock: 2).'), 1),
(@u_joana,   @eq_iphone,  CONCAT('Low stock alert for ''iPhone 15 Pro 256GB''. Current stock: ', (SELECT `Stock` FROM `Equipments` WHERE `Id` = @eq_iphone), ' (MinStock: 2).'), 1),
(@u_joana,   @eq_macbook, CONCAT('Insufficient stock for ''Portátil MacBook Pro 14" M3'' on Order #', @o38, '. Requested: 3, Available: ', (SELECT `Stock` FROM `Equipments` WHERE `Id` = @eq_macbook), '.'), 0),
(@u_beatriz, @eq_iphone,  CONCAT('Insufficient stock for ''iPhone 15 Pro 256GB'' on Order #', @o40, '. Requested: 2, Available: ', (SELECT `Stock` FROM `Equipments` WHERE `Id` = @eq_iphone), '.'), 0);

COMMIT;

-- ----------------------------------------------------------------------------
-- 7. Recarregar o Star Schema OLAP
-- ----------------------------------------------------------------------------
CALL `sp_refresh_olap`();

-- Resumo final
SELECT
    (SELECT COUNT(*) FROM `Users`) AS `total_users`,
    (SELECT COUNT(*) FROM `Equipments`) AS `equipments`,
    (SELECT COUNT(*) FROM `Orders`) AS `orders_oltp`,
    (SELECT COUNT(*) FROM `OrderItems`) AS `order_items_oltp`,
    (SELECT COUNT(*) FROM `Trackings`) AS `trackings`,
    (SELECT COUNT(*) FROM `StockNotifications`) AS `stock_notifications`,
    (SELECT COUNT(*) FROM `fact_orders`) AS `fact_orders_olap`,
    (SELECT COUNT(*) FROM `fact_order_items`) AS `fact_order_items_olap`;
