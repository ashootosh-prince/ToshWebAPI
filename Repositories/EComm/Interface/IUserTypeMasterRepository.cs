using BusinessEntities.Common;
using BusinessEntities.EComm.RequestDTO;
using Repositories.EComm.Common;
using Repositories.EComm.DBEntity;

namespace Repositories.EComm.Interface
{
    public interface IUserTypeMasterRepository
    {
      
        DBResponseInt Add(UserTypeMasterRequest viewModel);
        DBResponseInt Update(UserTypeMasterRequest viewModel);
        DBResponseInt Delete(long id);        
        IEnumerable<DBUserTypeMaster> GetAll(GetAllByUserId viewModle);
        DBUserTypeMaster GetById(long Id);
        IEnumerable<DBUserTypeMaster> GetAllUserRights(GetAllByUserId viewModle);

    }
}
