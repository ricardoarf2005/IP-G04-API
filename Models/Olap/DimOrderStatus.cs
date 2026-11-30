using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AssetLog.Api.Models.Olap;

[Table("dim_order_status")]
public class DimOrderStatus
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int OrderStatusKey { get; set; }

    public int StatusId { get; set; }

    [MaxLength(50)]
    public string StatusName { get; set; } = string.Empty;
}
