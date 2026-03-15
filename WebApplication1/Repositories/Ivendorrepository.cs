using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Repositories
{
    public interface IVendorRepository
    {
        #region Vendor

  
        /// Retrieves all vendors including their related asset type.

        Task<ActionResult<IEnumerable<Vendor>>> SelectAllVendors();

        /// Retrieves a single vendor by its primary key.

        Task<ActionResult<Vendor>> SelectVendorById(int id);

   
        /// Inserts a new vendor and returns the generated ID.

        Task<int> InsertVendorReturnId(Vendor vendor);

        #endregion
    }
}
