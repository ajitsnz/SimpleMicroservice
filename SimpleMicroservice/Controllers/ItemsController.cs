using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace SimpleMicroservice.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ItemsController : ControllerBase
    {
        private static readonly List<Item> Items = new List<Item>();
        private static int _nextId = 1;

        [HttpGet]
        public ActionResult<IEnumerable<Item>> Get() => Ok(Items);

        [HttpGet("{id}")]
        public ActionResult<Item> Get(int id)
        {
            var item = Items.FirstOrDefault(i => i.Id == id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        [HttpPost]
        public ActionResult<Item> Post(Item item)
        {
            item.Id = _nextId++;
            Items.Add(item);
            return CreatedAtAction(nameof(Get), new { id = item.Id }, item);
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, Item updated)
        {
            var item = Items.FirstOrDefault(i => i.Id == id);
            if (item == null) return NotFound();
            item.Name = updated.Name;
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var item = Items.FirstOrDefault(i => i.Id == id);
            if (item == null) return NotFound();
            Items.Remove(item);
            return NoContent();
        }

        [HttpPost("seed")]
        public IActionResult Seed()
        {
            Items.Clear();
            _nextId = 1;
            for (int i = 1; i <= 5; i++)
            {
                Items.Add(new Item { Id = _nextId++, Name = $"Seeded Item {i}" });
            }
            return Ok(Items);
        }
    }

    public class Item
    {
    public int Id { get; set; }
    public string? Name { get; set; }
    }
}
