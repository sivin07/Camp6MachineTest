using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
using WebApplication1.Repositories;

namespace WebApplication1.Services
{
    public class AssetServiceImpl : IAssetService
    {
        // Field
        private readonly Iassetrepository _assetRepository;

        // Constructor - Dependency Injection
        public AssetServiceImpl(Iassetrepository assetRepository)
        {
            _assetRepository = assetRepository;
        }

      
        #region Asset Type

        public async Task<ActionResult<IEnumerable<AssetType>>> GetAllAssetTypes()
        {
            return await _assetRepository.SelectAllAssetTypes();
        }



        public async Task<int> AddAssetTypeReturnId(AssetType assetType)
        {
            return await _assetRepository.InsertAssetTypeReturnId(assetType);
        }

        #endregion

        
        #region Asset Definition

        public async Task<ActionResult<IEnumerable<AssetDefinition>>> GetAllAssetDefinitions()
        {
            return await _assetRepository.SelectAllAssetDefinitions();
        }

      

        public async Task<int> AddAssetDefinitionReturnId(AssetDefinition assetDefinition)
        {
            return await _assetRepository.InsertAssetDefinitionReturnId(assetDefinition);
        }

  

        #endregion

        
        #region Asset Master

        public async Task<ActionResult<IEnumerable<AssetMaster>>> GetAllAssetMasters()
        {
            return await _assetRepository.SelectAllAssetMasters();
        }

        public async Task<ActionResult<AssetMaster>> GetAssetMasterById(int id)
        {
            return await _assetRepository.SelectAssetMasterById(id);
        }

        public async Task<int> AddAssetMasterReturnId(AssetMaster assetMaster)
        {
            return await _assetRepository.InsertAssetMasterReturnId(assetMaster);
        }

       
        #endregion
    }
}
