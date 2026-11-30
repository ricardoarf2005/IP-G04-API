using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AssetLog.Api.Models.Olap;

[Table("fact_order_items")]
public class FactOrderItem
{
    [Key]
    public int FactOrderItemKey { get; set; }

    // Chaves naturais / Dimensão degenerada
    public int OrderItemId { get; set; }
    public int OrderId { get; set; }

    // Chaves de Dimensão
    public int OrderDateKey { get; set; }
    public int? ReturnDateKey { get; set; }

    public int EquipmentKey { get; set; }
    public int RequesterUserKey { get; set; }
    public int DepartmentKey { get; set; }
    public int? ApproverUserKey { get; set; }
    public int OrderStatusKey { get; set; }
    public int ReturnConditionKey { get; set; }

    // Métricas ao nível do Item
    public int QuantityRequested { get; set; }
    public int QuantityReturned { get; set; }
    public int QuantityReturnedUndamaged { get; set; }
    public int QuantityReturnedDamaged { get; set; }

    // Navegações (para integridade referencial no Star Schema)
    public DimDate OrderDate { get; set; } = null!;
    public DimDate? ReturnDate { get; set; }
    public DimEquipment Equipment { get; set; } = null!;
    public DimUser RequesterUser { get; set; } = null!;
    public DimDepartment Department { get; set; } = null!;
    public DimUser? ApproverUser { get; set; }
    public DimOrderStatus OrderStatus { get; set; } = null!;
    public DimReturnCondition ReturnCondition { get; set; } = null!;
}
