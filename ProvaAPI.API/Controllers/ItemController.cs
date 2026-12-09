using Microsoft.AspNetCore.Mvc;
using ProvaAPI.Domain.Entities;
using ProvaAPI.Service.Services;

namespace ProvaAPI.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ItemController : ControllerBase
    {
        private readonly IItemService _itemService;

        public ItemController(IItemService itemService)
        {
            _itemService = itemService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var items = _itemService.GetAll();
            if (items is null || !items.Any())
            {
                return NotFound("Nenhum registro encontrado.");
            }
            return Ok(items);
        }

        [HttpGet("buscar")]
        public IActionResult SearchByName([FromQuery] string nome = "")
        {
            var items = _itemService.SearchByName(nome);
            if (items is null || !items.Any())
            {
                return NotFound("Nenhum registro encontrado para o filtro informado.");
            }
            return Ok(items);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var item = _itemService.GetById(id);
            if (item is null)
            {
                return NotFound("Registro nao encontrado.");
            }
            return Ok(item);
        }

        [HttpPost]
        public IActionResult Add([FromBody] Item item)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _itemService.Add(item);
            return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] Item item)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var existing = _itemService.GetById(id);
            if (existing is null)
            {
                return NotFound("Registro nao encontrado.");
            }

            item.Id = id;
            _itemService.Update(item);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var existing = _itemService.GetById(id);
            if (existing is null)
            {
                return NotFound("Registro nao encontrado.");
            }

            _itemService.Delete(id);
            return NoContent();
        }
    }
}
