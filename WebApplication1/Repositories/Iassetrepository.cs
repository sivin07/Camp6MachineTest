using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Repositories
{
    public interface Iassetrepository
    {



        #region Asset Type

      
        /// Retrieves all asset types from the database.
 
        Task<ActionResult<IEnumerable<AssetType>>> SelectAllAssetTypes();

    
 
        /// Inserts a new asset type and returns the generated ID.
     
        Task<int> InsertAssetTypeReturnId(AssetType assetType);

     
    

        #endregion

        #region Asset Definition

    
        /// Retrieves all asset definitions including their related asset type.
   
        Task<ActionResult<IEnumerable<AssetDefinition>>> SelectAllAssetDefinitions();

     
     
     
        /// Inserts a new asset definition and returns the generated ID.
 
        Task<int> InsertAssetDefinitionReturnId(AssetDefinition assetDefinition);



        #endregion

        #region Asset Master

       
        /// Retrieves all asset master records including related type, vendor, and definition.

        Task<ActionResult<IEnumerable<AssetMaster>>> SelectAllAssetMasters();

        /// Retrieves a single asset master record by its primary key.
 
        Task<ActionResult<AssetMaster>> SelectAssetMasterById(int id);


        /// Inserts a new asset master record and returns the generated ID.
   
        Task<int> InsertAssetMasterReturnId(AssetMaster assetMaster);


        

      
        #endregion
    }
}

