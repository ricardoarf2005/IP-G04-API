using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AssetLog.Api.Models.Olap;

[Table("dim_return_condition")]
public class DimReturnCondition
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int ReturnConditionKey { get; set; }

    [MaxLength(30)]
    public string ConditionCode { get; set; } = string.Empty;

    [MaxLength(50)]
    public string ConditionName { get; set; } = string.Empty;

    public bool IsReturned { get; set; }
    public bool IsDamaged { get; set; }
}
