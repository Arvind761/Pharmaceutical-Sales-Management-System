using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmaCSMSAPI.Data;
using PharmaCSMSAPI.DTOs;
using PharmaCSMSAPI.Models;
using System.Security.Claims;

namespace PharmaCSMSAPI.Controllers
{
    [ApiController]
    [Route("api/medicine")]
    public class MedicineController : Controller
    {
      
            private readonly ApplicationDbContext _context;

            public MedicineController(ApplicationDbContext context)
            {
                _context = context;
            }

            // ✅ CREATE
            [HttpPost]
            public async Task<IActionResult> Create(MedicineCreateRequest request)
            {
                var medicine = new Medicine
                {
                    MedicineName = request.MedicineName,
                    Quantity = request.Quantity,
                    MfgDate = request.MfgDate,
                    ExpiryDate = request.ExpiryDate
                };

                _context.Medicines.Add(medicine);
                await _context.SaveChangesAsync();

                return Ok(medicine);
            }

            // ✅ READ ALL
            [HttpGet]
            public async Task<IActionResult> GetAll()
            {
                var medicines = await _context.Medicines.ToListAsync();
                return Ok(medicines);
            }

            // ✅ READ BY ID
            [HttpGet("{id}")]
            public async Task<IActionResult> GetById(int id)
            {
                var medicine = await _context.Medicines.FindAsync(id);
                if (medicine == null)
                    return NotFound("Medicine not found");

                return Ok(medicine);
            }

            // ✅ UPDATE
            [HttpPut("{id}")]
            public async Task<IActionResult> Update(int id, MedicineUpdateRequest request)
            {
                var medicine = await _context.Medicines.FindAsync(id);
                if (medicine == null)
                    return NotFound("Medicine not found");

                medicine.MedicineName = request.MedicineName;
                medicine.Quantity = request.Quantity;
                medicine.MfgDate = request.MfgDate;
                medicine.ExpiryDate = request.ExpiryDate;

                await _context.SaveChangesAsync();
                return Ok("Medicine updated successfully");
            }

            // ✅ DELETE
            [HttpDelete("{id}")]
            public async Task<IActionResult> Delete(int id)
            {
                var medicine = await _context.Medicines.FindAsync(id);
                if (medicine == null)
                    return NotFound("Medicine not found");

                _context.Medicines.Remove(medicine);
                await _context.SaveChangesAsync();

                return Ok("Medicine deleted successfully");
            }
     }
    
}
