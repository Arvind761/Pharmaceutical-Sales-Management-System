using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PharmaCSMSAPI.Data;
using PharmaCSMSAPI.DTOs;
using PharmaCSMSAPI.Models;
using System.Security.Claims;

namespace PharmaCSMSAPI.Controllers
{
    [ApiController]
    [Route("api/products")]
    public class ProductsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ProductsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ================= DISTRIBUTOR =================

        // ➕ CREATE PRODUCT
        [HttpPost]
        [Authorize(Roles = "Distributor")]
        public IActionResult CreateProduct(CreateProductDto dto)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return Unauthorized("Invalid token");

            int distributorId = int.Parse(userIdClaim.Value);

            var product = new Product
            {
                DistributorId = distributorId,
                ProductCode = dto.ProductCode,
                ProductName = dto.ProductName,
                BrandName = dto.BrandName,
                Category = dto.Category,
                DosageForm = dto.DosageForm,
                Strength = dto.Strength,
                BatchNumber = dto.BatchNumber,
                ManufactureDate = dto.ManufactureDate,
                ExpiryDate = dto.ExpiryDate,
                MRP = dto.MRP,
                SellingPrice = dto.SellingPrice,
                Quantity = dto.Quantity,
                ProductImageUrl = dto.ProductImageUrl,
                Description = dto.Description,
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            _context.Products.Add(product);
            _context.SaveChanges();

            return Ok(product);
        }

        // 👁 GET OWN PRODUCTS
        [HttpGet("my-products")]
        [Authorize(Roles = "Distributor")]
        public IActionResult GetMyProducts()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (userIdClaim == null)
                return Unauthorized("Invalid token");

            int distributorId = int.Parse(userIdClaim.Value);

            var products = _context.Products
                .Where(p => p.DistributorId == distributorId)
                .ToList();

            return Ok(products);
        }

        // ✏ UPDATE PRODUCT
        [HttpPut("{id}")]
        [Authorize(Roles = "Distributor,Admin")]
        public IActionResult UpdateProduct(int id, UpdateProductDto dto)
        {
            var product = _context.Products.FirstOrDefault(p => p.ProductId == id);
            if (product == null) return NotFound();

            if (User.IsInRole("Distributor"))
            {
                int distributorId = int.Parse(
                    User.FindFirst(ClaimTypes.NameIdentifier)!.Value
                );

                if (product.DistributorId != distributorId)
                    return Forbid();
            }

            product.ProductName = dto.ProductName;
            product.BrandName = dto.BrandName;
            product.Category = dto.Category;
            product.DosageForm = dto.DosageForm;
            product.Strength = dto.Strength;
            product.BatchNumber = dto.BatchNumber;
            product.MRP = dto.MRP;
            product.SellingPrice = dto.SellingPrice;
            product.Quantity = dto.Quantity;
            product.ProductImageUrl = dto.ProductImageUrl;
            product.Description = dto.Description;
            product.IsActive = dto.IsActive;
            product.UpdatedAt = DateTime.Now;

            _context.SaveChanges();
            return Ok(product);
        }

        // ❌ DELETE PRODUCT
        [HttpDelete("{id}")]
        [Authorize(Roles = "Distributor,Admin")]
        public IActionResult DeleteProduct(int id)
        {
            var product = _context.Products.FirstOrDefault(p => p.ProductId == id);
            if (product == null) return NotFound();

            if (User.IsInRole("Distributor"))
            {
                int distributorId = int.Parse(
                    User.FindFirst(ClaimTypes.NameIdentifier)!.Value
                );

                if (product.DistributorId != distributorId)
                    return Forbid();
            }

            _context.Products.Remove(product);
            _context.SaveChanges();

            return Ok("Product deleted successfully");
        }

        // ================= ADMIN & SELLER =================

        // 👁 GET ALL PRODUCTS
        [HttpGet]
        [Authorize(Roles = "Admin,Seller")]
        public IActionResult GetAllProducts()
        {
            return Ok(_context.Products.Where(p => p.IsActive).ToList());
        }

        // 👁 PRODUCT DETAILS (ADMIN)
        [HttpGet("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult GetProductDetails(int id)
        {
            var product = _context.Products.FirstOrDefault(p => p.ProductId == id);
            if (product == null) return NotFound();

            return Ok(product);
        }
    }
}
