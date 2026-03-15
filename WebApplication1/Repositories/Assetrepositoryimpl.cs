using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;

namespace WebApplication1.Repositories
{
    public class AssetRepositoryImpl : Iassetrepository
    {
        // Field
        private readonly AssestDbContext _context;

        // Constructor - Dependency Injection
        public AssetRepositoryImpl(AssestDbContext context)
        {
            _context = context;
        }

        
        #region Asset Type


        /// Returns all asset types from the AssetType table.

        public async Task<ActionResult<IEnumerable<AssetType>>> SelectAllAssetTypes()
        {
            if (_context != null)
            {
                return await _context.AssetTypes.ToListAsync();
            }
            return null;
        }



      
        /// Inserts a new asset type record.
        /// Returns the auto-generated primary key on success, 0 on failure.

        public async Task<int> InsertAssetTypeReturnId(AssetType assetType)
        {
            try
            {
                if (_context != null)
                {
                    await _context.AssetTypes.AddAsync(assetType);
                    await _context.SaveChangesAsync();
                    return assetType.AtId;
                }
            }
            catch (Exception ex)
            {
               
                return 0;
            }
            return 0;
        }


     

        #endregion

       
        #region Asset Definition

        /// Returns all asset definitions with their related AssetType 
     
   
        public async Task<ActionResult<IEnumerable<AssetDefinition>>> SelectAllAssetDefinitions()
        {
            if (_context != null)
            {
                return await _context.AssetDefinitions
                    .Include(ad => ad.AdType)
                    .ToListAsync();
            }
            return null;
        }

        /// Returns a single asset definition with its related AssetType.


    
        /// Inserts a new asset definition record.
  
        public async Task<int> InsertAssetDefinitionReturnId(AssetDefinition assetDefinition)
        {
            try
            {
                if (_context != null)
                {
                    await _context.AssetDefinitions.AddAsync(assetDefinition);
                    await _context.SaveChangesAsync();
                    return assetDefinition.AdId;
                }
            }
            catch (Exception ex)
            {
                
                return 0;
            }
            return 0;
        }


        /// Updates all fields of an existing asset definition matched by ID.


        #endregion
        #region




        /// Returns all asset master records with related entities (eager loaded).

        public async Task<ActionResult<IEnumerable<AssetMaster>>> SelectAllAssetMasters()
        {
            if (_context != null)
            {
                return await _context.AssetMasters
                    .Include(am => am.AmAtype)
                    .Include(am => am.AmMake)
                    .Include(am => am.AmAd)
                    .ToListAsync();
            }
            return null;
        }

     
        /// Returns a single asset master record with all related entities.

   
        public async Task<ActionResult<AssetMaster>> SelectAssetMasterById(int id)
        {
            if (_context != null)
            {
                return await _context.AssetMasters
                    .Include(am => am.AmAtype)
                    .Include(am => am.AmMake)
                    .Include(am => am.AmAd)
                    .FirstOrDefaultAsync(am => am.AmId == id);
            }
            return null;
        }

 
        /// Inserts a new asset master record.
       
        public async Task<int> InsertAssetMasterReturnId(AssetMaster assetMaster)
        {
            try
            {
                if (_context != null)
                {
                    await _context.AssetMasters.AddAsync(assetMaster);
                    await _context.SaveChangesAsync();
                    return assetMaster.AmId;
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
