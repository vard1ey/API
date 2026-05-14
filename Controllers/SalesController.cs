using Demoexam_API.Data;
using Demoexam_API.Models.DTOs;
using Demoexam_API.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Demoexam_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SalesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public SalesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<SaleDto>>> GetSales()
        {
            var sales = await _context.Sales.ToListAsync();
            return Ok(sales.Select(s => new SaleDto
            {
                Id = s.Id,
                MachineId = s.MachineId,
                ProductId = s.ProductId,
                Quantity = s.Quantity,
                SaleSum = s.SaleSum,
                SaleDateTime = s.SaleDateTime,
                PaymentType = s.PaymentType
            }));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SaleDto>> GetSale(int id)
        {
            var sale = await _context.Sales.FindAsync(id);
            if (sale == null)
                return NotFound(new { message = $"Продажа с ID {id} не найдена" });

            return Ok(new SaleDto
            {
                Id = sale.Id,
                MachineId = sale.MachineId,
                ProductId = sale.ProductId,
                Quantity = sale.Quantity,
                SaleSum = sale.SaleSum,
                SaleDateTime = sale.SaleDateTime,
                PaymentType = sale.PaymentType
            });
        }

        [HttpGet("machine/{machineId}")]
        public async Task<ActionResult<IEnumerable<SaleDto>>> GetSalesByMachine(int machineId)
        {
            var sales = await _context.Sales.Where(s => s.MachineId == machineId).ToListAsync();
            return Ok(sales.Select(s => new SaleDto
            {
                Id = s.Id,
                MachineId = s.MachineId,
                ProductId = s.ProductId,
                Quantity = s.Quantity,
                SaleSum = s.SaleSum,
                SaleDateTime = s.SaleDateTime,
                PaymentType = s.PaymentType
            }));
        }

        [HttpPost]
        public async Task<ActionResult<SaleDto>> CreateSale(CreateSaleDto createDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var goodie = await _context.Goodies.FindAsync(createDto.ProductId);
            if (goodie != null && goodie.InStock >= createDto.Quantity)
            {
                goodie.InStock -= createDto.Quantity;
            }

            var sale = new Sale
            {
                MachineId = createDto.MachineId,
                ProductId = createDto.ProductId,
                Quantity = createDto.Quantity,
                SaleSum = createDto.SaleSum,
                SaleDateTime = createDto.SaleDateTime,
                PaymentType = createDto.PaymentType
            };

            _context.Sales.Add(sale);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetSale), new { id = sale.Id }, new SaleDto
            {
                Id = sale.Id,
                MachineId = sale.MachineId,
                ProductId = sale.ProductId,
                Quantity = sale.Quantity,
                SaleSum = sale.SaleSum,
                SaleDateTime = sale.SaleDateTime,
                PaymentType = sale.PaymentType
            });
        }
    }
}