using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AssetLog.Api.Models.Olap;

[Table("dim_date")]
public class DimDate
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public int DateKey { get; set; } // Formato YYYYMMDD (ex.: 20261130)

    public DateOnly FullDate { get; set; }
    public int Year { get; set; }
    public int Quarter { get; set; }
    public int Month { get; set; }

    [MaxLength(20)]
    public string MonthName { get; set; } = string.Empty;

    public int Day { get; set; }
    public int DayOfWeek { get; set; }

    [MaxLength(20)]
    public string DayName { get; set; } = string.Empty;

    public int WeekOfYear { get; set; }
    public bool IsWeekend { get; set; }
}
