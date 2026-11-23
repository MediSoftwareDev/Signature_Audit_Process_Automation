using System.Xml.Linq;

namespace GetESOStatusBasedOnNEMSIS_Code
{
    public static class EsoAobConditionEvaluator
    {
       
        public static Model_NemsisSignatureData ReadSignatureGroup(XElement group,Dictionary<string, NemsisCodeInfo> lookupCache,int groupNumber)
        {
            string signerCode = GetElementValue(group, "eOther.12");

            List<string> reasonCodes = GetElementValues(group, "eOther.13");

            string representativeCode = GetElementValue(group, "eOther.14");

            string signatureStatusCode = GetElementValue(group, "eOther.15");

            List<string> reasonDescriptions = reasonCodes.Select(code =>GetDescription(lookupCache,"eOther.13",code)).ToList();

            string base64String = GetElementValue(group, "eOther.18");
            // Convert Base64 string to byte[]
            byte[] imageBytes = Convert.FromBase64String(base64String);

            // Pass byte[] to method
            string savedPath = SignatureValidator.SaveImage(imageBytes);
            bool isValidSign = SignatureValidator.CheckSignature(savedPath) == "ISVALID_SIGNED";
            Console.WriteLine($"Image Validatiom is : " + isValidSign);
            //bool isValidSign = GetElementValue(group, "eOther.18");

            return new Model_NemsisSignatureData
            {
                GroupNumber = groupNumber,

                SignerCode = signerCode,
                SignerDescription = GetDescription(lookupCache, "eOther.12", signerCode),

                // Joined values are retained for Excel output.
                ReasonCode = string.Join(", ", reasonCodes),
                ReasonDescription = string.Join(" | ", reasonDescriptions),

                // Complete lists are used for condition checking.
                ReasonCodes = reasonCodes,
                ReasonDescriptions = reasonDescriptions,

                RepresentativeCode = representativeCode,
                RepresentativeDescription = GetDescription(lookupCache, "eOther.14", representativeCode),

                SignatureStatusCode = signatureStatusCode,
                SignatureStatusDescription = GetDescription(lookupCache, "eOther.15", signatureStatusCode),

                SignatureFileName = GetElementValue(group, "eOther.16"),

                SignatureFileType = GetElementValue(group, "eOther.17"),

                SignatureGraphic = isValidSign.ToString(),// GetElementValue(group, "eOther.18"),

                SignatureDateTime = GetElementValue(group, "eOther.19"),

                SignatureLastName = GetElementValue(group, "eOther.20"),

                SignatureFirstName = GetElementValue(group, "eOther.21")
            };
        }

