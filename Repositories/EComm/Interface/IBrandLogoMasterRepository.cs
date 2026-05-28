
using BusinessEntities.Common;
using BusinessEntities.EComm.RequestDTO;
using Repositories.EComm.Common;
using Repositories.EComm.DBEntity;

namespace Repositories.EComm.Interface
{
    public interface IBrandLogoMasterRepository
    {
        DBResponseInt Add(BrandLogoRequest viewModel);
        DBResponseInt Update(BrandLogoRequest viewModel);
        DBResponseInt Delete(long id);
        IEnumerable<DBBrandLogoMaster> GetAll(GetAllByUserId viewModel);
        DBBrandLogoMaster GetById(long id);
    }
}
