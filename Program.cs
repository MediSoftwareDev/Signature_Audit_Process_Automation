using ClosedXML.Excel;
using DocumentFormat.OpenXml.InkML;
using DocumentFormat.OpenXml.Spreadsheet;
using GetESOStatusBasedOnNEMSIS_Code;
using System.Drawing;
using System.Drawing.Imaging;
using System.Xml.Linq;

class Program
{
    static async Task<int> Main(string[] args)
    {
        
        string connectionString = "Server=10.39.0.12;Database=CustomerPortal;User ID=WebUser;Password=$t3v3$uck$@$$;TrustServerCertificate=True;";
        var lookupRepository = new NemsisLookupRepository(connectionString);

        var lookupCache = await lookupRepository.LoadLookupCacheAsync();

        Console.WriteLine($"Lookup records loaded: {lookupCache.Count}");


        var excelResults = new List<Model_EsoStatusResult>();

        var allGroups = lookupCache.Values.GroupBy(x => x.GroupId).OrderBy(x => x.Key).ToList();

        //foreach (var l_group in allGroups)
        //{
        //    Console.WriteLine();
        //    Console.WriteLine($"GroupId : {l_group.Key}");

        //    foreach (var item in l_group)
        //    {
        //        Console.WriteLine($"{item.Code} - {item.Description}");
        //    }
        //}

        string inputPath = args.Length > 0
           ? args[0]
           : @"D:\ESO_XML_File";

     

        //string rootFolder = @"D:\ESO_XML_File\XML_File_Result";
        string rootFolder = @"D:\ESO_XML_File";

        if (!Directory.Exists(rootFolder))
        {
            Console.WriteLine($"Folder does not exist: {rootFolder}");
        }

        //11 - LOCF - 1008260268
        //string[] archiveFolders = Directory.GetDirectories(rootFolder, "10_06_2026", SearchOption.AllDirectories);
        string[] archiveFolders = Directory.GetDirectories(rootFolder, "xml", SearchOption.AllDirectories);

        Console.WriteLine($"Archive folders found: {archiveFolders.Length}");
        Console.WriteLine();

        bool hasZipFile = false;
        string ZipFileFormat = "";

        string[] files;
        foreach (string archiveFolder in archiveFolders)
        {
            
            if (File.Exists(archiveFolder))
            {
                files = new[] { archiveFolder };
            }
            else if (Directory.Exists(archiveFolder))
            {
                files = Directory.GetFiles(archiveFolder, "*.xml", SearchOption.TopDirectoryOnly);
                //hasZipFile = Directory.EnumerateFiles(archiveFolder, "*.zip", SearchOption.TopDirectoryOnly).Any();
                //files = Directory.GetFiles(inputPath, "*.xml", SearchOption.TopDirectoryOnly);
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;

                Console.WriteLine($"Input file or folder not found: {archiveFolder}");

                Console.ResetColor();

                return 2;
            }
            if (files.Length == 0)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;

                Console.WriteLine($"No XML files found: {inputPath}");

                Console.ResetColor();

                return 3;
            }
            foreach (string file in files.OrderBy(x => x))
            {
            Console.WriteLine();
            Console.WriteLine($"Processing XML: {file}");

            Console.WriteLine(new string('-', 72));
            try
            {
                XDocument doc = XDocument.Load(file);

                    // Get CompanyCode and CompanyName from the XML file
                    string getResponse01 =
                    doc.Descendants()
                        .Where(x =>
                            x.Name.LocalName.EndsWith("eResponse.01",
                                StringComparison.OrdinalIgnoreCase))
                        .Select(x => x.Value.Trim())
                        .FirstOrDefault();
                    Console.WriteLine($"Company Response value: {getResponse01}");
                   // var lookupRepository = new NemsisLookupRepository(connectionString);

                    var getCompanyInfo = await lookupRepository.GetCompanyInfoAsync(getResponse01);
                    Console.WriteLine($"Company Code: { getCompanyInfo.CompanyCode}");
                    Console.WriteLine($"Company Name: { getCompanyInfo.CompanyName}");
                    Console.WriteLine($"Company Id: { getCompanyInfo.CompanyId}");
                  
                  
                    List<XElement> patientCareReports =
                 doc.Descendants()
                    .Where(x =>
                        x.Name.LocalName.Equals(
                            "PatientCareReport",
                            StringComparison.OrdinalIgnoreCase))
                    .ToList();

                Console.WriteLine($"PatientCareReport Count: {patientCareReports.Count}");
                string elementName = "";
                string elementValue = "";
                string firstName = "";
                string lastName = "";
                for (int i=0;i< patientCareReports.Count; i++)
                {
                    XElement patientCareReport = patientCareReports[i];

                    Console.WriteLine();
                    Console.WriteLine("======================================");
                    Console.WriteLine($"PatientCareReport #{i + 1}");
                    Console.WriteLine("======================================");
                    //-----------------------------------------------------------//
                    // Find eTimes.01 and eTimes.02 inside this PatientCareReport
                    //-----------------------------------------------------------//
                    string incidentDateTime =
                    patientCareReport.Descendants()
                        .Where(x =>
                            x.Name.LocalName.EndsWith("eTimes.03",
                                StringComparison.OrdinalIgnoreCase))
                        .Select(x => x.Value.Trim())
                        .FirstOrDefault();

                    if (string.IsNullOrWhiteSpace(incidentDateTime))
                    {
                        incidentDateTime =
                            patientCareReport.Descendants()
                                .Where(x =>
                                    x.Name.LocalName.EndsWith("eTimes.05",
                                        StringComparison.OrdinalIgnoreCase))
                                .Select(x => x.Value.Trim())
                                .FirstOrDefault();
                    }

                    if (DateTime.TryParse(incidentDateTime, out DateTime dt))
                    {
                        incidentDateTime = dt.ToString("MM/dd/yyyy hh:mm:ss tt");
                    }

                    Console.WriteLine($"eTimes Value = {incidentDateTime}");
                   
                    List<XElement> eResponseElements =
                    patientCareReport.Descendants()
                       .Where(x =>
                           x.Name.LocalName.StartsWith(
                               "eResponse.03",
                               StringComparison.OrdinalIgnoreCase))
                       .ToList();
                    Console.WriteLine($"Total eResponse.03 =  {eResponseElements.Count}");
                    
                    for (int j = 0; j < eResponseElements.Count; j++)
                    {
                        elementName = eResponseElements[j].Name.LocalName;
                        elementValue = eResponseElements[j].Value;
                        Console.WriteLine();
                        Console.WriteLine($"========== Processing eResponse {j + 1} ==========");
                        Console.WriteLine($"eResponse.03 = {elementValue}");
                    }


                    List<string> patient02List = patientCareReport.Descendants()
                    .Where(x =>
                        x.Name.LocalName.Equals(
                            "ePatient.02",
                            StringComparison.OrdinalIgnoreCase))
                    .Select(x => x.Value.Trim())
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .ToList();

                    List<string> patient03List = patientCareReport.Descendants()
                        .Where(x =>
                            x.Name.LocalName.Equals(
                                "ePatient.03",
                                StringComparison.OrdinalIgnoreCase))
                        .Select(x => x.Value.Trim())
                        .Where(x => !string.IsNullOrWhiteSpace(x))
                        .ToList();

                    List<string> patientNames = new List<string>();

                    int count = Math.Max(patient02List.Count, patient03List.Count);

                    for (int m = 0; m < count; m++)
                    {
                          firstName =
                            m < patient02List.Count
                                ? patient02List[m]
                                : "";

                        lastName =
                            m < patient03List.Count
                                ? patient03List[m]
                                : "";

                        string fullName = $"{firstName} {lastName}".Trim();

                        if (!string.IsNullOrWhiteSpace(fullName))
                        {
                            patientNames.Add(fullName);
                        }
                        Console.WriteLine();
                        Console.WriteLine($"========== Processing Patient {m + 1} ==========");
                        Console.WriteLine($"ePatient.02: {firstName}");
                        Console.WriteLine($"ePatient.03: {lastName}");
                    }

                        Console.WriteLine($"FileName          : " + Path.GetFileName(file));
                        List<XElement> filegroup = patientCareReports[i].Descendants()
                           .Where(x => x.Name.LocalName.Equals("eOther.FileGroup", StringComparison.OrdinalIgnoreCase)).ToList();

                        Console.WriteLine($"eOther.FileGroup Count: {filegroup.Count}");
                        //Model_NemsisFileGroup
                        var nemsisFileGroups = new List<Model_NemsisFileGroup>();
                        
                            if(filegroup.Count>0)
                            {
                            //for (int fileGroupIndex = 0; fileGroupIndex < filegroup.Count; fileGroupIndex++)
                            //{
                            //    XElement xmlFileGroup = filegroup[fileGroupIndex];
                            //    int fileNumber = fileGroupIndex + 1;
                            //    Console.WriteLine();
                            //    Console.WriteLine($"========== Processing FileGroup {fileNumber} ==========");
                            //    Model_NemsisFileGroup nemsisFileGroup = EsoAobConditionEvaluator.ReadFileGroup(xmlFileGroup, fileNumber);
                            //    //hasZipFile = true;// nemsisFileGroup.FileGroup;
                            //    ZipFileFormat = nemsisFileGroup.FileFormat;
                            //    if(ZipFileFormat == "pdf")
                            //    {
                            //        hasZipFile = true;
                            //    }
                            //    else
                            //    {
                            //        hasZipFile = false;
                            //    }
                            XElement? xmlFileGroup = filegroup.FirstOrDefault();

                                if (xmlFileGroup != null)
                                {
                                    Model_NemsisFileGroup nemsisFileGroup =
                                        EsoAobConditionEvaluator.ReadFileGroup(xmlFileGroup, 1);

                                    ZipFileFormat = nemsisFileGroup.FileFormat;

                                    hasZipFile = string.Equals(ZipFileFormat, "pdf", StringComparison.OrdinalIgnoreCase);
                                }
                                else
                                {
                                    hasZipFile = false;
                                }    
                            }
                            else
                            {
                                hasZipFile = false;
                            }
                         
                        var nemsisSignatureGroups = new List<Model_NemsisSignatureData>();
                        if (hasZipFile)
                        {
                            List<XElement> signatureGroups =
                                   patientCareReports[i].Descendants()
                                                .Where(x =>
                                                    x.Name.LocalName.Equals(
                                                        "eOther.SignatureGroup",
                                                        StringComparison.OrdinalIgnoreCase))
                                                .ToList();

                            Console.WriteLine($"eOther.SignatureGroup Count: {signatureGroups.Count}");

                            for (int j = 0; j < signatureGroups.Count; j++)
                            {
                                XElement signature = signatureGroups[j];

                                Console.WriteLine();
                                Console.WriteLine($"eOther.SignatureGroup #{j + 1}");
                                Console.WriteLine("--------------------------------------");

                                foreach (XElement element in signature.Elements())
                                {
                                    elementName = element.Name.LocalName;

                                    if (elementName.Equals("eOther.18", StringComparison.OrdinalIgnoreCase))
                                    {
                                        //Console.WriteLine($"{elementName} = [IMAGE DATA IGNORED]");
                                        // Console.WriteLine($"{elementName} = {element.Value.Trim()}");
                                        try
                                        {
                                            string base64String = element.Value.Trim();

                                            // Remove Base64 data URI prefix if present
                                            if (base64String.Contains(",") &&
                                                base64String.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
                                            {
                                                base64String = base64String.Split(',')[1];
                                            }

                                            // Convert Base64 to byte array
                                            byte[] imageBytes = Convert.FromBase64String(base64String);

                                            // Create output folder
                                            string outputFolder = @"C:\Temp\NEMSIS_Images";
                                            Directory.CreateDirectory(outputFolder);

                                            // Generate unique image filename
                                            string fileName = $"eOther18_{Guid.NewGuid():N}.png";
                                            string filePath = Path.Combine(outputFolder, fileName);

                                            // Convert bytes to Image and save as PNG
                                            using (var ms = new MemoryStream(imageBytes))
                                            using (var image = System.Drawing.Image.FromStream(ms))
                                            {
                                                image.Save(filePath, System.Drawing.Imaging.ImageFormat.Png);
                                            }
                                            //SignatureValidator sv= new SignatureValidator();
                                            SignatureValidator.CheckSignature(filePath);
                                            Console.WriteLine($"{elementName} = Image saved: {filePath}");
                                        }
                                        catch (Exception ex)
                                        {
                                            Console.WriteLine(
                                                $"Error converting {elementName} Base64 to image: {ex.Message}");
                                        }

                                        continue;
                                    }

                                    Console.WriteLine($"{elementName} = {element.Value.Trim()}");
                                }

                            }


                           // var nemsisSignatureGroups = new List<Model_NemsisSignatureData>();

                            for (int groupIndex = 0; groupIndex < signatureGroups.Count; groupIndex++)
                            {
                                XElement signatureGroup = signatureGroups[groupIndex];
                                int groupNumber = groupIndex + 1;

                                Console.WriteLine();
                                Console.WriteLine($"========== Processing SignatureGroup {groupNumber} ==========");

                                Model_NemsisSignatureData nemsisData = EsoAobConditionEvaluator.ReadSignatureGroup(signatureGroup, lookupCache, groupNumber);


                                nemsisSignatureGroups.Add(nemsisData);

                                Console.WriteLine($"Signer          : {nemsisData.SignerCode} - " + $"{nemsisData.SignerDescription}");

                                Console.WriteLine($"Reason          : {nemsisData.ReasonCode} - " + $"{nemsisData.ReasonDescription}");

                                Console.WriteLine($"Descriptions   : {string.Join(" | ", nemsisData.ReasonDescriptions)}");

                                Console.WriteLine($"Representative : {nemsisData.RepresentativeCode} - " + $"{nemsisData.RepresentativeDescription}");

                                Console.WriteLine($"Status         : {nemsisData.SignatureStatusCode} - " + $"{nemsisData.SignatureStatusDescription}");

                                Console.WriteLine($"Has Image      : {nemsisData.HasSignatureEvidence}");

                                Console.WriteLine($"Sign Image Validate     : {nemsisData.SignatureGraphic}");
                            }
                        }
                        
                    
                    Model_EsoStatusResult finalResult = EsoAobConditionEvaluator.EvaluateAllSignatureGroups(nemsisSignatureGroups, Path.GetFileName(file), i + 1, elementValue,  firstName, lastName, getCompanyInfo.CompanyCode,getCompanyInfo.CompanyName, hasZipFile:hasZipFile);
                    excelResults.Add(finalResult);
                    Console.WriteLine();
                    Console.WriteLine("=======================================");
                    Console.WriteLine("FINAL ESO STATUS");
                    Console.WriteLine("=======================================");

                    Console.WriteLine($"FileName          : " + Path.GetFileName(file));
                    Console.WriteLine($"Company Code      : {getCompanyInfo.CompanyCode}");
                    Console.WriteLine($"Company Name      : {getCompanyInfo.CompanyName}");
                    Console.WriteLine($"Date Of Service#  : {finalResult.DateOfService = incidentDateTime}");
                    Console.WriteLine($"Incident#         : {elementValue}");
                    Console.WriteLine($"FirstName         : {firstName}");
                    Console.WriteLine($"LastName          : {lastName}");
                    Console.WriteLine($"ESO Code          : {finalResult.EsoCode}");
                    Console.WriteLine($"ESO Description   : {finalResult.Description}");
                    Console.WriteLine($"Result            : {(finalResult.IsValid ? "VALID" : "INVALID")}");
                    Console.WriteLine($"Matched Group     : {finalResult.SignatureGroupNumber}");
                    Console.WriteLine($"Total Groups      : {finalResult.TotalSignatureGroups}");
                    Console.WriteLine($"Reason            : {finalResult.Reason}");
                    
                }
                

            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;

                Console.WriteLine(
                    $"Error processing: {file}");

                Console.WriteLine(ex.Message);

                Console.ResetColor();
            }
            
        }
        }

        var workbook = new XLWorkbook();

        var worksheet = workbook.Worksheets.Add("ESO Audit");

        worksheet.Cell(1, 1).Value = "FileName";
        worksheet.Cell(1, 2).Value = "Incident#";
        worksheet.Cell(1, 3).Value = "DOS";
        worksheet.Cell(1, 4).Value = "FirstName";
        worksheet.Cell(1, 5).Value = "LastName";
        worksheet.Cell(1, 6).Value = "ESO Code";
        worksheet.Cell(1, 7).Value = "ESO Description";
        worksheet.Cell(1, 8).Value = "Result";
        worksheet.Cell(1, 9).Value = "Matched Group";
        worksheet.Cell(1, 10).Value = "Total Groups";
        worksheet.Cell(1, 11).Value = "Reason";
        worksheet.Cell(1, 12).Value = "Company Code";
        worksheet.Cell(1, 13).Value = "Company Name";
        
        int row = 2;

        foreach (var item in excelResults)
        {
            worksheet.Cell(row, 1).Value = item.XmlFileName;
            worksheet.Cell(row, 2).Value = item.EResponse03;
            worksheet.Cell(row, 3).Value = item.DateOfService;
            worksheet.Cell(row, 4).Value = item.EPatient03;
            worksheet.Cell(row, 5).Value = item.EPatient02;
            worksheet.Cell(row, 6).Value = item.EsoCode;
            worksheet.Cell(row, 7).Value = item.Description;
            worksheet.Cell(row, 8).Value = item.IsValid;
            worksheet.Cell(row, 9).Value = item.SignatureGroupNumber;
            worksheet.Cell(row, 10).Value = item.TotalSignatureGroups;
            worksheet.Cell(row, 11).Value = item.Reason;
            worksheet.Cell(row, 12).Value = item.CompanyCode;
            worksheet.Cell(row, 13).Value = item.CompanyName;
            

            row++;
        }
        worksheet.Columns().AdjustToContents();

        worksheet.RangeUsed().SetAutoFilter();

        worksheet.Row(1).Style.Font.Bold = true;
        string excelFile = Path.Combine(inputPath,$"ESO_Audit_Result_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");

        workbook.SaveAs(excelFile);

        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"Excel generated: {excelFile}");
        Console.ResetColor();        
        return 0;
    }      

}



