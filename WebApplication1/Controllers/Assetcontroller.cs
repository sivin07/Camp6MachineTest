using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
using WebApplication1.Services;

namespace WebApplication1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AssetController : ControllerBase
    {
        // Field
        private readonly IAssetService _assetService;

        // Constructor - Dependency Injection
        public AssetController(IAssetService assetService)
        {
            _assetService = assetService;
        }

       
        #region Asset Type Endpoints

        /// GET: api/Asset/asset-types
        /// Returns all asset types.

        [HttpGet]
        [Route("asset-types")]
        public async Task<ActionResult<IEnumerable<AssetType>>> GetAllAssetTypes()
        {
            var assetTypes = await _assetService.GetAllAssetTypes();
            if (assetTypes == null)
                return NotFound("No asset types found.");

            return Ok(assetTypes);
        }

   

        /// POST: api/Asset/asset-types
        /// Inserts a new asset type and returns the generated ID.

        [HttpPost]
        [Route("asset-types")]
        public async Task<ActionResult<int>> PostAssetType(AssetType assetType)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var generatedId = await _assetService.AddAssetTypeReturnId(assetType);
            if (generatedId <= 0)
                return NotFound("Asset type could not be created.");

            return Ok(generatedId);
        }

    

        #endregion

        #region Asset Definition Endpoints

        
        /// GET: api/Asset/asset-definitions
        /// Returns all asset definitions with their related asset type.
        [HttpGet]
        [Route("asset-definitions")]
        public async Task<ActionResult<IEnumerable<AssetDefinition>>> GetAllAssetDefinitions()
        {
            var assetDefinitions = await _assetService.GetAllAssetDefinitions();
            if (assetDefinitions == null)
                return NotFound("No asset definitions found.");

            return Ok(assetDefinitions);
        }

    

     
        /// POST: api/Asset/asset-definitions
        /// Inserts a new asset definition and returns the ID.
    
        [HttpPost]
        [Route("asset-definitions")]
        public async Task<ActionResult<int>> PostAssetDefinition(AssetDefinition assetDefinition)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var generatedId = await _assetService.AddAssetDefinitionReturnId(assetDefinition);
            if (generatedId <= 0)
                return NotFound("Asset definition could not be created.");

            return Ok(generatedId);
        }

   
        /// PUT: api/Asset/asset-definitions/{id}
        /// Updates an existing asset definition by ID.
   
    

        #endregion

       
        #region Asset Master Endpoints


        /// GET: api/Asset/asset-masters
        /// Returns all asset master records with related type, vendor, and definition.
       
        [HttpGet]
        [Route("asset-masters")]
        public async Task<ActionResult<IEnumerable<AssetMaster>>> GetAllAssetMasters()
        {
            var assetMasters = await _assetService.GetAllAssetMasters();
            if (assetMasters == null)
                return NotFound("No asset master records found.");

            return Ok(assetMasters);
        }

 
        /// GET: api/Asset/asset-masters/{id}
        /// Returns a single asset master record by ID.
     
        [HttpGet]
        [Route("asset-masters/{id}")]
        public async Task<ActionResult<AssetMaster>> GetAssetMasterById(int id)
        {
            var assetMaster = await _assetService.GetAssetMasterById(id);
            if (assetMaster == null)
                return NotFound($"Asset master record with ID {id} was not found.");

            return Ok(assetMaster);
        }

     
        /// POST: api/Asset/asset-masters
        /// Inserts a new asset master record and returns the generated ID.
  
        [HttpPost]
        [Route("asset-masters")]
        public async Task<ActionResult<int>> PostAssetMaster(AssetMaster assetMaster)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var generatedId = await _assetService.AddAssetMasterReturnId(assetMaster);
            if (generatedId <= 0)
                return NotFound("Asset master record could not be created.");

            return Ok(generatedId);
        }

        

        #endregion
    }
}