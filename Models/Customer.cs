using System.ComponentModel.DataAnnotations.Schema;

namespace RestaurantOtomasyon.Models
{
    [Table("Musteriler")]
    public class Customer
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
    }
}
