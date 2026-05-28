using BusinessEntities.Common;

namespace BusinessEntities.EComm.ResponseDTO
{
    public class BrandLogoMasterResponse : BaseResponse
    {
        public int id { get; set; }
        public string Name { get; set; }
        public string ImagePath { get; set; }
        public string CreatedByName { get; set; }
        public string CreatedByUserType { get; set; }
    }
}
