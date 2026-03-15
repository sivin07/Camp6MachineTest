using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
using WebApplication1.Repositories;

namespace WebApplication1.Services
{
    public class VendorServiceImpl : IVendorService
    {
        // Field
        private readonly IVendorRepository _vendorRepository;

        // Constructor - Dependency Injection
        public VendorServiceImpl(IVendorRepository vendorRepository)
        {
            _vendorRepository = vendorRepository;
        }

       
        #region Vendor

        public async Task<ActionResult<IEnumerable<Vendor>>> GetAllVendors()
        {
            return await _vendorRepository.SelectAllVendors();
        }

        public async Task<ActionResult<Vendor>> GetVendorById(int id)
        {
            return await _vendorRepository.SelectVendorById(id);
        }

        public async Task<int> AddVendorReturnId(Vendor vendor)
        {
            return await _vendorRepository.InsertVendorReturnId(vendor);
        }


        #endregion
    }
}
