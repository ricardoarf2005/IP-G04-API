using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AssetLog.Api.Models.Olap;

[Table("dim_user")]
public class DimUser
{
    [Key]
    public int UserKey { get; set; }

    public int UserId { get; set; }

    [MaxLength(200)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(255)]
    public string Email { get; set; } = string.Empty;

    public int RoleId { get; set; }

    [MaxLength(50)]
    public string RoleName { get; set; } = string.Empty;

    public int DepartmentId { get; set; }

    [MaxLength(50)]
    public string DepartmentName { get; set; } = string.Empty;

    public int TypeOfContractId { get; set; }

    [MaxLength(50)]
    public string TypeOfContractName { get; set; } = string.Empty;

    public bool IsActive { get; set; }
}
