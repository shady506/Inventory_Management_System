using Inventory_Management_System.Repositories.IRepositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Inventory_Management_System.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("api/[area]/[controller]")]
    [ApiController]
    public class WarehousesController : ControllerBase
    {
        private readonly IRepository<Warehouse> _warehouseRepository;

        public WarehousesController(IRepository<Warehouse> warehouseRepository)
        {
            _warehouseRepository = warehouseRepository;
        }

        [HttpGet("")]
        public async Task<IActionResult> Index()
        {
            var Warehouses = await _warehouseRepository.GetAsync();
            return Ok(Warehouses);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Details(int id)
        {

            var category = await _warehouseRepository.GetOneAsync(e => e.Id == id);
            if (category == null)
                return BadRequest();

            return Ok(category);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Warehouse category)
        {
            await _warehouseRepository.CreateAsync(category);
            await _warehouseRepository.CommitAsync();
            return CreatedAtAction(nameof(Details), new { id = category.Id }, new
            {
                msg = "Created Warehouse Successfully"
            }); 
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Edit(int id, Warehouse category)
        {
            if (id != category.Id)
                return BadRequest();

            var WarehouseInDb = await _warehouseRepository.GetOneAsync(e => e.Id == id, tracked: false);
            if (WarehouseInDb == null)
                return NotFound();

            _warehouseRepository.Update(category);
            await _warehouseRepository.CommitAsync();
            return Ok(new 
            {
                msg = "Updated Successfully"
            });
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var category = await _warehouseRepository.GetOneAsync(e => e.Id == id);
            if (category == null)
                return NotFound();

            _warehouseRepository.Delete(category);
            await _warehouseRepository.CommitAsync();
            return Ok(new
            {
                msg = "Deleted Successfully"
            });
        }

    }
}
