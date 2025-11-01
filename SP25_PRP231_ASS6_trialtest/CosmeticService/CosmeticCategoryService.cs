using Cosmestic.Repo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CosmeticService
{
    public class CosmeticCategoryService
    {
        private readonly CosmeticCategoryRepo _repository;
        public CosmeticCategoryService (CosmeticCategoryRepo repository) => _repository = repository;
    }
}
