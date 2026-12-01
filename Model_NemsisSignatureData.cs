using DocumentFormat.OpenXml.Drawing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GetESOStatusBasedOnNEMSIS_Code
{
        public class Model_NemsisSignatureData
        {
            public int GroupNumber { get; set; }

            public string SignerCode { get; set; } = "";
            public string SignerDescription { get; set; } = "";

            // Keep these for existing Excel/report code.
            public string ReasonCode { get; set; } = "";
            public string ReasonDescription { get; set; } = "";

            // Add these to support multiple eOther.13 elements.
            public List<string> ReasonCodes { get; set; } = new();
            public List<string> ReasonDescriptions { get; set; } = new();

            public string RepresentativeCode { get; set; } = "";
            public string RepresentativeDescription { get; set; } = "";

            public string SignatureStatusCode { get; set; } = "";
            public string SignatureStatusDescription { get; set; } = "";

            public string SignatureFileName { get; set; } = "";
            public string SignatureFileType { get; set; } = "";
            public string SignatureGraphic { get; set; } = "";
            public string SignatureDateTime { get; set; } = "";
            public string SignatureLastName { get; set; } = "";
            public string SignatureFirstName { get; set; } = "";

            public bool IsSignedStatus => SignatureStatusCode is
                    
                    "4515001" or	//Not Signed -Crew Called out to another call
                    "4515003" or	//Not Signed -Deceased
                    "4515005" or	//Not Signed -Due to Distress Level
                    "4515007" or	//Not Signed -Equipment Failure
                    "4515009" or	//Not Signed -In Law Enforcement Custody
                    "4515011" or	//Not Signed -Language Barrier
                    "4515013" or	 //Not Signed -Mental Status/Impaired
                    "4515015" or	//Not Signed -Minor / Child
                    "4515017" or	//Not Signed -Physical Impairment of Extremities
                    "4515019" or	//Not Signed -Refused
                    "4515021" or	//Not Signed -Transferred Care/No Access to Obtain Signature
                    "4515023" or	//Not Signed -Unconscious
                    "4515025" or	//Not Signed -Visually Impaired
                    "4515027" or	//Physical Signature/Paper Copy Obtained
                    "4515031" or	//Signed
                    "4515033" or	//Signed-Not Patient
                    "4515035" or    //Not Signed-Illiterate(Unable to Read)
                    "4515037" or   //Not Signed-Restrained
                    "4515039";	   //Not Signed-Combative or Uncooperative

            public bool HasSignatureEvidence =>!string.IsNullOrWhiteSpace(SignatureFileName) || !string.IsNullOrWhiteSpace(SignatureGraphic);

            public bool HasReason(string reasonCode)
            {
                return ReasonCodes.Contains(reasonCode, StringComparer.OrdinalIgnoreCase);
            }
        }   
        
        public class Model_NemsisFileGroup
        {
            public int GroupNumber { get; set; }
            public bool FileGroup { get; set; }
            public string FileFormat { get; set; } ="";
    }
    
}
