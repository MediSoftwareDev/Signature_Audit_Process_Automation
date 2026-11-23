using DocumentFormat.OpenXml.Spreadsheet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GetESOStatusBasedOnNEMSIS_Code
{
    
        public class Model_EsoStatusResult
        {
            public string XmlFileName { get; set; } = "";
            public int PatientCareReportNumber { get; set; }
            public int SignatureGroupNumber { get; set; }

            public string NemsisSignerCode { get; set; } = "";
            public string NemsisSignerDescription { get; set; } = "";

            public string NemsisReasonCode { get; set; } = "";
            public string NemsisReasonDescription { get; set; } = "";

            public string NemsisRepresentativeCode { get; set; } = "";
            public string NemsisRepresentativeDescription { get; set; } = "";

            public string NemsisSignatureStatusCode { get; set; } = "";
            public string NemsisSignatureStatusDescription { get; set; } = "";

            public string EsoCode { get; set; } = "";
            public string Description { get; set; } = "";

            public bool IsValid { get; set; }
            public string Reason { get; set; } = "";

            public string EResponse03 { get; set; } = "";
            public string EPatient02 { get; set; } = "";
            public string EPatient03 { get; set; } = "";
            public string DateOfService { get; set; } = "";

            public int TotalSignatureGroups { get; set; }
        
            public string Incident { get; set; } = "";
            public string FirstName { get; set; } = "";
            public string LastName { get; set; } = "";
            public string ESODescription { get; set; } = "";
            public string Result { get; set; } = "";
            public string MatchedGroup { get; set; } = "";
            public string TotalGroups { get; set; } = "";
            public string CompanyCode { get; set; } = "";
            public string CompanyName { get; set; } = "";

    }

   
}
