using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Repositories
{
    public class VendorRepositoryImpl : IVendorRepository
    {
        // Field
        private readonly AssestDbContext _context;

        // Constructor - Dependency Injection
        public VendorRepositoryImpl(AssestDbContext context)
        {
            _context = context;
        }

        #region Vendor


        /// Returns all vendor records with their related AssetType 
 
        public async Task<ActionResult<IEnumerable<Vendor>>> SelectAllVendors()
        {
            if (_context != null)
            {
                return await _context.Vendors
                    .Include(v => v.VdAtype)
                    .ToListAsync();
            }
            return null;
        }

    
        /// Returns a single vendor with its related AssetType.


        public async Task<ActionResult<Vendor>> SelectVendorById(int id)
        {
            if (_context != null)
            {
                return await _context.Vendors
                    .Include(v => v.VdAtype)
                    .FirstOrDefaultAsync(v => v.VdId == id);
            }
            return null;
        }

     
        /// Inserts a new vendor record.
      
     
        public async Task<int> InsertVendorReturnId(Vendor vendor)
        {
            try
            {
                if (_context != null)
                {
                    await _context.Vendors.AddAsync(vendor);
                    await _context.SaveChangesAsync();
                    return vendor.VdId;
                }
            }
            catch (Exception ex)
            {
                // Log exception here if logger is injected
                return 0;
            }
            return 0;
        }

        #endregion
    }
}
