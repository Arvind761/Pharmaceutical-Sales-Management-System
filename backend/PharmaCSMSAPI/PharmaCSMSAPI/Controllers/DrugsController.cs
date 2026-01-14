using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmaCSMSAPI.Data;
using PharmaCSMSAPI.Models;
using System.Security.Claims;

namespace PharmaCSMSAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DrugsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public DrugsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ================= HELPERS =================
        private int GetUserId()
        {
            return int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
        }

        private bool IsAdmin() => User.IsInRole("Admin");
        private bool IsDistributor() => User.IsInRole("Distributor");
        private bool IsSeller() => User.IsInRole("Seller");

        // ================= ADD DRUG =================
        // Distributor ONLY
        [Authorize(Roles = "Distributor")]
        [HttpPost]
        public async Task<IActionResult> AddDrug(Drug drug)
        {
            drug.DistributorId = GetUserId(); // from JWT only

            _context.Drugs.Add(drug);
            await _context.SaveChangesAsync();

            return Ok(drug);
        }

        // ================= GET DRUGS =================
        // Admin → all
        // Seller → all
        // Distributor → own only
        [Authorize(Roles = "Admin,Distributor,Seller")]
        [HttpGet]
        public async Task<IActionResult> GetDrugs()
        {
            if (IsAdmin() || IsSeller())
            {
                return Ok(await _context.Drugs.ToListAsync());
            }

            int distributorId = GetUserId();
            return Ok(await _context.Drugs
                .Where(d => d.DistributorId == distributorId)
                .ToListAsync());
        }

        // ================= GET DRUG BY ID =================
        // Admin/Seller → any
        // Distributor → own only
        [Authorize(Roles = "Admin,Distributor,Seller")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetDrugById(int id)
        {
            Drug drug;

            if (IsAdmin() || IsSeller())
            {
                drug = await _context.Drugs.FindAsync(id);
            }
            else
            {
                int distributorId = GetUserId();
                drug = await _context.Drugs
                    .FirstOrDefaultAsync(d => d.DrugId == id && d.DistributorId == distributorId);
            }

            if (drug == null)
                return NotFound("Drug not found or access denied");

            return Ok(drug);
        }

        // ================= UPDATE DRUG =================
        // Admin → any
        // Distributor → own only
        [Authorize(Roles = "Admin,Distributor")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDrug(int id, Drug updatedDrug)
        {
            Drug drug;

            if (IsAdmin())
            {
                drug = await _context.Drugs.FindAsync(id);
            }
            else
            {
                int distributorId = GetUserId();
                drug = await _context.Drugs
                    .FirstOrDefaultAsync(d => d.DrugId == id && d.DistributorId == distributorId);
            }

            if (drug == null)
                return Unauthorized("You cannot update this drug");

            drug.DrugName = updatedDrug.DrugName;
            drug.Quantity = updatedDrug.Quantity;
            drug.QuantityType = updatedDrug.QuantityType;
            drug.MfgDate = updatedDrug.MfgDate;
            drug.ExpiryDate = updatedDrug.ExpiryDate;

            await _context.SaveChangesAsync();
            return Ok(drug);
        }

        // ================= DELETE DRUG =================
        // Admin → any
        // Distributor → own only
        [Authorize(Roles = "Admin,Distributor")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDrug(int id)
        {
            Drug drug;

            if (IsAdmin())
            {
                drug = await _context.Drugs.FindAsync(id);
            }
            else
            {
                int distributorId = GetUserId();
                drug = await _context.Drugs
                    .FirstOrDefaultAsync(d => d.DrugId == id && d.DistributorId == distributorId);
            }

            if (drug == null)
                return Unauthorized("You cannot delete this drug");

            _context.Drugs.Remove(drug);
            await _context.SaveChangesAsync();

            return Ok("Drug deleted successfully");
        }
    }
}
