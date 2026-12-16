using System.ComponentModel.DataAnnotations.Schema;

namespace BasicMVC.Models
{
    public class Item
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!; 
        public string? Description { get; set; }
        public double price { get; set; }

        public SerialNumber? SerialNumber { get; set; }

        public int? CategoryId { get; set; }
        [ForeignKey("CategoryId")]
        public Category? Category { get; set; }

        public List<ItemClient>? ItemClients { get; set; }
    }
}
