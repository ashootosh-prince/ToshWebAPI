using BusinessEntities.Common;
using BusinessEntities.EComm.RequestDTO;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Repositories.EComm.Common;
using Repositories.EComm.DBEntity;
using Repositories.EComm.Interface;

namespace Repositories.EComm.Implementation
{
    public class SizeMasterRepository : ISizeMasterRepository
    {
        private ECommDBContext _context;
        public SizeMasterRepository(ECommDBContext context)
        {
            _context = context;
        }

        public DBResponseInt Add(SizeMasterRequest viewModel)
        {
            DBResponseInt response = _context.ResponseInts.FromSqlRaw("execute InsertSizeMaster @Name, @CreateBy",
                    new SqlParameter("Name", viewModel.Name),
                    new SqlParameter("CreateBy", viewModel.CreatedBy)
                    ).AsEnumerable().FirstOrDefault() ?? new DBResponseInt(); 
                return response;
            }          
       
        public DBResponseInt Delete(long id)
        {
            DBResponseInt response = _context.ResponseInts.FromSqlRaw("execute DeleteSizeMaster @Id",
                    new SqlParameter("Id", id)
                    ).AsEnumerable().FirstOrDefault() ?? new DBResponseInt();
            return response;
        }

        public IEnumerable<DBSizeMaster> GetAll(GetAllByUserId model)
        {
            IEnumerable<DBSizeMaster> response = _context.SizeMasters.FromSqlRaw("execute Proc_GetAll_SizeMaster @UserId",
                new SqlParameter("UserId", model.UserId));
            return response;
        }

        public DBSizeMaster GetById(long id)
        {
            DBSizeMaster response = _context.SizeMasters.FromSqlRaw("execute GetSizeMasterbyId @Id",
                    new SqlParameter("Id", id)
                    ).AsEnumerable().FirstOrDefault() ?? new DBSizeMaster();
            return response;
        }

        public DBResponseInt Update(SizeMasterRequest viewModel)
        {
            
                DBResponseInt response = _context.ResponseInts.FromSqlRaw("execute UpdateSizeMaster @Id, @Name, @ModifiedBy",
                    new SqlParameter("Id", viewModel.Id),
                    new SqlParameter("Name", viewModel.Name),
                    new SqlParameter("ModifiedBy", viewModel.ModifiedBy)
                    ).AsEnumerable().FirstOrDefault() ?? new DBResponseInt();
            return response;
            }
           
        }
    }

