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
    public class CategoriesController : ControllerBase
    {
        private readonly IRepository<Category> _categoryRepository;

        public CategoriesController(IRepository<Category> categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }

        [HttpGet("")]
        public async Task<IActionResult> Index()
        {
            var Categories = await _categoryRepository.GetAsync();
            return Ok(Categories);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> Details(int id)
        {

            var category = await _categoryRepository.GetOneAsync(e => e.Id == id);
            if (category == null)
                return BadRequest();

            return Ok(category);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Category category)
        {
            await _categoryRepository.CreateAsync(category);
            await _categoryRepository.CommitAsync();
            return CreatedAtAction(nameof(Details), new { id = category.Id }, new
            {
                msg = "Created Category Successfully"
            }); 
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Edit(int id, Category category)
        {
            if (id != category.Id)
                return BadRequest();

            var CategoryInDb = await _categoryRepository.GetOneAsync(e => e.Id == id, tracked: false);
            if (CategoryInDb == null)
                return NotFound();

            _categoryRepository.Update(category);
            await _categoryRepository.CommitAsync();
            return Ok(new 
            {
                msg = "Updated Successfully"
            });
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var category = await _categoryRepository.GetOneAsync(e => e.Id == id);
            if (category == null)
                return NotFound();

            _categoryRepository.Delete(category);
            await _categoryRepository.CommitAsync();
            return Ok(new
            {
                msg = "Deleted Successfully"
            });
        }

    }
}
