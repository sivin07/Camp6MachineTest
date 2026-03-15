using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Services
{
    public interface IAssetService
    {
        #region Asset Type

        ///>Gets all asset types
        Task<ActionResult<IEnumerable<AssetType>>> GetAllAssetTypes();

     

        /// Adds a new asset type and returns its generated ID.
        Task<int> AddAssetTypeReturnId(AssetType assetType);

        #endregion

        #region Asset Definition

        //Gets all asset definitions with related asset type
        Task<ActionResult<IEnumerable<AssetDefinition>>> GetAllAssetDefinitions();

        //Gets a single asset definition by ID


        ///Adds a new asset definition and returns its generated ID.
        Task<int> AddAssetDefinitionReturnId(AssetDefinition assetDefinition);

        //Updates an existing asset definition by ID.
       

        #endregion

        #region Asset Master

        //Gets all asset master records with related entities
        Task<ActionResult<IEnumerable<AssetMaster>>> GetAllAssetMasters();

        //Gets a single asset master record by ID
        Task<ActionResult<AssetMaster>> GetAssetMasterById(int id);

        //Adds a new asset master record and returns its generated ID
        Task<int> AddAssetMasterReturnId(AssetMaster assetMaster);

        //Updates an existing asset master record by ID.</summary
       

        #endregion
    }
}
