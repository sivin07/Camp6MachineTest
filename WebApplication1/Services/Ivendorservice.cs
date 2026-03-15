using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Services
{
    public interface IVendorService
    {
        #region Vendor

        //>Gets all vendors with related asset type
        Task<ActionResult<IEnumerable<Vendor>>> GetAllVendors();

        //Gets a single vendor by ID.
        Task<ActionResult<Vendor>> GetVendorById(int id);

        /// <summary>Adds a new vendor and returns its generated ID
        Task<int> AddVendorReturnId(Vendor vendor);

   
        #endregion
    }
}
