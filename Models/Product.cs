using System.Text.Json.Serialization;

namespace Inventory_Management_System.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int CategoryId { get; set; }
        [JsonIgnore]
        public Category Category { get; set; } = null!;
        public decimal Price { get; set; }
        [JsonIgnore]
        public ICollection<ProductWarehouse> ProductWarehouses { get; set; } = new List<ProductWarehouse>();
    }
}
