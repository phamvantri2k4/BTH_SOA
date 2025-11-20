using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ReportingService.Models;

public class OrderReport
{
    public int Id { get; set; }

    [Required]
    public int OrderId { get; set; }

    [MaxLength(150)]
    public string CustomerName { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalAmount { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal TotalCost { get; set; }

    [MaxLength(50)]
    public string Status { get; set; } = "Pending";

    public DateTime CreatedAt { get; set; }
    public DateTime? FulfilledAt { get; set; }

    [NotMapped]
    public decimal Profit => TotalAmount - TotalCost;
}