        public static Model_EsoStatusResult EvaluateAllSignatureGroups(IReadOnlyCollection<Model_NemsisSignatureData> groups,
                string xmlFileName,int patientCareReportNumber,string eResponse03,string patientFirstName,string patientLastName, 
                string companyCode, string companyName, bool hasLifetimeLanguage = false, bool wasAudited = true, bool hasZipFile=false)
        {
            string[] signerCodes = new string[groups.Count()];
            string[] reasonCodes = new string[groups.Count()];
            string[] representativeCodes = new string[groups.Count()];
            Console.WriteLine("Total Sign:"+ groups.Count());
            var signatureData = groups.Select(g => new
            {
                SignerCode = g.SignerCode,
                ReasonCode = g.ReasonCode,
                RepresentativeCode = g.RepresentativeCode,
                SignatureGraphic= g.SignatureGraphic
            }).ToList();
            Console.WriteLine(signatureData);
            Console.WriteLine();
            bool isValidAOB;

            bool isWitnessGroup = groups.Any(g =>g.SignerCode == "4512019" && g.SignatureGraphic == "true");

            bool hasQualifyingAob = signatureData.Any(x => x.SignerCode is "4512001" or "4512003" or "4512005") && signatureData.Any(x => x.SignerCode == "4512015");

           
                (Model_NemsisSignatureData? Group, string? Code, string Title, bool IsValid, string Message)
                result = (hasQualifyingAob, isWitnessGroup) switch
                {
                    (false, true) => (
                        null,
                        "I",
                        "Invalid Section 1 - Witness Signature",
                        false,
                        "Witness signature found without a qualifying patient AOB signature."
                    ),

                    (true, _) => (
                        null,
                        "B",
                        "Valid AOB Obtained",
                        true,
                        "The required AOB signer codes were found."
                    ),

                    _ when groups.FirstOrDefault(g =>
                        g.HasReason("4513009") &&
                        g.IsSignedStatus &&
                        g.HasSignatureEvidence) is { } refusalGroup => (
                        refusalGroup,
                        "G",
                        "NA - No AOB Needed - Refusal",
                        true,
                        "A signed Refusal of Care signature was found."
                    ),

                    _ => (null, null, "", false, "")
                };

                if (result.Code is { } code)
                {
                    return CreateResult(
                        result.Group,
                        xmlFileName,
                        patientCareReportNumber,
                        groups.Count,
                        code,
                        result.Title,
                        result.IsValid,
                        result.Message,
                        eResponse03,
                        patientFirstName,
                        patientLastName,
                        companyCode,
                        companyName);
                }
            
            
            
            // Continue with your existing fallback when neither condition is met.
            // bool isWitnessGroup;
            //bool witnessGroup;
            //bool isWitnessGroup = groups.Any(g =>g.SignerCode == "4512019" && g.SignatureGraphic == "true");
            //bool hasQualifyingAob = signatureData.Any(x => x.SignerCode is "4512001" or "4512003" or "4512005") && signatureData.Any(x => x.SignerCode == "4512015");

            //for (int i = 0; i < signatureData.Count(); i++)
            //{
            //    //if ((signatureData.Any(x => x.SignatureGraphic == "true")) && (signatureData.Any(x => x.SignerCode == "4512019")))
            //    //{
            //    //    isWitnessGroup = true;
            //    //}
            //    if ((signatureData.Any(x => x.SignerCode == "4512001") || signatureData.Any(x => x.SignerCode == "4512003") ||
            //        signatureData.Any(x => x.SignerCode == "4512005")) && signatureData.Any(x => x.SignerCode == "4512015"))
            //    {
            //        Console.WriteLine("All three signer codes found");
            //        isValidAOB = true;
            //    }

            //}
            //Model_NemsisSignatureData? witnessGroup = groups.FirstOrDefault(g => g.SignerCode == "4512019" && g.SignatureGraphic == "true");// IsSignedStatus && g.HasSignatureEvidence);
            //if (!isWitnessGroup )
            //{
            //    return CreateResult(
            //        witnessGroup = null,
            //        xmlFileName,
            //        patientCareReportNumber,
            //        groups.Count,
            //        "I",
            //        "Invalid Section 1 - Witness Signature",
            //        false,
            //        "Witness signature found without a qualifying patient AOB signature.",
            //        eResponse03,
            //        patientFirstName,
            //        patientLastName,
            //        companyCode,
            //        companyName);
            //}
            //Model_NemsisSignatureData? patientGroup = null;// groups.FirstOrDefault(g => (g.SignerCode == "4512015" || g.IsSignedStatus) && g.HasSignatureEvidence && HasAobReason(g));

            //if (!hasQualifyingAob)
            //{
            //    return CreateResult(
            //        patientGroup = null,
            //        xmlFileName,
            //        patientCareReportNumber,
            //        groups.Count,
            //        "B",
            //        "Valid AOB Obtained",
            //        true,
            //        "A signed patient AOB signature with a qualifying signature reason was found.",
            //        eResponse03,
            //        patientFirstName,
            //        patientLastName,
            //        companyCode,
            //        companyName);
            //}
            //Run # 11-LOCF-1008260268
            if (!wasAudited || !hasZipFile)
            {
                return CreateResult(
                    matchedGroup: groups?.FirstOrDefault(),
                    xmlFileName: xmlFileName,
                    patientCareReportNumber: patientCareReportNumber,
                    totalGroups: groups?.Count ?? 0,
                    esoCode: "O",
                    esoDescription: "On File With Client - Not Audited",
                    isValid: true,
                    reason: "The record was not selected for AOB audit.",
                    eResponse03: eResponse03,
                    patientFirstName: patientFirstName,
                    patientLastName: patientLastName,
                    companyCode: companyCode,
                    companyName: companyName);
            }

            if (groups == null || groups.Count == 0)
            {
                return CreateResult(
                    matchedGroup: null,
                    xmlFileName: xmlFileName,
                    patientCareReportNumber: patientCareReportNumber,
                    totalGroups: 0,
                    esoCode: "C",
                    esoDescription: "Missing AOB",
                    isValid: false,
                    reason: "No eOther.SignatureGroup was found.",
                    eResponse03: eResponse03,
                    patientFirstName: patientFirstName,
                    patientLastName: patientLastName,
                    companyCode: companyCode,
                    companyName: companyName);
            }

            

            // =========================================================
            // A - Valid Lifetime Signature
            // Lifetime language must be established separately.
            // =========================================================
            Model_NemsisSignatureData? lifetimePatientGroup = groups.FirstOrDefault(g => (g.SignerCode == "4512015" || g.IsSignedStatus) || g.HasSignatureEvidence);

            if (hasLifetimeLanguage && lifetimePatientGroup != null)
            {
                return CreateResult(
                    lifetimePatientGroup,
                    xmlFileName,
                    patientCareReportNumber,
                    groups.Count,
                    "A",
                    "Valid Lifetime Signature",
                    true,
                    "Patient signature and confirmed lifetime authorization language were found.",
                    eResponse03,
                    patientFirstName,
                   patientLastName,
                    companyCode,
                    companyName);
            }

            // =========================================================
            // B - Valid Section I patient AOB
            // Billing/HIPAA/permission reasons can support AOB.
            // =========================================================
            //Model_NemsisSignatureData? patientGroup = groups.FirstOrDefault(g => (g.SignerCode == "4512015" || g.IsSignedStatus) && g.HasSignatureEvidence && HasAobReason(g));
            // Model_NemsisSignatureData? patientGroup = groups.FirstOrDefault(g => (g.SignerCode == "4512015" || g.IsSignedStatus) && g.HasSignatureEvidence && HasAobReason(g));


            //if (isValidAOB = true)
            //{
            //    return CreateResult(
            //         null,
            //        xmlFileName,
            //        patientCareReportNumber,
            //        groups.Count,
            //        "B",
            //        "Valid AOB Obtained",
            //        true,
            //        "A signed patient AOB signature with a qualifying signature reason was found.",
            //        eResponse03,
            //        patientFirstName,
            //        patientLastName,
            //        companyCode,
            //        companyName);
            //}

            // =========================================================
            // I - Witness signature without valid patient signature
            // =========================================================
            //Model_NemsisSignatureData? witnessGroup = groups.FirstOrDefault(g => g.SignerCode == "4512019" && g.SignatureGraphic == "true");// IsSignedStatus && g.HasSignatureEvidence);

            //if (witnessGroup != null)
            //{
            //    return CreateResult(
            //        witnessGroup = null,
            //        xmlFileName,
            //        patientCareReportNumber,
            //        groups.Count,
            //        "I",
            //        "Invalid Section 1 - Witness Signature",
            //        false,
            //        "Witness signature found without a qualifying patient AOB signature.",
            //        eResponse03,
            //        patientFirstName,
            //        patientLastName,
            //        companyCode,
            //        companyName);
            //}
            // =========================================================
            // B - Valid Section II representative AOB
            // Requires representative type/relationship.
            // =========================================================
            Model_NemsisSignatureData? representativeGroup =groups.FirstOrDefault(g =>g.SignerCode == "4512017" && g.IsSignedStatus && g.HasSignatureEvidence && !string.IsNullOrWhiteSpace(g.RepresentativeCode) && HasAobReason(g));

            if (representativeGroup != null)
            {
                return CreateResult(
                    representativeGroup,
                    xmlFileName,
                    patientCareReportNumber,
                    groups.Count,
                    "B",
                    "Valid AOB Obtained",
                    true,
                    "Signed patient representative AOB found with documented representative relationship.",
                    eResponse03,
                    patientFirstName,
                    patientLastName,
                    companyCode,
                    companyName);
            }

            // =========================================================
            // N - Representative signed but relationship missing
            // =========================================================
            Model_NemsisSignatureData? invalidRepresentativeGroup = groups.FirstOrDefault(g => g.SignerCode == "4512017" && g.IsSignedStatus && g.HasSignatureEvidence && string.IsNullOrWhiteSpace(g.RepresentativeCode));

            if (invalidRepresentativeGroup != null)
            {
                return CreateResult(
                    invalidRepresentativeGroup,
                    xmlFileName,
                    patientCareReportNumber,
                    groups.Count,
                    "N",
                    "Invalid Section 2 - Authorized Representative Signature",
                    false,
                    "Patient representative signature found, but the representative relationship is missing.",
                    eResponse03,
                    patientFirstName,
                    patientLastName,
                    companyCode,
                    companyName);
            }

            // =========================================================
            // N - Representative signed for a non-AOB reason
            // =========================================================
            Model_NemsisSignatureData? representativeWrongReason = groups.FirstOrDefault(g =>g.SignerCode == "4512017" && g.IsSignedStatus && g.HasSignatureEvidence && !string.IsNullOrWhiteSpace(g.RepresentativeCode) && !HasAobReason(g));

            if (representativeWrongReason != null)
            {
                return CreateResult(
                    representativeWrongReason,
                    xmlFileName,
                    patientCareReportNumber,
                    groups.Count,
                    "N",
                    "Invalid Section 2 - Authorized Representative Signature",
                    false,
                    "Representative signature exists, but no qualifying AOB signature reason was found.",
                    eResponse03,
                    patientFirstName,
                    patientLastName,
                    companyCode,
                    companyName);
            }

            

            // =========================================================
            // C - Crew signatures only
            // =========================================================
            //Model_NemsisSignatureData? crewGroup = groups.FirstOrDefault(g => IsCrewSigner(g.SignerCode) && g.IsSignedStatus && g.HasSignatureEvidence);

            //if (crewGroup != null)
            //{
            //    return CreateResult(
            //        crewGroup,
            //        xmlFileName,
            //        patientCareReportNumber,
            //        groups.Count,
            //        "C",
            //        "Missing AOB",
            //        false,
            //        "Crew signatures were found, but no qualifying patient or representative AOB signature was found.",
            //        eResponse03,
            //        patientFirstName,
            //        patientLastName,
            //        companyCode,
            //        companyName);
            //}

            // =========================================================
            // C - Relevant signer exists but signature not obtained
            // =========================================================
            //Model_NemsisSignatureData? notSignedGroup = groups.FirstOrDefault(g => !g.IsSignedStatus);

            //if (notSignedGroup != null)
            //{
            //    return CreateResult(
            //        notSignedGroup,
            //        xmlFileName,
            //        patientCareReportNumber,
            //        groups.Count,
            //        "C",
            //        "Missing AOB",
            //        false,
            //        $"Signature was not obtained. NEMSIS status: " +
            //        $"{notSignedGroup.SignatureStatusDescription}.",
            //        eResponse03,
            //        patientFirstName,
            //        patientLastName,
            //        companyCode,
            //        companyName);
            //}

            return CreateResult(groups.First(),xmlFileName,patientCareReportNumber,groups.Count,
                "O", "On File With Client- Not Audited ", false, "Not Audited.",
                eResponse03, patientFirstName, patientLastName, companyCode, companyName);
        }
        private static bool IsCrewSigner(string signerCode)
        {
            return signerCode is
                "4512001" or    // EMS Crew Member(Other)
                "4512003" or    //EMS Primary Care Provider(for this event)
                "4512005" or	//Healthcare Provider
                "4512007" or	//Medical Director
                "4512009" or	//Non-Healthcare Provider
                "4512011" or	//Online Medical Control Healthcare Practitioner
                "4512013" or	//Other
                "4512015" or	//Patient
                "4512017" or	//Patient Representative
                "4512019";	    //Witness
         
        }

