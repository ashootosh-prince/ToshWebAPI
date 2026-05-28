using BusinessEntities.Common;
using BusinessEntities.EComm.RequestDTO;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Repositories.EComm.Common;
using Repositories.EComm.DBEntity;
using Repositories.EComm.Interface;

namespace Repositories.EComm.Implementation
{
    public class UserTypeMasterRepository : IUserTypeMasterRepository
    {
        private readonly ECommDBContext _context;

        public UserTypeMasterRepository(ECommDBContext context)
        {
            _context = context;
        }

        public DBResponseInt Add(UserTypeMasterRequest viewModel)
        {
            DBResponseInt response = _context.ResponseInts.FromSqlRaw("execute InsertUserType @Name,@CreatedBy",
                new SqlParameter("@Name", viewModel.Name),
                new SqlParameter("@CreatedBy", viewModel.CreatedBy)
            ).AsEnumerable().FirstOrDefault() ?? new DBResponseInt();
            return response;    

        }

        public DBResponseInt Delete(long id)
        {
            var response = _context.Database.ExecuteSqlRaw("execute DeleteUserTypeMaster @Id",
                    new SqlParameter("@Id", id)
                    );
            return new DBResponseInt { Value = response };
        }

        public IEnumerable<DBUserTypeMaster> GetAll(GetAllByUserId model)
        {
            IEnumerable<DBUserTypeMaster> response = _context.UserTypeMasters.FromSqlRaw("execute GetAllUserType @UserId",
                new SqlParameter("@UserId", model.UserId)
            );
            return response;
        }

        
        public IEnumerable<DBUserTypeMaster> GetAllUserRights(GetAllByUserId model)
        {
            IEnumerable<DBUserTypeMaster> response = _context.UserTypeMasters.FromSqlRaw("execute GetAllUserType_ForUserRights @UserId",
                new SqlParameter("@UserId", model.UserId)
            );
            return response;
        }

        public DBUserTypeMaster GetById(long id)
        {
            DBUserTypeMaster response = _context.UserTypeMasters.FromSqlRaw("execute GetUserTypeById @Id",
                    new SqlParameter("@Id", id)
                    ).AsEnumerable().FirstOrDefault() ?? new DBUserTypeMaster();
            return response;
        }

        public DBResponseInt Update(UserTypeMasterRequest viewModel)
        {
            DBResponseInt response = _context.ResponseInts.FromSqlRaw("execute UpdateUserType @Id, @Name, @ModifiedBy, @ModifiedOn",
                new SqlParameter("@Id", viewModel.Id),
                new SqlParameter("@Name", viewModel.Name),
                new SqlParameter("@ModifiedBy", viewModel.ModifiedBy),
                new SqlParameter("@ModifiedOn", viewModel.ModifiedOn)
            ).AsEnumerable().FirstOrDefault() ?? new DBResponseInt();
            return response;

        }

     
    }
}
