using Repositories.EComm.Common;
using System.ComponentModel.DataAnnotations.Schema;

namespace BusinessEntities.EComm.DBEntity
{
    public class DBSizeMaster : BaseEntity

    {
        public int Id { get; set; }
        public string? Name { get; set; }

        //[NotMapped]
        public string? CreatedByName { get; set; }
        public string? CreatedByUserType { get; set; }
    }
}
