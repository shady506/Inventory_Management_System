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
    public class ProductsController : ControllerBase
    {
        private readonly IRepository<Product> _productRepository;

        public ProductsController(IRepository<Product> prdouctRepository)
        {
            _productRepository = prdouctRepository;
        }

        [HttpGet("")]
        public async Task<IActionResult> Index()
        {
            var Products = await _productRepository.GetAsync(includes: [e=>e.Category]);
            return Ok(Products);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Details(int id)
        {

            var product = await _productRepository.GetOneAsync(e => e.Id == id, includes: [e => e.Category]);
            if (product == null)
                return BadRequest();

            return Ok(product);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Product product)
        {
            await _productRepository.CreateAsync(product);
            await _productRepository.CommitAsync();
            return CreatedAtAction(nameof(Details), new { id = product.Id }, new
            {
                msg = "Created Product Successfully"
            }); 
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Edit(int id, Product product)
        {
            if (id != product.Id)
                return BadRequest();

            var ProductInDb = await _productRepository.GetOneAsync(e => e.Id == id, tracked: false);
            if (ProductInDb == null)
                return NotFound();

            _productRepository.Update(product);
            await _productRepository.CommitAsync();
            return Ok(new 
            {
                msg = "Updated Successfully"
            });
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var product = await _productRepository.GetOneAsync(e => e.Id == id);
            if (product == null)
                return NotFound();

            _productRepository.Delete(product);
            await _productRepository.CommitAsync();
            return Ok(new
            {
                msg = "Deleted Successfully"
            });
        }

    }
}
