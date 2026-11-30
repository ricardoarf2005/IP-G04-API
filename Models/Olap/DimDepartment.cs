using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AssetLog.Api.Models.Olap;

[Table("dim_department")]
public class DimDepartment
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int DepartmentKey { get; set; }

    public int DepartmentId { get; set; }

    [MaxLength(50)]
    public string DepartmentName { get; set; } = string.Empty;
}
