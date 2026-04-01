using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace restAPI_test.Models
{
    [Table("orders")]
    public class Order
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("product_id")]
        [Required]
        public int ProductId { get; set; }

        [Column("product_name")]
        [MaxLength(100)]
        public string? ProductName { get; set; }

        [Column("quantity")]
        [Required]
        public int Quantity { get; set; }

        [Column("unit_price")]
        public double? UnitPrice { get; set; }

        [Column("total_price")]
        public double? TotalPrice { get; set; }

        [Column("order_date")]
        public DateTime? OrderDate { get; set; }
    }

    public class CreateOrderRequest
    {
        [Required]
        public int ProductId { get; set; }

        [Required]
        [Range(1, int.MaxValue, ErrorMessage = "La quantité doit être supérieure à 0")]
        public int Quantity { get; set; }
    }

    public class ProductDto
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public double Price { get; set; }
        public int Stock { get; set; }
    }
}