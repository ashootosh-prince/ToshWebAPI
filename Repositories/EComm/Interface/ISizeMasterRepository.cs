using BusinessEntities.Common;
using BusinessEntities.EComm.RequestDTO;
using Repositories.EComm.Common;
using Repositories.EComm.DBEntity;


namespace Repositories.EComm.Interface
{
    
    public interface ISizeMasterRepository
    {
        DBResponseInt Add(SizeMasterRequest viewModel);
        DBResponseInt Update(SizeMasterRequest viewModel);
        DBResponseInt Delete(long id);
        IEnumerable<DBSizeMaster> GetAll(GetAllByUserId viewModle);
        DBSizeMaster GetById(long id);
    }

        
}

