using Repositories.EComm.Common;

namespace Repositories.EComm.DBEntity
{
    public class DBColorMaster: BaseEntity
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public string? CreatedByName { get; set; }
        public string? CreatedByUserType { get; set; }
    }
}