        private static string GetElementValue(XElement group,string elementName)
        {
            return group.Elements()
                       .FirstOrDefault(x =>
                           x.Name.LocalName.Equals(
                               elementName,
                               StringComparison.OrdinalIgnoreCase))
                       ?.Value
                       ?.Trim() ?? "";
        }
        private static List<string> GetElementValues(XElement group,string elementName)
        {
            return group.Elements()
                .Where(x =>
                    x.Name.LocalName.Equals(
                        elementName,
                        StringComparison.OrdinalIgnoreCase))
                .Select(x => x.Value.Trim())
                .Where(value =>
                    !string.IsNullOrWhiteSpace(value))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();
        }
        private static string GetDescription(
            Dictionary<string, NemsisCodeInfo> lookupCache,
            string groupId,
            string code)
        {
            if (string.IsNullOrWhiteSpace(code))
                return "";

            /*
             * Preferred cache key: GroupId|Code.
             * Example: eOther.12|4512017
             */
            string compositeKey = $"{groupId}|{code}";

            if (lookupCache.TryGetValue(
                    compositeKey,
                    out NemsisCodeInfo? compositeLookup))
            {
                return compositeLookup.Description ?? "";
            }

            /*
             * Fallback if lookupCache is keyed only by NEMSIS Code.
             */
            if (lookupCache.TryGetValue(
                    code,
                    out NemsisCodeInfo? codeLookup) &&
                codeLookup.GroupId.Equals(
                    groupId,
                    StringComparison.OrdinalIgnoreCase))
            {
                return codeLookup.Description ?? "";
            }

            /*
             * Final fallback search.
             */
            NemsisCodeInfo? lookup =
                lookupCache.Values.FirstOrDefault(x =>
                    x.GroupId.Equals(
                        groupId,
                        StringComparison.OrdinalIgnoreCase) &&
                    x.Code.Equals(
                        code,
                        StringComparison.OrdinalIgnoreCase));

            return lookup?.Description ?? "Unknown NEMSIS Code";
        }

