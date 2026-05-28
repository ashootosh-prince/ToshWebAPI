using BusinessEntities.Common;
using BusinessEntities.EComm.RequestDTO;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Repositories.EComm.Common;
using Repositories.EComm.DBEntity;
using Repositories.EComm.Interface;

namespace Repositories.EComm.Implementation
{
    public class ColorMasterRepository : IColorMasterRepository
    {
        private ECommDBContext _context;
        public ColorMasterRepository(ECommDBContext context)
        {
            _context = context;
        }
        public DBResponseInt Add(ColorMasterRequest viewModel)
        {
            DBResponseInt response = _context.ResponseInts.FromSqlRaw("execute InsertColorMaster @Name, @Code, @CreateBy",
                    new SqlParameter("Name", viewModel.Name),
                    new SqlParameter("Code", viewModel.Code),
                    new SqlParameter("CreateBy", viewModel.CreatedBy)
                    ).AsEnumerable().FirstOrDefault() ?? new DBResponseInt();
            return response;

        }

        public DBResponseInt Delete(long id)
        {
            DBResponseInt response = _context.ResponseInts.FromSqlRaw("execute DeleteColorMaster @Id",
                    new SqlParameter("Id", id)
                    ).AsEnumerable().FirstOrDefault() ?? new DBResponseInt();
            return response;
        }

        public IEnumerable<DBColorMaster> GetAll(GetAllByUserId viewModel)
        {
            IEnumerable<DBColorMaster> response = _context.ColorMaster.FromSqlRaw("execute Proc_GetAll_ColorMaster @UserId",
                    new SqlParameter("UserId", viewModel.UserId)
                    ).AsEnumerable();
            return response;
        }

        public DBColorMaster GetById(long id)
        {
            DBColorMaster response = _context.ColorMaster.FromSqlRaw("execute GetColorMasterbyId @Id",
                    new SqlParameter("Id", id)
                    ).AsEnumerable().FirstOrDefault()?? new DBColorMaster();
            return response;
        }

        public DBResponseInt Update(ColorMasterRequest viewModel)
        {
           DBResponseInt response = _context.ResponseInts.FromSqlRaw("execute UpdateColorMaster @Id, @Name, @Code, @ModifiedBy, @ModifiedOn",
                    new SqlParameter("Id", viewModel.Id),
                    new SqlParameter("Name", viewModel.Name),
                    new SqlParameter("Code", viewModel.Code),
                    new SqlParameter("ModifiedBy", viewModel.ModifiedBy),
                    new SqlParameter("ModifiedOn", DateTime.Now)
                    ).AsEnumerable().FirstOrDefault() ?? new DBResponseInt();
            return response;
        }
    }
}
