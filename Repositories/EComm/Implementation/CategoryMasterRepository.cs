using BusinessEntities.Common;
using BusinessEntities.EComm.RequestDTO;
using Repositories.EComm.Common;
using Repositories.EComm.DBEntity;
using Repositories.EComm.Interface;

namespace Repositories.EComm.Implementation
{
    public class CategoryMasterRepository : ICategoryMasterRepository
    {
        private readonly ECommDBContext _context;
        public CategoryMasterRepository(ECommDBContext context)
        {
            _context = context;
        }
        DBResponseInt ICategoryMasterRepository.Add(CategoryMasterRequest viewModel)
        {
            throw new NotImplementedException();
        }

        DBResponseInt ICategoryMasterRepository.Delete(long id)
        {
            throw new NotImplementedException();
        }

        IEnumerable<DBCategoryMaster> ICategoryMasterRepository.GetAll(GetAllByUserId viewModel)
        {
            throw new NotImplementedException();
        }

        DBCategoryMaster ICategoryMasterRepository.GetById(long id)
        {
            throw new NotImplementedException();
        }

        DBResponseInt ICategoryMasterRepository.Update(CategoryMasterRequest viewModel)
        {
            throw new NotImplementedException();
        }
    }
}