        private static Model_EsoStatusResult CreateResult(Model_NemsisSignatureData? matchedGroup,
            string xmlFileName,int patientCareReportNumber,int totalGroups,
            string esoCode,string esoDescription,bool isValid,string reason,
            string eResponse03,string patientFirstName,string patientLastName,
            string companyCode,string companyName)
        {
            return new Model_EsoStatusResult
            {
                XmlFileName = xmlFileName,
                PatientCareReportNumber = patientCareReportNumber,
                SignatureGroupNumber = matchedGroup?.GroupNumber ?? 0,
                TotalSignatureGroups = totalGroups,

                NemsisSignerCode = matchedGroup?.SignerCode ?? "",
                NemsisSignerDescription =
                    matchedGroup?.SignerDescription ?? "",

                NemsisReasonCode =matchedGroup == null  ? "": string.Join(", ", matchedGroup.ReasonCodes),

                NemsisReasonDescription = matchedGroup == null ? "" : string.Join(" | ", matchedGroup.ReasonDescriptions),

                NemsisRepresentativeCode = matchedGroup?.RepresentativeCode ?? "", NemsisRepresentativeDescription = matchedGroup?.RepresentativeDescription ?? "",

                NemsisSignatureStatusCode = matchedGroup?.SignatureStatusCode ?? "", NemsisSignatureStatusDescription = matchedGroup?.SignatureStatusDescription ?? "",

                EsoCode = esoCode,
                Description = esoDescription,
                IsValid = isValid,
                Reason = reason,

                EResponse03 = eResponse03,
                EPatient02 = patientFirstName,
                EPatient03 = patientLastName,
                CompanyCode = companyCode,
                CompanyName = companyName
            };
        }
        private static bool HasAobReason(Model_NemsisSignatureData group)
        {
            string[] validAobReasonCodes =
            {
                
                "4513001", //HIPAA acknowledgement/Release
                "4513003", //Permission to Treat
                "4513005", //Release for Billing
                "4513007", //Transfer of Patient Care
                "4513009", //Refusal of Care
                "4513011", //Controlled Substance, Administration
                "4513013", //Controlled Substance, Waste
                "4513015", //Airway Verification
                "4513017", //Patient Belongings(Receipt)
                "4513019", //Permission to Transport
                "4513021", //Refusal of Transport
                "4513023" //Other
            };

            return group.ReasonCodes.Any(code => validAobReasonCodes.Contains(code,StringComparer.OrdinalIgnoreCase));
        }
        
}
}
