using Demoexam_API.Data;
using Demoexam_API.Models.DTOs;
using Demoexam_API.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Demoexam_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MaintenancesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public MaintenancesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<MaintenanceDto>>> GetMaintenances()
        {
            var maintenances = await _context.Maintenances.ToListAsync();
            return Ok(maintenances.Select(m => new MaintenanceDto
            {
                Id = m.Id,
                MachineId = m.MachineId,
                MaintenanceDate = m.MaintenanceDate,
                Description = m.Description,
                Problems = m.Problems,
                DoneByUser = m.DoneByUser
            }));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MaintenanceDto>> GetMaintenance(int id)
        {
            var maintenance = await _context.Maintenances.FindAsync(id);
            if (maintenance == null)
                return NotFound(new { message = $"Запись обслуживания с ID {id} не найдена" });

            return Ok(new MaintenanceDto
            {
                Id = maintenance.Id,
                MachineId = maintenance.MachineId,
                MaintenanceDate = maintenance.MaintenanceDate,
                Description = maintenance.Description,
                Problems = maintenance.Problems,
                DoneByUser = maintenance.DoneByUser
            });
        }

        [HttpPost]
        public async Task<ActionResult<MaintenanceDto>> CreateMaintenance(CreateMaintenanceDto createDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var maintenance = new Maintenance
            {
                MachineId = createDto.MachineId,
                MaintenanceDate = createDto.MaintenanceDate,
                Description = createDto.Description,
                Problems = createDto.Problems,
                DoneByUser = createDto.DoneByUser
            };

            _context.Maintenances.Add(maintenance);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetMaintenance), new { id = maintenance.Id }, new MaintenanceDto
            {
                Id = maintenance.Id,
                MachineId = maintenance.MachineId,
                MaintenanceDate = maintenance.MaintenanceDate,
                Description = maintenance.Description,
                Problems = maintenance.Problems,
                DoneByUser = maintenance.DoneByUser
            });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateMaintenance(int id, CreateMaintenanceDto updateDto)
        {
            var maintenance = await _context.Maintenances.FindAsync(id);
            if (maintenance == null)
                return NotFound(new { message = $"Запись обслуживания с ID {id} не найдена" });

            maintenance.MachineId = updateDto.MachineId;
            maintenance.MaintenanceDate = updateDto.MaintenanceDate;
            maintenance.Description = updateDto.Description;
            maintenance.Problems = updateDto.Problems;
            maintenance.DoneByUser = updateDto.DoneByUser;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteMaintenance(int id)
        {
            var maintenance = await _context.Maintenances.FindAsync(id);
            if (maintenance == null)
                return NotFound(new { message = $"Запись обслуживания с ID {id} не найдена" });

            _context.Maintenances.Remove(maintenance);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}