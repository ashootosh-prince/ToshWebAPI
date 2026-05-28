using AutoMapper;
using BusinessEntities.EComm.ResponseDTO;
using Repositories.EComm.DBEntity;



namespace BusinessService.EComm.MapperRules
{
    public class MapperProfile : Profile
    {
        public MapperProfile()
        {
            CreateMap<DBSizeMaster, SizeMasterResponse>();
            CreateMap<DBColorMaster, ColorMasterResponse>();
            CreateMap<DBUserTypeMaster, UserTypeMasterResponse>();
            CreateMap<DBCategoryMaster, CategoryMasterResponse>();
            CreateMap<DBBrandLogoMaster, BrandLogoResponse>();
        }

    }
}
