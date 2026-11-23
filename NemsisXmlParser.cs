using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace GetESOStatusBasedOnNEMSIS_Code
{
    public class NemsisXmlParser
    {
        private readonly Dictionary<string, NemsisCodeInfo> _lookupCache;
        public NemsisXmlParser(Dictionary<string, NemsisCodeInfo> lookupCache)
        {
            _lookupCache = lookupCache;
        }       
    }
}
