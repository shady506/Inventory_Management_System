using System.Text.Json.Serialization;

namespace Inventory_Management_System.Models
{
    public class ProductWarehouse
    {
        public int ProductId { get; set; }
        public int WarehouseId { get; set; }
        public int Quantity { get; set; }
        
        public Product? Product { get; set; } 
       
        public Warehouse? Warehouse { get; set; }
    }
}
