using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Demo.Models;

[Table("Product")] // TÊN BẢNG TRONG DB
public class Product
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("category")]
    public string? Category { get; set; }

    [Column("description")]
    public string Description { get; set; } = string.Empty;

    [Column("createdAt")]
    public DateTime CreatedAt { get; set; }
}
