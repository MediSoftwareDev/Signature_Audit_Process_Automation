using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GetESOStatusBasedOnNEMSIS_Code
{
    public class NemsisCodeInfo
    {
        public string GroupId { get; set; } = "";
        public string GroupName { get; set; } = "";
        public string Code { get; set; } = "";
        public string Description { get; set; } = "";
    }
    public class CompanyInfo
    {
        public string CompanyId { get; set; } = "";
        public string CompanyName { get; set; } = "";
        public string CompanyCode { get; set; } = "";
    }
}
