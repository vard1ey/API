using Demoexam_API.Data;
using Demoexam_API.Models.DTOs;
using Demoexam_API.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Demoexam_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GoodiesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public GoodiesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<GoodieDto>>> GetGoodies()
        {
            var goodies = await _context.Goodies.ToListAsync();
            return Ok(goodies.Select(g => new GoodieDto
            {
                Id = g.Id,
                Name = g.Name,
                Description = g.Description,
                Price = g.Price,
                InStock = g.InStock,
                MinStock = g.MinStock,
                PropensityToSell = g.PropensityToSell
            }));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<GoodieDto>> GetGoodie(int id)
        {
            var goodie = await _context.Goodies.FindAsync(id);
            if (goodie == null)
                return NotFound(new { message = $"Товар с ID {id} не найден" });

            return Ok(new GoodieDto
            {
                Id = goodie.Id,
                Name = goodie.Name,
                Description = goodie.Description,
                Price = goodie.Price,
                InStock = goodie.InStock,
                MinStock = goodie.MinStock,
                PropensityToSell = goodie.PropensityToSell
            });
        }

        [HttpPost]
        public async Task<ActionResult<GoodieDto>> CreateGoodie(CreateGoodieDto createDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var goodie = new Goodie
            {
                Name = createDto.Name,
                Description = createDto.Description,
                Price = createDto.Price,
                InStock = createDto.InStock,
                MinStock = createDto.MinStock,
                PropensityToSell = createDto.PropensityToSell
            };

            _context.Goodies.Add(goodie);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetGoodie), new { id = goodie.Id }, new GoodieDto
            {
                Id = goodie.Id,
                Name = goodie.Name,
                Description = goodie.Description,
                Price = goodie.Price,
                InStock = goodie.InStock,
                MinStock = goodie.MinStock,
                PropensityToSell = goodie.PropensityToSell
            });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateGoodie(int id, CreateGoodieDto updateDto)
        {
            var goodie = await _context.Goodies.FindAsync(id);
            if (goodie == null)
                return NotFound(new { message = $"Товар с ID {id} не найден" });

            goodie.Name = updateDto.Name;
            goodie.Description = updateDto.Description;
            goodie.Price = updateDto.Price;
            goodie.InStock = updateDto.InStock;
            goodie.MinStock = updateDto.MinStock;
            goodie.PropensityToSell = updateDto.PropensityToSell;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteGoodie(int id)
        {
            var goodie = await _context.Goodies.FindAsync(id);
            if (goodie == null)
                return NotFound(new { message = $"Товар с ID {id} не найден" });

            _context.Goodies.Remove(goodie);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}