using BusinessEntities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessEntities.EComm.RequestDTO
{
    public class SizeMasterRequest :BaseRequest
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? UserId { get; set; }
    }
}
