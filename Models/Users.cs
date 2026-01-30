using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdminDashboardUi.Models
{
    [Table("Users")]
    public class Users
    {
        [Key]
        public int UserId { get; set; }

        [MaxLength(25)]
        public string? Name { get; set; }

        [MaxLength(25)]
        public string? Email { get; set; }

        [MaxLength(15)]
        public string? Role { get; set; }
        public string? password { get; set; }
	}
}
