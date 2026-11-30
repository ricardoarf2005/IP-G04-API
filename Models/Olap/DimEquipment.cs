using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AssetLog.Api.Models.Olap;

[Table("dim_equipment")]
public class DimEquipment
{
    [Key]
    public int EquipmentKey { get; set; }

    public int EquipmentId { get; set; }

    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    public int CategoryId { get; set; }

    [MaxLength(100)]
    public string CategoryName { get; set; } = string.Empty;

    public bool IsActive { get; set; }
    public int MinStock { get; set; }
}
