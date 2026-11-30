using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AssetLog.Api.Models.Olap;

[Table("fact_orders")]
public class FactOrder
{
    [Key]
    public int FactOrderKey { get; set; }

    // Dimensão degenerada (ID do pedido OLTP)
    public int OrderId { get; set; }

    // Chaves de Dimensão
    public int OrderDateKey { get; set; }
    public int? ApprovalDateKey { get; set; }
    public int? ReturnDateKey { get; set; }

    public int RequesterUserKey { get; set; }
    public int DepartmentKey { get; set; }
    public int? ApproverUserKey { get; set; }
    public int OrderStatusKey { get; set; }
    public int ReturnConditionKey { get; set; }

    // Métricas ao nível do Pedido
    public int TotalItemsRequested { get; set; }
    public int TotalItemsReturned { get; set; }
    public bool IsApproved { get; set; }
    public bool IsReturned { get; set; }
    public bool IsDamaged { get; set; }

    [Column(TypeName = "decimal(12,2)")]
    public decimal? ApprovalTimeMinutes { get; set; }

    [Column(TypeName = "decimal(12,2)")]
    public decimal? ApprovalTimeHours { get; set; }

    // Navegações (para integridade referencial no Star Schema)
    public DimDate OrderDate { get; set; } = null!;
    public DimDate? ApprovalDate { get; set; }
    public DimDate? ReturnDate { get; set; }
    public DimUser RequesterUser { get; set; } = null!;
    public DimDepartment Department { get; set; } = null!;
    public DimUser? ApproverUser { get; set; }
    public DimOrderStatus OrderStatus { get; set; } = null!;
    public DimReturnCondition ReturnCondition { get; set; } = null!;
}
