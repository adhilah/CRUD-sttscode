using Microsoft.AspNetCore.Mvc;
using ItemApi.Services;
using ItemApi.Models;

namespace ItemApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ItemsController : ControllerBase
    {
        private readonly IItemService _service;

        public ItemsController(IItemService service)
        {
            _service = service;
        }

        // GET ALL ITEMS
        [HttpGet]
        public IActionResult GetAll()
        {
            try
            {
                var items = _service.GetAll();
                return Ok(items); // 200
            }
            catch (Exception)
            {
                return StatusCode(500, "Internal server error");
            }
        }

        // GET ITEM BY ID
        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                var item = _service.GetById(id);

                if (item == null)
                    return NotFound(); // 404

                return Ok(item); // 200
            }
            catch (Exception)
            {
                return StatusCode(500);
            }
        }

        // ADD ITEM
        [HttpPost]
        public IActionResult Add(Item item)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(item.Title))
                    return BadRequest("Title cannot be empty"); // 400

                var newItem = _service.Add(item);

                return CreatedAtAction(nameof(GetById),
                    new { id = newItem.Id }, newItem); // 201
            }
            catch (Exception)
            {
                return StatusCode(500);
            }
        }

        // UPDATE ITEM
        [HttpPut("{id}")]
        public IActionResult Update(int id, Item item)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(item.Title))
                    return BadRequest("Title is required"); // 400

                var updated = _service.Update(id, item);

                if (!updated)
                    return NotFound(); // 404

                return NoContent(); // 204
            }
            catch (Exception)
            {
                return StatusCode(500);
            }
        }
    }
}