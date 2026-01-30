using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdminDashboardUi.Models
{
    [Table("Products")]
    public class Products
    {
        [Key]
        public int ProductId { get; set; }

        [MaxLength(50)]
        public string? ProductName { get; set; }

        [MaxLength(100)]
        public string? Description { get; set; }

        public decimal Price { get; set; } = 0.0M;

        public string? Color { get; set; }
	}
}
