using Cosmestic.Repo;
using Cosmestic.Repo.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace CosmeticService
{
    public class CosmeticInformationService
    {
        private readonly CosmeticInformationRepo _CosmeticInformationRepository;

        public CosmeticInformationService(CosmeticInformationRepo cosmeticInformationRepo) {
            _CosmeticInformationRepository = cosmeticInformationRepo;
        }


        public Task<int> CreateCosmeticInformation(CosmeticInformation CosmeticInformation)
        {
            return _CosmeticInformationRepository.CreateAsync(CosmeticInformation);
        }

        public Task<List<CosmeticInformation>> GetAllCosmeticInformation()
        {
            return _CosmeticInformationRepository.GetAllAsync();
        }

        public async Task<CosmeticInformation> GetCosmeticInformationById(string id)
        {
            return await _CosmeticInformationRepository.GetByIdAsync(id);
        }

        public async Task<bool> RemoveCosmeticInformation(string id)
        {
            var CosmeticInformation = await _CosmeticInformationRepository.GetByIdAsync(id);
            if (CosmeticInformation != null)
            {
                return await _CosmeticInformationRepository.RemoveAsync(CosmeticInformation);
            }
            return false;
        }

        public async Task<List<CosmeticInformation>> Search(string CosmeticName, string CosmeticSize, string Skintype)
        {
            return await _CosmeticInformationRepository.Search(CosmeticName, CosmeticSize, Skintype);
        }

        public async Task<int> UpdateCosmeticInformation(CosmeticInformation CosmeticInformation)
        {
            return await _CosmeticInformationRepository.UpdateAsync(CosmeticInformation);
        }
    }
}
