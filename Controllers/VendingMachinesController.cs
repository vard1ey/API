using Demoexam_API.Data;
using Demoexam_API.Models.DTOs;
using Demoexam_API.Models.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Demoexam_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VendingMachinesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public VendingMachinesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<VendingMachineDto>>> GetVendingMachines()
        {
            var machines = await _context.VendingMachines.ToListAsync();
            return Ok(machines.Select(m => new VendingMachineDto
            {
                Id = m.Id,
                Location = m.Location,
                Model = m.Model,
                PaymentType = m.PaymentType,
                FullIncome = m.FullIncome,
                SerialNumber = m.SerialNumber,
                InventoryNumber = m.InventoryNumber,
                Manufacturer = m.Manufacturer,
                ManufactureDate = m.ManufactureDate,
                DateOfCommissioning = m.DateOfCommissioning,
                LastVerificationDate = m.LastVerificationDate,
                VerificationInterval = m.VerificationInterval,
                ResourceHours = m.ResourceHours,
                DateOfNextFixing = m.DateOfNextFixing,
                MaintenanceTimeHours = m.MaintenanceTimeHours,
                MachineStatus = m.MachineStatus,
                Country = m.Country,
                InventoryDate = m.InventoryDate,
                TheLastCheckByUser = m.TheLastCheckByUser,
                CreatedAt = m.CreatedAt
            }));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<VendingMachineDto>> GetVendingMachine(int id)
        {
            var machine = await _context.VendingMachines.FindAsync(id);
            if (machine == null)
                return NotFound(new { message = $"Аппарат с ID {id} не найден" });

            return Ok(new VendingMachineDto
            {
                Id = machine.Id,
                Location = machine.Location,
                Model = machine.Model,
                PaymentType = machine.PaymentType,
                FullIncome = machine.FullIncome,
                SerialNumber = machine.SerialNumber,
                InventoryNumber = machine.InventoryNumber,
                Manufacturer = machine.Manufacturer,
                ManufactureDate = machine.ManufactureDate,
                DateOfCommissioning = machine.DateOfCommissioning,
                LastVerificationDate = machine.LastVerificationDate,
                VerificationInterval = machine.VerificationInterval,
                ResourceHours = machine.ResourceHours,
                DateOfNextFixing = machine.DateOfNextFixing,
                MaintenanceTimeHours = machine.MaintenanceTimeHours,
                MachineStatus = machine.MachineStatus,
                Country = machine.Country,
                InventoryDate = machine.InventoryDate,
                TheLastCheckByUser = machine.TheLastCheckByUser,
                CreatedAt = machine.CreatedAt
            });
        }

        [HttpPost]
        public async Task<ActionResult<VendingMachineDto>> CreateVendingMachine(CreateVendingMachineDto dto)
        {
            var machine = new VendingMachine
            {
                Location = dto.Location,
                Model = dto.Model,
                PaymentType = dto.PaymentType,
                FullIncome = dto.FullIncome,
                SerialNumber = dto.SerialNumber,
                InventoryNumber = dto.InventoryNumber,
                Manufacturer = dto.Manufacturer,
                ManufactureDate = dto.ManufactureDate,
                DateOfCommissioning = dto.DateOfCommissioning,
                LastVerificationDate = dto.LastVerificationDate,
                VerificationInterval = dto.VerificationInterval,
                ResourceHours = dto.ResourceHours,
                DateOfNextFixing = dto.DateOfNextFixing,
                MaintenanceTimeHours = dto.MaintenanceTimeHours,
                MachineStatus = dto.MachineStatus,
                Country = dto.Country,
                InventoryDate = dto.InventoryDate,
                TheLastCheckByUser = dto.TheLastCheckByUser,
                CreatedAt = DateTime.UtcNow
            };

            _context.VendingMachines.Add(machine);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetVendingMachine), new { id = machine.Id }, new VendingMachineDto
            {
                Id = machine.Id,
                Location = machine.Location,
                Model = machine.Model,
                PaymentType = machine.PaymentType,
                FullIncome = machine.FullIncome,
                SerialNumber = machine.SerialNumber,
                InventoryNumber = machine.InventoryNumber,
                Manufacturer = machine.Manufacturer,
                ManufactureDate = machine.ManufactureDate,
                DateOfCommissioning = machine.DateOfCommissioning,
                LastVerificationDate = machine.LastVerificationDate,
                VerificationInterval = machine.VerificationInterval,
                ResourceHours = machine.ResourceHours,
                DateOfNextFixing = machine.DateOfNextFixing,
                MaintenanceTimeHours = machine.MaintenanceTimeHours,
                MachineStatus = machine.MachineStatus,
                Country = machine.Country,
                InventoryDate = machine.InventoryDate,
                TheLastCheckByUser = machine.TheLastCheckByUser,
                CreatedAt = machine.CreatedAt
            });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateVendingMachine(int id, CreateVendingMachineDto dto)
        {
            var machine = await _context.VendingMachines.FindAsync(id);
            if (machine == null)
                return NotFound(new { message = $"Аппарат с ID {id} не найден" });

            machine.Location = dto.Location;
            machine.Model = dto.Model;
            machine.PaymentType = dto.PaymentType;
            machine.FullIncome = dto.FullIncome;
            machine.SerialNumber = dto.SerialNumber;
            machine.InventoryNumber = dto.InventoryNumber;
            machine.Manufacturer = dto.Manufacturer;
            machine.ManufactureDate = dto.ManufactureDate;
            machine.DateOfCommissioning = dto.DateOfCommissioning;
            machine.LastVerificationDate = dto.LastVerificationDate;
            machine.VerificationInterval = dto.VerificationInterval;
            machine.ResourceHours = dto.ResourceHours;
            machine.DateOfNextFixing = dto.DateOfNextFixing;
            machine.MaintenanceTimeHours = dto.MaintenanceTimeHours;
            machine.MachineStatus = dto.MachineStatus;
            machine.Country = dto.Country;
            machine.InventoryDate = dto.InventoryDate;
            machine.TheLastCheckByUser = dto.TheLastCheckByUser;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteVendingMachine(int id)
        {
            var machine = await _context.VendingMachines.FindAsync(id);
            if (machine == null)
                return NotFound();

            _context.VendingMachines.Remove(machine);
            await _context.SaveChangesAsync();

            return Ok(new { message = $"ТА-{id} успешно удалён" });
        }
    }
}