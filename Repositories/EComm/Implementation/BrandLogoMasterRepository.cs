using BusinessEntities.Common;
using BusinessEntities.EComm.RequestDTO;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Repositories.EComm.Common;
using Repositories.EComm.DBEntity;
using Repositories.EComm.Interface;


namespace Repositories.EComm.Implementation
{
    public class BrandLogoMasterRepository : IBrandLogoMasterRepository
    {
        private readonly ECommDBContext _context;
        public BrandLogoMasterRepository(ECommDBContext context)
        {
            _context = context;
        }

        DBResponseInt IBrandLogoMasterRepository.Add(BrandLogoRequest viewModel)
        {
            DBResponseInt response = _context.ResponseInts.FromSqlRaw("execute InsertBrandLogo @Name, @ImagePath, @CreatedBy",
                new SqlParameter("@Name", viewModel.Name),
                new SqlParameter(@"ImagePath", viewModel.ImagePath),
                new SqlParameter("@CreatedBy", viewModel.CreatedBy)
                ).AsEnumerable().FirstOrDefault() ?? new DBResponseInt();
            return response;
        }

        DBResponseInt IBrandLogoMasterRepository.Delete(long id)
        {
            DBResponseInt response = _context.ResponseInts.FromSqlRaw("execute DeleteBrandLogo @Id",
                new SqlParameter("@Id", id)
                ).AsEnumerable().FirstOrDefault() ?? new DBResponseInt();
            return response;
        }   

        IEnumerable<DBBrandLogoMaster> IBrandLogoMasterRepository.GetAll(GetAllByUserId model)
        {
            IEnumerable<DBBrandLogoMaster> response = _context.BrandLogoMaster.FromSqlRaw("execute Proc_GetAllBrandLogo @UserId",
                new SqlParameter("@UserId", model.UserId)
                ).AsEnumerable();
            return response;
        }

        DBBrandLogoMaster IBrandLogoMasterRepository.GetById(long id)
        {
            DBBrandLogoMaster response = _context.BrandLogoMaster.FromSqlRaw("execute GetBrandById @Id",
                new SqlParameter("@Id", id)
                ).AsEnumerable().FirstOrDefault() ?? new DBBrandLogoMaster();
            return response;
        }

        DBResponseInt IBrandLogoMasterRepository.Update(BrandLogoRequest viewModel)
        {
            DBResponseInt response = _context.ResponseInts.FromSqlRaw("execute UpdateBrandLogo @Id, @Name, @ImagePath, @ModifiedBy",
                new SqlParameter("@Id", viewModel.Id),
                new SqlParameter("@Name", viewModel.Name),
                new SqlParameter(@"ImagePath", viewModel.ImagePath),
                new SqlParameter("@ModifiedBy", viewModel.ModifiedBy),
                new SqlParameter("@ModifiedOn", viewModel.ModifiedOn)
                ).AsEnumerable().FirstOrDefault() ?? new DBResponseInt();
            return response;

        }
    }
}
