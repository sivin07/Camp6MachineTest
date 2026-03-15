using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
using WebApplication1.Services;
namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class VendorController : ControllerBase
    {
        // Field
        private readonly IVendorService _vendorService;

        // Constructor - Dependency Injection
        public VendorController(IVendorService vendorService)
        {
            _vendorService = vendorService;
        }

      
        #region Vendor Endpoints

      
        /// GET: api/Vendor
        /// Returns all vendors with their related asset type.
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Vendor>>> GetAllVendors()
        {
            var vendors = await _vendorService.GetAllVendors();
            if (vendors == null)
                return NotFound("No vendors found.");

            return Ok(vendors);
        }

        /// GET: api/Vendor/{id}
        /// Returns a single vendor by ID with related asset type.
      
        [HttpGet("{id}")]
        public async Task<ActionResult<Vendor>> GetVendorById(int id)
        {
            var vendor = await _vendorService.GetVendorById(id);
            if (vendor == null)
                return NotFound($"Vendor with ID {id} was not found.");

            return Ok(vendor);
        }

       
        /// POST: api/Vendor
        /// Inserts a new vendor and returns the generated ID.
    
        [HttpPost]
        public async Task<ActionResult<int>> PostVendor(Vendor vendor)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var generatedId = await _vendorService.AddVendorReturnId(vendor);
            if (generatedId <= 0)
                return NotFound("Vendor could not be created.");

            return Ok(generatedId);
        }

   

        #endregion
    }
}
