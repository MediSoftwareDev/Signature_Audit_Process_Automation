using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GetESOStatusBasedOnNEMSIS_Code
{
    public class AobEvaluationContext
    {
        public bool WasAudited { get; set; }

        public bool IsRefusalCall { get; set; }

        public bool HasLifetimeLanguage { get; set; }

        public bool DocumentationSupportsSignature { get; set; }

        // Section 1
        public bool PatientSignatureFound { get; set; }

        public bool PatientSignatureIsMarkOrX { get; set; }

        public bool WitnessRequired { get; set; }

        public bool WitnessSignatureFound { get; set; }

        // Section 2
        public bool RepresentativeRequired { get; set; }

        public bool RepresentativeSignatureFound { get; set; }

        public bool RepresentativeSignatureValid { get; set; }

        // Section 3
        public bool CrewSignatureRequired { get; set; }

        public bool CrewSignatureFound { get; set; }

        public bool FacilitySignatureRequired { get; set; }

        public bool FacilitySignatureFound { get; set; }

        public bool FacilitySignatureValid { get; set; }

        // Section validation
        public bool ValidSection1 { get; set; }

        public bool ValidSection2 { get; set; }

        public bool ValidSection3 { get; set; }

        public bool IncorrectSectionUsed { get; set; }
    }
}
