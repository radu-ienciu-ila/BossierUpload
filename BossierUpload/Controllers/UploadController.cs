using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;
using BossierUpload.Models;
using Newtonsoft.Json;
using static BossierUpload.Controllers.UploadController.Converter;
using static BossierUpload.Models.DataModel;
using static BossierUpload.Models.MediaModel;
using System.Web.Http.Results;
using System.Security.Cryptography;
using System.Security.Policy;
using Microsoft.Ajax.Utilities;
using static BossierUpload.Controllers.UploadController;
using Microsoft.WindowsAzure.Storage;
using System.Text.RegularExpressions;
using System.Web.UI.WebControls;
using System.Xml.Linq;
using System.Web.Helpers;
using System.Data.SqlClient;
using System.Data;
using System.Web.Configuration;
using static BossierUpload.Class1.Converter;



namespace BossierUpload.Controllers
{
    public class UploadController : ApiController
    {

        private readonly HttpClient _client;
        private readonly string apiKey = System.Configuration.ConfigurationManager.AppSettings["ApiKey"];
        private readonly string azureEndpoint = System.Configuration.ConfigurationManager.AppSettings["AzureBlobStorageEndpoint"];
        private readonly string camaEndpoint = System.Configuration.ConfigurationManager.AppSettings["CamaEndpoint"];
        private readonly string camaUser = System.Configuration.ConfigurationManager.AppSettings["CamaUser"];
        private readonly string logsFilePath = System.Configuration.ConfigurationManager.AppSettings["LogsFilePath"];
        private ErrorDisplay errorDisplayD;
        private ErrorDisplay errorDisplayM;
        private object errorDisplay;
        string responsejson = "{"; //stores errors/warnings json
        string AssessmentID = string.Empty;
        string requestBody = string.Empty;
        private static List<ApexArea> apexAreas = new List<ApexArea>();

        public UploadController()
        {
            _client = new HttpClient();
        }


        [HttpGet]
        [Route("api/info")]
        public HttpResponseMessage Get()
        {
            return Request.CreateResponse(HttpStatusCode.OK, "I am alive from UploadController.");
        }

        [HttpGet]
        [Route("api/ImageUpload/GetUploadUrl")]
        public IHttpActionResult GetUploadUrl()
        {
            try
            {
                var sasUrlResponse = GetSasUrlFromApi();
                if (sasUrlResponse == null)
                {
                    return InternalServerError(new Exception("Failed to get SAS URL from API."));
                }
                return Ok(sasUrlResponse);
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }


        [HttpPost]
        [Route("api/camaupdate")]
        //public async Task<IHttpActionResult> UploadToCama([FromBody] OriginalData originalData)
        public async Task<IHttpActionResult> UploadToCama()
        {
            //OriginalData originalData2 = new OriginalData();
            OriginalData requestUpload = new OriginalData();
            // Read JSON payload from the current request
            var httpRequest = System.Web.HttpContext.Current.Request;


            string requestBody = string.Empty;
            //requestBody = httpRequest.ToString();
            try
            {
                requestBody = GetDocumentContents(httpRequest);
                string sss = string.Empty; ;
            }
            catch (Exception ex)
            {
                // request body failed
                return (IHttpActionResult)Request.CreateErrorResponse(HttpStatusCode.ExpectationFailed, ex.InnerException != null ? ex.InnerException.Message : ex.Message);
            }

            
            OriginalData requestUploadV1 = JsonConvert.DeserializeObject<OriginalData>(requestBody);


            //originalData2 = ConvertRequestUploadToV2(requestUpload);
            requestUpload = ConvertRequestUploadToV2(requestUploadV1);
            // log the updates into text file
            LogUploadUpdatesV2(requestUpload, requestBody, "0","All");

            // If all the data items have been uploaded before, return the service
            if (requestUpload.statusID == 100)
            {
                responsejson += string.Format("\"{0}\":{{\"{1}\":\"{2}\"}}", "Update", "-", "All the data items were uploaded before, no need to upload again.");
                responsejson += "}";
                var response1 = new HttpResponseMessage(HttpStatusCode.BadRequest);
                response1.Content = new StringContent(responsejson, Encoding.UTF8, "application/json");

                return new ResponseMessageResult(response1);
            }

            //try 
            //{
                if (requestUpload.media.Length > 0 &&  requestUpload.media.Any(x => x.RowPKFilter != null))
                //var mediaItem = requestUpload.media.FirstOrDefault(x => x.RowPKFilter != null);
                // AssessmentID = ExtractValue(requestUpload.media[0].RowPKFilter.ToLower(), "assessmentid='", "'");
                    AssessmentID = ExtractValue(requestUpload.media.FirstOrDefault(x => x.RowPKFilter != null).RowPKFilter.ToLower(), "assessmentid='", "'");
                else if (requestUpload.data.Length > 0 && requestUpload.data.Any(x => x.RowPKFilter != null))
                    AssessmentID = ExtractValue(requestUpload.data[0].RowPKFilter.ToLower(), "assessmentid='", "'");    
                else
                 { 
                responsejson += string.Format("\"{0}\":{{\"{1}\":\"{2}\"}}", "Errors" + "-Exceptions", "RowPKFilter", "No AssessmentID in RowPKFilter");
                    responsejson += "}";
                    var response1 = new HttpResponseMessage(HttpStatusCode.BadRequest);
                    response1.Content = new StringContent(responsejson, Encoding.UTF8, "application/json");

                    return new ResponseMessageResult(response1);
                }
                    

            //}
            //catch (Exception ex)
            //{
            //    // Changes statusID if no update to CAMA
            //    LogUploadUpdatesV2(originalData2, requestBody, "1");
            //    responsejson += string.Format("\"{0}\":{{\"{1}\":\"{2}\"}}", "Errors" + "-Exceptions", "RowPKFilter", ex.Message.ToString());
            //    var response1 = new HttpResponseMessage(HttpStatusCode.BadRequest);
            //    //string jsonErrors = JsonConvert.SerializeObject(errorDisplays);
            //    responsejson += "}";
            //    response1.Content = new StringContent(responsejson, Encoding.UTF8, "application/json");
            //    return new ResponseMessageResult(response1);
            //}

            // Dictionary to store generated Guids for each unique CAID
            // This will add new GUID to ImprovementAddonId for insert addons
            //Dictionary<string, string> caidToGuidMap = new Dictionary<string, string>();
            //Dictionary<string, string> taxIdToGuidMap = new Dictionary<string, string>();
            //Dictionary<string, string> workIdToGuidMap = new Dictionary<string, string>();
            //Dictionary<string, string> addonsIdToGuidMap = new Dictionary<string, string>();

            //Dictionary<string, string> workidToGuidMap = new Dictionary<string, string>();
            //        var groupedData = requestUpload.data
            //            .Where(d => d.TargetColumn.Equals("id", StringComparison.OrdinalIgnoreCase) && d.TargetTable == "WorkItemImprovements")
            //.GroupBy(d => d.TargetTable)
            //.Select(tableGroup => new
            //{
            //    TargetTable = tableGroup.Key,
            //    Columns = tableGroup
            //        .GroupBy(d => d.TargetColumn)
            //        .Select(columnGroup => new
            //        {
            //            TargetColumn = columnGroup.Key,
            //            Entries = columnGroup.ToList()
            //        })
            //        .ToList()
            //})
            //.ToList();

            var caidGuidWorkItemHome = new Dictionary<string, Guid>();
            var caidGuidWorkAddOnnsItemHome = new Dictionary<string, Guid>();
            var caidTaxIdToGuidMap = new Dictionary<string, Guid>();

            // For New Building and New Feature change the json CAIDs for the feature with caid from the building
            var groupedHomeAddOnsDataNewBLD = requestUpload.data
                                            .Where(d => d.TargetColumn.ToLower().Equals("ImprovementId", StringComparison.OrdinalIgnoreCase) && d.TargetTable == "WorkItemImprovementAddons" && d.RowPKFilter.Contains("CAID=") && d.TargetFilter != null)
                                            .GroupBy(d => new { CAID = ExtractCAID(d.RowPKFilter), d.TargetFilter })
                                            .Select(group => new
                                            {
                                                group.Key.CAID,
                                                group.Key.TargetFilter
                                            }).ToList();

            foreach (var item in requestUpload.data.Where(x => x.RowPKFilter.Contains(" CAID=")).ToArray())
            {
                //if (!string.IsNullOrEmpty(item.RowPKFilter))
                string caidfilter;
                caidfilter = ExtractValue(item.RowPKFilter.ToLower(), " caid=", "~");

                var result = groupedHomeAddOnsDataNewBLD.FirstOrDefault(x => x.CAID == caidfilter);

                if (result != null)
                {
                    item.RowPKFilter = Regex.Replace(item.RowPKFilter, $@"CAID={result.CAID}", $"CAID={result.TargetFilter}");
                }
            }

            // Select for json all "WorkItemImprovements" for insert / update DATA
            var groupedHomeData = requestUpload.data
                                            //.Where(d => d.TargetColumn.Equals("id", StringComparison.OrdinalIgnoreCase) && d.TargetTable == "WorkItemImprovements" && ExtractValue(d.RowPKFilter.ToLower(), "taxitemid='", "'") == "0")
                                            .Where(d => d.TargetColumn.ToLower().Equals("id", StringComparison.OrdinalIgnoreCase) && d.TargetTable == "WorkItemImprovements" && d.RowPKFilter.Contains("CAID="))
                                             //.Where(d => d.TargetColumn.Equals("id", StringComparison.OrdinalIgnoreCase) && d.TargetTable == "WorkItemImprovements" )
                                            .GroupBy(d => new { CAID = ExtractCAID(d.RowPKFilter), d.DataValue })
                                            .Select(group => new
                                            {
                                                group.Key.CAID,
                                                group.Key.DataValue
                                            }).ToList();

            // Select for json all "WorkItemImprovementAddons" for insert /update
            var groupedHomeAddOnsData = requestUpload.data
                                            .Where(d => d.TargetColumn.ToLower().Equals("id", StringComparison.OrdinalIgnoreCase) && d.TargetTable == "WorkItemImprovementAddons" && d.RowPKFilter.Contains("CAID="))
                                            .GroupBy(d => new { CAID = ExtractCAID(d.RowPKFilter), d.DataValue })
                                            .Select(group => new
                                            {
                                                group.Key.CAID,
                                                group.Key.DataValue
                                            }).ToList();


            // Create GUIDs
            foreach (var item in groupedHomeAddOnsData)
            {
                // Check if a Guid for this DataValue has already been created
                if (!caidGuidWorkAddOnnsItemHome.TryGetValue(item.DataValue, out Guid existingGuid))
                {
                    // Create a new Guid for the DataValue
                    Guid newGuid = Guid.NewGuid();
                    caidGuidWorkAddOnnsItemHome[item.CAID] = newGuid;
                    existingGuid = newGuid;
                }
                else

                // Map the CAID to the Guid for this DataValue
                caidGuidWorkAddOnnsItemHome[item.CAID] = existingGuid;
                // Check if a Guid for this DataValue has already been created
                if (!caidTaxIdToGuidMap.TryGetValue(item.DataValue, out Guid existingGuidTax))
                {
                    // Create a new Guid for the DataValue
                    Guid newGuidTax = Guid.NewGuid();
                    caidTaxIdToGuidMap[item.CAID] = newGuidTax;
                    existingGuidTax = newGuidTax;
                }
                // Map the CAID to the Guid for this DataValue
                caidTaxIdToGuidMap[item.CAID] = existingGuidTax;
            }


            // Create GUIDs
            foreach (var item in groupedHomeData)
            {
                // Check if a Guid for this DataValue has already been created
                if (!caidGuidWorkItemHome.TryGetValue(item.DataValue, out Guid existingGuid))
                {
                    // Create a new Guid for the DataValue
                    Guid newGuid = Guid.NewGuid();
                    caidGuidWorkItemHome[item.CAID] = newGuid;
                    existingGuid = newGuid;
                }
                // Map the CAID to the Guid for this DataValue
                caidGuidWorkItemHome[item.CAID] = existingGuid;
                // Check if a Guid for this DataValue has already been created
                if (!caidTaxIdToGuidMap.TryGetValue(item.DataValue, out Guid existingGuidTax))
                {
                    // Create a new Guid for the DataValue
                    Guid newGuidTax = Guid.NewGuid();
                    caidTaxIdToGuidMap[item.CAID] = newGuidTax;
                    existingGuidTax = newGuidTax;
                }
                // Map the CAID to the Guid for this DataValue
                caidTaxIdToGuidMap[item.CAID] = existingGuidTax;
            }

            // Select for json all "WorkItemMobileHomeImprovements" for insert / update DATA
            var groupedMobileHomeData = requestUpload.data
                                            .Where(d => d.TargetColumn.ToLower().Equals("id", StringComparison.OrdinalIgnoreCase) && d.TargetTable == "WorkItemMobileHomeImprovements" && d.RowPKFilter.Contains("CAID="))
                                            .GroupBy(d => new { CAID = ExtractCAID(d.RowPKFilter), d.DataValue })
                                            .Select(group => new
                                            {
                                                group.Key.CAID,
                                                group.Key.DataValue
                                            }).ToList();

            // Select for json all "WorkItemMobileImprovementAddons" for insert / update DATA
            var groupedMobileHomeAddOnsData = requestUpload.data
                                            .Where(d => d.TargetColumn.ToLower().Equals("id", StringComparison.OrdinalIgnoreCase) && d.TargetTable == "WorkItemMobileHomeImprovementAddons" && d.RowPKFilter.Contains("CAID="))
                                            .GroupBy(d => new { CAID = ExtractCAID(d.RowPKFilter), d.DataValue })
                                            .Select(group => new
                                            {
                                                group.Key.CAID,
                                                group.Key.DataValue
                                            }).ToList();

            // Create GUIDs DATA
            foreach (var item in groupedMobileHomeData)
            {
                // Check if a Guid for this DataValue has already been created
                if (!caidGuidWorkItemHome.TryGetValue(item.DataValue, out Guid existingGuid))
                {
                    // Create a new Guid for the DataValue
                    Guid newGuid = Guid.NewGuid();
                    caidGuidWorkItemHome[item.CAID] = newGuid;
                    existingGuid = newGuid;
                }
                // Map the CAID to the Guid for this DataValue
                caidGuidWorkItemHome[item.CAID] = existingGuid;

                // Check if a Guid for this DataValue has already been created
                if (!caidTaxIdToGuidMap.TryGetValue(item.DataValue, out Guid existingGuidTax))
                {
                    // Create a new Guid for the DataValue
                    Guid newGuidTax = Guid.NewGuid();
                    caidTaxIdToGuidMap[item.CAID] = newGuidTax;
                    existingGuidTax = newGuidTax;
                }

                // Map the CAID to the Guid for this DataValue
                caidTaxIdToGuidMap[item.CAID] = existingGuidTax;
            }

            foreach (var item in groupedMobileHomeAddOnsData)
            {
                // Check if a Guid for this DataValue has already been created
                if (!caidGuidWorkAddOnnsItemHome.TryGetValue(item.CAID, out Guid existingGuid))
                {
                    // Create a new Guid for the DataValue
                    Guid newGuid = Guid.NewGuid();
                    caidGuidWorkAddOnnsItemHome[item.CAID] = newGuid;
                    existingGuid = newGuid;
                }

                // Map the CAID to the Guid for this DataValue
                caidGuidWorkAddOnnsItemHome[item.CAID] = existingGuid;

                // Check if a Guid for this DataValue has already been created
                if (!caidTaxIdToGuidMap.TryGetValue(item.CAID, out Guid existingGuidTax))
                {
                    // Create a new Guid for the DataValue
                    Guid newGuidTax = Guid.NewGuid();
                    caidTaxIdToGuidMap[item.CAID] = newGuidTax;
                    existingGuidTax = newGuidTax;
                }
                // Map the CAID to the Guid for this DataValue
                caidTaxIdToGuidMap[item.CAID] = existingGuidTax;
            }

            foreach (var item in requestUpload.data.Where(x => new[] { "WorkItemImprovementAddons", "WorkItemImprovements", "WorkItemMobileHomeImprovements", "WorkItemMobileHomeImprovementAddons" }.Contains(x.TargetTable)).ToArray())
            {
                    //if (!string.IsNullOrEmpty(item.RowPKFilter))
                    if (ExtractValue(item.RowPKFilter.ToLower(), "taxitemid='", "'") == "0")
                //if (item.RowOperation == "I")
                {
                    //var caidMatch = Regex.Match(item.RowPKFilter, @"CAID=(\d+)");
                    string caidMatch = ExtractValue(item.RowPKFilter.ToLower(), " caid=", "~");

                    if (caidGuidWorkItemHome.TryGetValue(caidMatch.ToString(), out Guid assignedGuid))
                    {
                        Guid workID = assignedGuid;
                        if (item.TargetTable == "WorkItemImprovementAddons")
                        {
                            item.RowPKFilter = Regex.Replace(item.RowPKFilter, @"ImprovementId='[A-Z0-9-]+'", $"ImprovementId='{workID.ToString()}'");
                            //item.RowPKFilter = Regex.Replace(item.RowPKFilter, @"~Id='[A-Z0-9-]+'", $"~Id='{Guid.NewGuid().ToString("D").ToUpper()}'");
                        }
                        else if (item.TargetTable == "WorkItemImprovements")
                        {
                            item.RowPKFilter = Regex.Replace(item.RowPKFilter, @"~Id='[A-Z0-9-]+'", $"~Id='{workID.ToString()}'");
                        }
                        else if (item.TargetTable == "WorkItemMobileHomeImprovements")
                        {
                            item.RowPKFilter = Regex.Replace(item.RowPKFilter, @"~Id='[A-Z0-9-]+'", $"~Id='{workID.ToString()}'");
                        }
                        else if (item.TargetTable == "WorkItemMobileHomeImprovementAddons")
                        {
                            item.RowPKFilter = Regex.Replace(item.RowPKFilter, @"MobileHomeId='[A-Z0-9-]+'", $"MobileHomeId='{workID.ToString()}'");
                            //item.RowPKFilter = Regex.Replace(item.RowPKFilter, @"~Id='[A-Z0-9-]+'", $"~Id='{Guid.NewGuid().ToString("D").ToUpper()}'");
                        }
                    }
                    if (caidGuidWorkAddOnnsItemHome.TryGetValue(caidMatch.ToString(), out Guid assignedAddoonsGuid))
                    {
                        Guid workAddonnsID = assignedGuid;
                        if (item.TargetTable == "WorkItemImprovementAddons" || item.TargetTable == "WorkItemMobileHomeImprovementAddons")
                        {
                            //item.RowPKFilter = Regex.Replace(item.RowPKFilter, @"ImprovementId='[A-Z0-9-]+'", $"ImprovementId='{workID.ToString()}'");
                            item.RowPKFilter = Regex.Replace(item.RowPKFilter, @"~Id='[A-Z0-9-]+'", $"~Id='{workAddonnsID.ToString("D").ToUpper()}'");
                        }
                    }

                    if (caidTaxIdToGuidMap.TryGetValue(caidMatch.ToString(), out Guid assignedGuidTax))
                    {
                        Guid taxID = assignedGuidTax;
                        item.RowPKFilter = Regex.Replace(item.RowPKFilter, @"TaxItemId='[A-Z0-9-]+'", $"TaxItemId='{taxID.ToString()}' new='1'");
                    }
                }
                else if (ExtractValue(item.RowPKFilter.ToLower(), "~id='", "'") == "0")
                {
                    string caidMatch = ExtractValue(item.RowPKFilter.ToLower(), " caid=", "~");
                    if (caidGuidWorkAddOnnsItemHome.TryGetValue(caidMatch.ToString(), out Guid assignedAddoonsGuid))
                    {
                        Guid workAddonnsID = assignedAddoonsGuid;
                        if (item.TargetTable == "WorkItemImprovementAddons" || item.TargetTable == "WorkItemMobileHomeImprovementAddons")
                        {
                            //item.RowPKFilter = Regex.Replace(item.RowPKFilter, @"ImprovementId='[A-Z0-9-]+'", $"ImprovementId='{workID.ToString()}'");
                            item.RowPKFilter = Regex.Replace(item.RowPKFilter, @"~Id='[A-Z0-9-]+'", $"~Id='{workAddonnsID.ToString("D").ToUpper()}'");
                        }
                    }
                }
            }

            // Handle the taxitemId for new buidling new Sketch
            foreach (var item in requestUpload.media.Where(x => new[] { "TaxItemAttachments" }.Contains(x.TargetTable)).ToArray())
            {
                //if (!string.IsNullOrEmpty(item.RowPKFilter))
                if (ExtractValue(item.RowPKFilter.ToLower(), "taxitemid='", "'") == "0")
                //if (item.RowOperation == "I")
                {
                    //var caidMatch = Regex.Match(item.RowPKFilter, @"CAID=(\d+)");
                    string caidMatch = ExtractValue(item.RowPKFilter.ToLower(), " caid=", "~");

                    if (caidTaxIdToGuidMap.TryGetValue(caidMatch.ToString(), out Guid assignedGuidTax))
                    {
                        Guid taxID = assignedGuidTax;
                        item.RowPKFilter = Regex.Replace(item.RowPKFilter, @"TaxItemId='[A-Z0-9-]+'", $"TaxItemId='{taxID.ToString()}' new='1'");
                    }
                }
            }

            foreach (var item in requestUpload.media.Where(x => new[] {"WorkItemImprovements", "WorkItemMobileHomeImprovements"}.Contains(x.TargetTable)).ToArray())
            {
                //if (!string.IsNullOrEmpty(item.RowPKFilter))
                if (ExtractValue(item.RowPKFilter.ToLower(), "taxitemid='", "'") == "0")
                //if (item.RowOperation == "I")
                {
                    //var caidMatch = Regex.Match(item.RowPKFilter, @"CAID=(\d+)");
                    string caidMatch = ExtractValue(item.RowPKFilter.ToLower(), " caid=", "~");

                    if (caidGuidWorkItemHome.TryGetValue(caidMatch.ToString(), out Guid assignedGuid))
                    {
                        Guid workID = assignedGuid;
                        if (item.TargetTable == "WorkItemImprovements")
                        {
                            item.RowPKFilter = Regex.Replace(item.RowPKFilter, @"~Id='[A-Z0-9-]+'", $"~Id='{workID.ToString()}'");
                        }
                        else if (item.TargetTable == "WorkItemMobileHomeImprovements")
                        {
                            item.RowPKFilter = Regex.Replace(item.RowPKFilter, @"~Id='[A-Z0-9-]+'", $"~Id='{workID.ToString()}'");
                        }
                    }
                    if (caidTaxIdToGuidMap.TryGetValue(caidMatch.ToString(), out Guid assignedGuidTax))
                    {
                        Guid taxID = assignedGuidTax;
                        item.RowPKFilter = Regex.Replace(item.RowPKFilter, @"TaxItemId='[A-Z0-9-]+'", $"TaxItemId='{taxID.ToString()}' new='1'");
                    }
                }
            }


            string jsonString = JsonConvert.SerializeObject(requestUpload);

            // Call  Converter class 
            var converter = new Converter();
            // Create upload json for sketch
            var sketchConverterData = converter.ConvertSketchToNewStructure(requestUpload, apiKey, azureEndpoint, camaUser);
            var jsonSketch = sketchConverterData;
            // Create upload json for Data
            var convertedData = converter.ConvertDataToNewStructure(requestUpload, camaUser);
            var jsonData = convertedData;
            // Create upload json for Image
            var mediaConverterData = converter.ConvertMediaToNewStructure(requestUpload, apiKey, azureEndpoint, camaUser);
            var jsonMedia = mediaConverterData;

            List<ErrorDisplay> errorDisplays = new List<ErrorDisplay>();

            // CAMA upload
            try
            {
                _client.DefaultRequestHeaders.Clear();
                _client.DefaultRequestHeaders.Add("Authorization", apiKey);
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

                // Create a list to hold ErrorDisplay instances


                if (jsonData != null)
                {
                    var content = new StringContent(jsonData, System.Text.Encoding.UTF8, "application/json");
                    HttpRequestMessage request = new HttpRequestMessage(new HttpMethod("PATCH"), camaEndpoint + AssessmentID)
                    {
                        Content = content
                    };

                    // Send the request asynchronously
                    HttpResponseMessage response = await _client.SendAsync(request);

                    // Check if the response is successful
                    if (response.IsSuccessStatusCode)
                    {   //set DATA item statusid=100
                        // Read and return the response content as string
                        string responseBody = await response.Content.ReadAsStringAsync();
                        //return Ok(responseBody); // Return response body
                    }
                    else
                    {
                        // Handle the unsuccessful response
                        string responseBody = await response.Content.ReadAsStringAsync();
                        // Deserialize the JSON string into an ErrorResponse object
                        ErrorResponse errorResponse = JsonConvert.DeserializeObject<ErrorResponse>(responseBody);
                        ErrorDisplay errorDisplayD = new ErrorDisplay
                        {
                            type1 = "Data", 
                            type2 = errorResponse.Message, 
                           // Message = errorResponse.Errors[0].Message
                        };
                        if (errorResponse.Errors.Count > 0)
                        {
                            errorDisplayD.Message = errorResponse.Errors[0].Message;
                        }
                        else
                        {
                            errorDisplayD.Message = "No Errors details.";
                        }
                        errorDisplays.Add(errorDisplayD);
                        errorResponse = new ErrorResponse();

                        if (errorDisplays.Count > 0)
                        {
                            // Changes statusID if no update to CAMA
                            LogUploadUpdatesV2(requestUpload, requestBody, "1", "D");
                            int i = 1;
                            foreach (ErrorDisplay error in errorDisplays)
                            {
                                responsejson += string.Format("\"{0}\":{{\"{1}\":\"{2}\"}}", error.type2.ToString() + i.ToString(), error.type1.ToString(), error.Message.ToString());
                                if ((errorDisplays.Count - i) > 0) { responsejson += ","; }
                                i++;
                            }

                            var response1 = new HttpResponseMessage(HttpStatusCode.BadRequest);
                            string jsonErrors = JsonConvert.SerializeObject(errorDisplays);
                            responsejson += "}";
                            response1.Content = new StringContent(responsejson, Encoding.UTF8, "application/json");
                            return new ResponseMessageResult(response1);

                        }
                    }

                }
                if (jsonMedia != null)
                {
                    var content = new StringContent(jsonMedia, System.Text.Encoding.UTF8, "application/json");
                    HttpRequestMessage request = new HttpRequestMessage(new HttpMethod("PATCH"), camaEndpoint + AssessmentID)
                    {
                        Content = content
                    };

                    // Send the request asynchronously
                    HttpResponseMessage response = await _client.SendAsync(request);

                    // Check if the response is successful
                    if (response.IsSuccessStatusCode)
                    {
                        //set MEDIA statusid  = 100
                        // Read and return the response content as string
                        string responseBody = await response.Content.ReadAsStringAsync();
                        //return Ok(responseBody); // Return response body
                    }
                    else
                    {
                        string responseBody = await response.Content.ReadAsStringAsync();
                        // Deserialize the JSON string into an ErrorResponse object
                        ErrorResponse errorResponse = JsonConvert.DeserializeObject<ErrorResponse>(responseBody);
                        ErrorDisplay errorDisplayM = new ErrorDisplay
                        {
                            type1 = "Media", //
                            type2 = errorResponse.Message,
                         //   Message = errorResponse.Errors[0].Message
                        };
                        if (errorResponse.Errors.Count > 0)
                        {
                            errorDisplayM.Message = errorResponse.Errors[0].Message;
                        }
                        else
                        {
                            errorDisplayM.Message = "No Error details.";
                        }
                        errorDisplays.Add(errorDisplayM);
                        errorResponse = new ErrorResponse();

                        if (errorDisplays.Count > 0)
                        {
                            // Changes statusID if no update to CAMA
                            LogUploadUpdatesV2(requestUpload, requestBody, "1", "M");
                            int i = 1;
                            foreach (ErrorDisplay error in errorDisplays)
                            {
                                responsejson += string.Format("\"{0}\":{{\"{1}\":\"{2}\"}}", error.type2.ToString() + i.ToString(), error.type1.ToString(), error.Message.ToString());
                                if ((errorDisplays.Count - i) > 0) { responsejson += ","; }
                                i++;
                            }

                            var response1 = new HttpResponseMessage(HttpStatusCode.BadRequest);
                            string jsonErrors = JsonConvert.SerializeObject(errorDisplays);
                            responsejson += "}";
                            response1.Content = new StringContent(responsejson, Encoding.UTF8, "application/json");
                            return new ResponseMessageResult(response1);

                        }

                    }

                }
                if (jsonSketch != null)
                {
                    var content = new StringContent(jsonSketch, System.Text.Encoding.UTF8, "application/json");
                    HttpRequestMessage request = new HttpRequestMessage(new HttpMethod("PATCH"), camaEndpoint + AssessmentID)
                    {
                        Content = content
                    };

                    // Send the request asynchronously
                    HttpResponseMessage response = await _client.SendAsync(request);

                    // Check if the response is successful
                    if (response.IsSuccessStatusCode)
                    {
                        //set Sketch iten statusid  = 100
                        // Read and return the response content as string
                        string responseBody = await response.Content.ReadAsStringAsync();
                        //return Ok(responseBody); // Return response body
                    }
                    else
                    {
                        string responseBody = await response.Content.ReadAsStringAsync();
                        // Deserialize the JSON string into an ErrorResponse object
                        ErrorResponse errorResponse = JsonConvert.DeserializeObject<ErrorResponse>(responseBody);
                        ErrorDisplay errorDisplayS = new ErrorDisplay
                        {
                            type1 = "Sketch", //
                            type2 = errorResponse.Message,
                           // Message = errorResponse.Errors[0].Message
                        };
                        if (errorResponse.Errors.Count > 0)
                        {
                            errorDisplayS.Message = errorResponse.Errors[0].Message;
                        }
                        else
                        {
                            errorDisplayS.Message = "No Errors details.";
                        }
                        errorDisplays.Add(errorDisplayS);
                        errorResponse = new ErrorResponse();
                        //return BadRequest($"Request failed with status code {response.StatusCode}");
                        if (errorDisplays.Count > 0)
                        {
                            // Changes statusID if no update to CAMA
                            LogUploadUpdatesV2(requestUpload, requestBody, "1", "S");
                            int i = 1;
                            foreach (ErrorDisplay error in errorDisplays)
                            {
                                responsejson += string.Format("\"{0}\":{{\"{1}\":\"{2}\"}}", error.type2.ToString() + i.ToString(), error.type1.ToString(), error.Message.ToString());
                                if ((errorDisplays.Count - i) > 0) { responsejson += ","; }
                                i++;
                            }

                            var response1 = new HttpResponseMessage(HttpStatusCode.BadRequest);
                            string jsonErrors = JsonConvert.SerializeObject(errorDisplays);
                            responsejson += "}";
                            response1.Content = new StringContent(responsejson, Encoding.UTF8, "application/json");
                            return new ResponseMessageResult(response1);

                        }
                    }
                }

                if (errorDisplays.Count == 0)
                {
                    //set MAIn statusid 100 

                    return Ok($"all done");
                }
                else
                {
                    // Changes statusID if no update to CAMA
                   // LogUploadUpdatesV2(requestUpload, requestBody, "1");
                    int i = 1;
                    foreach (ErrorDisplay error in errorDisplays)
                    {
                         responsejson += string.Format("\"{0}\":{{\"{1}\":\"{2}\"}}",  error.type2.ToString() + i.ToString(), error.type1.ToString(), error.Message.ToString());
                        if ((errorDisplays.Count - i) > 0) { responsejson += ","; }
                        i++;
                    }

                    var response1 = new HttpResponseMessage(HttpStatusCode.BadRequest);
                    string jsonErrors = JsonConvert.SerializeObject(errorDisplays);
                    responsejson += "}";
                    response1.Content = new StringContent(responsejson, Encoding.UTF8, "application/json");
                    return new ResponseMessageResult(response1);

                }
            }
            catch (Exception ex)
            {
                // Changes statusID if no update to CAMA
                //LogUploadUpdatesV2(requestUpload, requestBody, "1");
                responsejson += string.Format("\"{0}\":{{\"{1}\":\"{2}\"}}", "Errors" + "-Exceptions", "-", ex.Message.ToString());
                var response1 = new HttpResponseMessage(HttpStatusCode.BadRequest);
                string jsonErrors = JsonConvert.SerializeObject(errorDisplays);
                responsejson += "}";
                response1.Content = new StringContent(responsejson, Encoding.UTF8, "application/json");
                return new ResponseMessageResult(response1);
                //// Handle exceptions
                //return InternalServerError(ex);
            }
        }

        private static string ExtractCAID(string rowPKFilter)
        {
            
            var match = Regex.Match(rowPKFilter, @"and CAID=(\d+)");
            
            return match.Success ? match.Groups[1].Value : null;
        }
        private string GetDocumentContents(HttpRequest Request)
        {
            string documentContents;
            using (Stream receiveStream = Request.InputStream)
            {
                using (StreamReader readStream = new StreamReader(receiveStream, Encoding.UTF8))
                {
                    documentContents = readStream.ReadToEnd();
                }
            }
            return documentContents;
        }
        public OriginalData ConvertRequestUploadToV2(OriginalData requestUpload)
        {
            OriginalData rtnRequestUploadV2 = new OriginalData();

            //rtnRequestUploadV2.insertedID = null;
            rtnRequestUploadV2.statusID = 0;
            rtnRequestUploadV2.hashCode = "";
            rtnRequestUploadV2.propertyID = requestUpload.propertyID;
            rtnRequestUploadV2.userName = requestUpload.userExternalID;

            // Add data items
            List<DataItem> dataItemsV2 = new List<DataItem>();
            foreach (DataItem dataItem in requestUpload.data)
            {
                DataItem newDataItemV2 = new DataItem();

                newDataItemV2.insertedID = null;
                newDataItemV2.statusID = 0;
                newDataItemV2.hashCode = "";
                newDataItemV2.TargetTable = dataItem.TargetTable;
                newDataItemV2.TargetColumn = dataItem.TargetColumn;
                newDataItemV2.TargetColumnType = dataItem.TargetColumnType;
                newDataItemV2.DataValue = dataItem.DataValue;
                newDataItemV2.DataValue_old = dataItem.DataValue_old;
                newDataItemV2.TargetFilter = dataItem.TargetFilter;
                newDataItemV2.RowPKFilter = dataItem.RowPKFilter;
                newDataItemV2.RowOperation = dataItem.RowOperation;
                newDataItemV2.ItemOperation = dataItem.ItemOperation;
                newDataItemV2.UpdateType = dataItem.UpdateType;
                newDataItemV2.ModifiedBy = dataItem.ModifiedBy;
                newDataItemV2.ModifiedDate = dataItem.ModifiedDate;

                // Force the DataValue=0, if int, smallint
                if (dataItem.TargetColumnType != null && dataItem.DataValue != null && dataItem.DataValue == "")
                {
                    switch (dataItem.TargetColumnType.ToLower())
                    {
                        case "int":
                        case "smallint":
                            newDataItemV2.DataValue = "0";
                            break;
                    }
                }

                newDataItemV2.hashCode = newDataItemV2.Get8CharacterMD5Hash();

                dataItemsV2.Add(newDataItemV2);
            }

            // Add media items
            List<MediaItem> mediaItemsV2 = new List<MediaItem>();
            foreach (MediaItem mediaItem in requestUpload.media)
            {
                MediaItem newMediaItemV2 = new MediaItem();

                newMediaItemV2.insertedID = null;
                newMediaItemV2.statusID = 0;
                newMediaItemV2.hashCode = "";
                newMediaItemV2.TargetTable = mediaItem.TargetTable;
                newMediaItemV2.TargetColumn = mediaItem.TargetColumn;
                newMediaItemV2.TargetColumnType = mediaItem.TargetColumnType;
                newMediaItemV2.DataValue = mediaItem.DataValue;
                newMediaItemV2.DataValue_old = mediaItem.DataValue_old;
                newMediaItemV2.TargetFilter = mediaItem.TargetFilter;
                newMediaItemV2.RowPKFilter = mediaItem.RowPKFilter;
                newMediaItemV2.RowOperation = mediaItem.RowOperation;
                newMediaItemV2.ItemOperation = mediaItem.ItemOperation;
                newMediaItemV2.UpdateType = mediaItem.UpdateType;
                newMediaItemV2.ModifiedBy = mediaItem.ModifiedBy;
                newMediaItemV2.ModifiedDate = mediaItem.ModifiedDate;

                newMediaItemV2.DescType = mediaItem.DescType;
                newMediaItemV2.DescString = mediaItem.DescString;
                newMediaItemV2.DescNote = mediaItem.DescNote;
                newMediaItemV2.ImageData = mediaItem.ImageData;
                newMediaItemV2.IsSketch = mediaItem.IsSketch;

                newMediaItemV2.hashCode = newMediaItemV2.Get8CharacterMD5Hash();

                // For image, resize the image
                if (newMediaItemV2.IsSketch == "0" && newMediaItemV2.ImageData != null)
                {
                    newMediaItemV2.ImageData = ResizeImageBase64String(newMediaItemV2.ImageData);
                }

                mediaItemsV2.Add(newMediaItemV2);
            }
            rtnRequestUploadV2.data = dataItemsV2.ToArray();
            rtnRequestUploadV2.media = mediaItemsV2.ToArray();

            // Compute hash
            rtnRequestUploadV2.hashCode = rtnRequestUploadV2.Get8CharacterMD5Hash();

            return rtnRequestUploadV2;
        }

        public class Converter
        {
            //public class SketchConverter
            //{
            private readonly HttpClient _clientMediaGet = new HttpClient();
            private readonly HttpClient _clientMediaPut = new HttpClient();
            string Name = string.Empty;
            string Url = string.Empty;


            public Converter()
            {
                _clientMediaGet = new HttpClient();
                _clientMediaPut = new HttpClient();
                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            }
            public string ConvertSketchToNewStructure(OriginalData requestUpload, string apiKey, string azureEndpoint, string camaUser)
            {
                //if (requestUpload.media.Length > 0 && requestUpload.media.Any(x => x.IsSketch == "1" && x.statusID == 0 && x.DescType == "4" && x.ImageData != null && x.RowPKFilter != null))
                if (requestUpload.media.Length > 0 && requestUpload.media.Any(x => x.IsSketch == "1" && x.statusID == 0 && x.ImageData != null && x.RowPKFilter != null && x.RowOperation != "D"))
                {
                   
                    
                    
                    ////var taxItemId = ExtractValue(requestUpload.media[0].RowPKFilter, "TaxItemId='", "'");
                    //var taxItemId = ExtractValue(requestUpload.media.FirstOrDefault(x => x.IsSketch == "1" && x.statusID == 0 && x.ImageData != null && x.RowPKFilter != null).RowPKFilter, "TaxItemId='", "'");
                    ////var attItemId = ExtractValue(item.RowPKFilter.ToLower(), "~Id=", " and");

                    //ExtractValue(requestUpload.media.FirstOrDefault(x => x.IsSketch == "1" && x.statusID == 0 && x.ImageData != null && x.RowPKFilter != null).RowPKFilter, "TaxItemId='", "'");
                    //// Create a new TaxItem object
                    //var newTaxItem = new AttachmentTaxItem
                    //{
                    //    Id = taxItemId,
                    //};

                    var SketchConverterData = new SkectchOutputJson
                    {
                        UserId = camaUser,
                        TaxItems  = new List<AttachmentTaxItem>()

                    };
                    string existingTaxItemId = "";
                    string taxItemId = "";
                    foreach (var item in requestUpload.media.Where(x => (x.IsSketch == "1" && x.statusID == 0  && x.ImageData != null)).ToArray())
                       // foreach (var item in requestUpload.media.Where(x => (x.IsSketch == "1" && x.statusID == 0 && x.DescType == "4" && x.ImageData != null)).ToArray())
                    {

                        //var taxItemId = ExtractValue(requestUpload.media[0].RowPKFilter, "TaxItemId='", "'");
                        var taxItemIdNew = ExtractValue(item.RowPKFilter, "TaxItemId='", "'");
                        //var attItemId = ExtractValue(item.RowPKFilter.ToLower(), "~Id=", " and");
                        //ExtractValue(requestUpload.media.FirstOrDefault(x => x.IsSketch == "1" && x.statusID == 0 && x.ImageData != null && x.RowPKFilter != null).RowPKFilter, "TaxItemId='", "'");
                        var newTaxItem = SketchConverterData.TaxItems.FirstOrDefault(ti => ti.Id == taxItemIdNew);

                        if (newTaxItem == null)
                        {
                            // Create a new TaxItem object
                            newTaxItem = new AttachmentTaxItem
                            {
                                Id = taxItemIdNew.ToString(),
                            };
                            SketchConverterData.TaxItems.Add(newTaxItem);
                        }



                        //if (existingTaxItemId != null && taxItemIdNew != existingTaxItemId)
                        //{
                        //    existingTaxItemId = taxItemIdNew;
                        //    taxItemId = taxItemIdNew;

                        //}
                        //else
                        //{
                        //    // Create a new TaxItem object
                        //    var newTaxItem = new AttachmentTaxItem
                        //    {
                        //        Id = taxItemId,
                        //    };

                        //}



                        //// Create a new TaxItem object
                        //var newTaxItem = new AttachmentTaxItem
                        //{
                        //    Id = taxItemId,
                        //};

                        if (item.ItemOperation == "DD")
                        {
                            var AttachmentDataDelete = new AttachmentData
                            {
                                Id = ExtractValue(item.RowPKFilter.ToLower(), "id='", "'"),
                                Action = "Delete",
                            };
                            // Add the new attachment to the TaxItem's attachment list
                            newTaxItem.TaxItemAttachments.Add(AttachmentDataDelete);
                        }
                        else //if(item.ItemOperation == "DD")
                        {
                            _clientMediaGet.DefaultRequestHeaders.Authorization = null;
                            _clientMediaGet.DefaultRequestHeaders.Add("Authorization", apiKey);
                            var response = _clientMediaGet.GetAsync(azureEndpoint).Result;

                            if (response.IsSuccessStatusCode)
                            {
                                var content = response.Content.ReadAsAsync<dynamic>().Result;
                                //return new { Name = (string)content.Name, Url = (string)content.Url };
                                Name = (string)content.Name;
                                Url = (string)content.Url;
                            }
                            string base64Prefix = "data:image/jpg;base64,";
                            string Filename = string.Concat("Sketch" + requestUpload.propertyID.ToString() + "_" + item.DataValue.ToString() + ".jpg");
                            string ContentType = "application/ax7";
                            if (item.DescType == "1")
                            {
                                base64Prefix = "data:image/jpg;base64,";
                                Filename = string.Concat("Sketch" + requestUpload.propertyID.ToString() + "_" + item.DataValue.ToString() + ".jpg");
                                ContentType = "image/jpeg";
                            }

                            else if (item.DescType == "4")
                            {
                                base64Prefix = "data:application/ax7;base64,";
                                Filename = string.Concat("Sketch" + requestUpload.propertyID.ToString() + "_" + item.DataValue.ToString() + ".ax7");
                                ContentType = "application/ax7";
                            }


                            string base64String = item.ImageData.StartsWith(base64Prefix)
                                   ? item.ImageData.Substring(base64Prefix.Length)
                                   : item.ImageData;

                            // Convert the Base64 string to a byte array
                            byte[] imageDataBytes = System.Convert.FromBase64String(base64String);


                            byte[] dataBytes;
                            if (item.DescType == "1")
                            {
                                dataBytes = ConvertPngToJpg(imageDataBytes);
                            }
                            else
                            {
                                dataBytes = Encoding.UTF8.GetBytes(base64String);
                            }

                            var fileContent = new ByteArrayContent(dataBytes);

                            // Use HttpClient to upload the file to the SAS URL
                            _clientMediaPut.DefaultRequestHeaders.Remove("x-ms-blob-type");
                            _clientMediaPut.DefaultRequestHeaders.Add("x-ms-blob-type", "BlockBlob");
                            //fileContent.Headers.ContentType = new MediaTypeHeaderValue("application/ax7");
                            if (item.DescType == "1")
                            {
                                fileContent.Headers.ContentType = new MediaTypeHeaderValue("image/jpeg");
                            }
                            else
                            {
                                fileContent.Headers.ContentType = new MediaTypeHeaderValue("application/ax7");
                                List<ApexInfo> areas = JsonConvert.DeserializeObject<List<ApexInfo>>(item.DescString);

                                // add Code and area to ApexArea Data Model
                                var codeNetAreaCombinations = areas.Select(area => new { area.Code, area.NetArea });
                                // Create a list to hold the new ApexArea objects
                                //List<ApexArea> apexAreasToAdd = new List<ApexArea>();
                                foreach (var combo in codeNetAreaCombinations)
                                {
                                    apexAreas.Add(new ApexArea { Code = combo.Code, NetArea = combo.NetArea.ToString() });

                                }
                            }

                            var putResponse = _clientMediaPut.PutAsync(Url, fileContent).Result;
                            //var putContenP = putResponse.Content.ReadAsAsync<dynamic>().Result;

                            long sizeInBytes = dataBytes.LongLength;

                            // if update sketch include DELETE
                            if (item.RowOperation == "U" && ExtractValue(item.RowPKFilter, "~Id='", "'") != "0")
                            {
                                var AttachmentDataDelete = new AttachmentData
                                {
                                    Id = ExtractValue(item.RowPKFilter, "~Id='", "'"),
                                    Action = "Delete",
                                };
                                // Add the new attachment to the TaxItem's attachment list
                                newTaxItem.TaxItemAttachments.Add(AttachmentDataDelete);
                            }

                            //if (item.RowOperation == "U")
                            //{
                            //    var AttachmentDataUpdate = new AttachmentData
                            //    {
                            //        Id = ExtractValue(item.RowPKFilter.ToLower(), "id='", "'"),
                            //        Action = "Update",
                            //        Name = Name,
                            //        ContentType = ContentType,
                            //        SizeInBytes = sizeInBytes.ToString(),
                            //        AttachmentTypeDescription = "DRAWING",
                            //        LocalFileName = Filename,
                            //    };
                            //    // Add the new attachment to the TaxItem's attachment list
                            //    newTaxItem.TaxItemAttachments.Add(AttachmentDataUpdate);
                            //}
                            //else
                            //{
                            var AttachmentData = new AttachmentData
                                {
                                    Id = Guid.NewGuid().ToString("D").ToUpper(),
                                    Action = "Add",
                                    Name = Name,
                                    ContentType = ContentType,
                                    SizeInBytes = sizeInBytes.ToString(),
                                    AttachmentTypeDescription = "DRAWING",
                                    LocalFileName = Filename,
                                };
                                // Add the new attachment to the TaxItem's attachment list
                                newTaxItem.TaxItemAttachments.Add(AttachmentData);
                            //}
                            //// Add the new attachment to the TaxItem's attachment list
                            //newTaxItem.TaxItemAttachments.Add(AttachmentData);
                        }
                    }

                    //SketchConverterData.TaxItems.Add(newTaxItem);
                    // JSON serialization settings to ignore null values
                    var settings = new JsonSerializerSettings
                    {
                        NullValueHandling = NullValueHandling.Ignore,
                        Formatting = Formatting.Indented
                    };
                    // Serialize output object to JSON
                    string outputJsonString = JsonConvert.SerializeObject(SketchConverterData, settings);
                    //return mediaConverterData;
                    return outputJsonString;

            }
            else { return null; }
            }

            public string ConvertMediaToNewStructure(OriginalData requestUpload, string apiKey, string azureEndpoint, string camaUser)
            {

                if (requestUpload.media.Length > 0 && requestUpload.media.Any(x => x.IsSketch == "0" && x.statusID == 0) && requestUpload.media.Any(x => x.RowPKFilter != null && x.RowOperation != "D"))
                {
                    var mediaConverterData = new OutputJson
                    {
                        UserId = camaUser,
                        Images = new List<ImageData>()
                    };

                    foreach (var item in requestUpload.media.Where(x => (x.IsSketch == "0")).ToArray())
                    {
                        _clientMediaGet.DefaultRequestHeaders.Authorization = null;
                        _clientMediaGet.DefaultRequestHeaders.Add("Authorization", apiKey);

                        var response = _clientMediaGet.GetAsync(azureEndpoint).Result;

                        if (response.IsSuccessStatusCode)
                        {
                            var content = response.Content.ReadAsAsync<dynamic>().Result;
                            //return new { Name = (string)content.Name, Url = (string)content.Url };
                            Name = (string)content.Name;
                            Url = (string)content.Url;
                        }

                        // Get the image data
                        const string base64Prefix = "data:image/jpeg;base64,";
                        string base64String = item.ImageData.StartsWith(base64Prefix)
                            ? item.ImageData.Substring(base64Prefix.Length)
                            : item.ImageData;

                        // Convert the Base64 string to a byte array
                        byte[] imageDataBytes = System.Convert.FromBase64String(base64String);
                        byte[] imageBytes = ConvertPngToJpg(imageDataBytes);

                        var fileContent = new ByteArrayContent(imageBytes);
                        // Use HttpClient to upload the file to the SAS URL
                        _clientMediaPut.DefaultRequestHeaders.Remove("x-ms-blob-type");
                        _clientMediaPut.DefaultRequestHeaders.Add("x-ms-blob-type", "BlockBlob");
                        fileContent.Headers.ContentType = new MediaTypeHeaderValue("image/jpeg");

                        var putResponse = _clientMediaPut.PutAsync(Url, fileContent).Result;
                        //var putContenP = putResponse.Content.ReadAsAsync<dynamic>().Result;

                        // Build image file name
                        string Filename;
                        Filename = string.Concat("Media_" + requestUpload.propertyID.ToString() + "_" + item.DataValue.ToString() + ".jpg");

                        long sizeInBytes = imageBytes.LongLength;
                        
                        string ImageTag = "";
                        string ImageDesc = "";
                        string ImageDetails = "";
                        if (!string.IsNullOrEmpty(item.DescNote))
                        {
                            string input = item.DescNote;
                            string[] parts = input.Split('~');
                            //ImageTag = ExtractValue(item.DescNote, "", "~");
                            ImageTag = parts[1];
                            ImageDesc = parts[0];
                            ImageDetails = parts[3];
                        }

                        var imageData = new ImageData
                        {
                            Id = Guid.NewGuid().ToString("D").ToUpper(),
                            Action = "Add",
                            Name = Name,
                            ContentType = "image/jpeg",
                            SizeInBytes = sizeInBytes.ToString(),
                            LocalFileName = Filename,
                            SortOrder = "null",
                            MetaData = new List<MetaData>
                            {
                                new MetaData
                            {
                            Name = "Image Tag",
                            Value = new MetaDataValue { Before = null, After = ImageTag.ToString() }
                            },
                                new MetaData
                                {
                                Name = "Image Description",
                                Value = new MetaDataValue { Before = null, After =ImageDesc.ToString() }
                                },
                                new MetaData
                                {
                                Name = "Image Details",
                                Value = new MetaDataValue { Before = null, After =ImageDetails.ToString() }
                                }
                            }
                        };

                        mediaConverterData.Images.Add(imageData);
                    }
                    // Serialize output object to JSON
                    string outputJsonString = JsonConvert.SerializeObject(mediaConverterData, Formatting.Indented);
                    //return mediaConverterData;
                    return outputJsonString;

                }
                else { return null; }
            }
            static long GetImageSizeInBytes(System.Drawing.Image image)
                {
                    using (MemoryStream ms = new MemoryStream())
                    {
                        // Save the image to the memory stream in its original format
                        image.Save(ms, image.RawFormat);

                        // Return the length of the memory stream which is the size in bytes
                        return ms.Length;
                    }
                }
            public string ConvertDataToNewStructure(OriginalData requestUpload, string camaUser)
            {
                string unitFlag = "0";
                string apexFlag = "0";
                string newTargetColum;
                string taxItemIdDel = "";
                //if (requestUpload.data.Length > 0 && requestUpload.media.Any(x => x.statusID == 0))
                if (requestUpload.data.Length > 0 && requestUpload.data.Any(x =>  x.statusID == 0  && x.RowPKFilter != null))
                    {
                    var convertedData = new ConvertedData
                    {
                        UserId = camaUser,
                        TaxItems = new List<TaxItem>()
                    };

                    //foreach (var item in originalData.data.Where(x => (x.TargetColumn != "Id")).ToArray())
                    //foreach (var item in originalData.data)

                    //foreach (var item in originalData.data.Where(x => !new[] { "Id", "id", "BypassCAMAUpdate" }.Contains(x.TargetColumn)).ToArray())
                    foreach (var item in requestUpload.data.Where(x => new[] {  "WorkItemImprovements", "WorkItemMobileHomeImprovements"}.Contains(x.TargetTable) && x.RowOperation == "D").ToArray())
                    //foreach (var item in requestUpload.data.Where(x => (x.TargetColumn.ToLower() == "id") && (x.TargetTable == "WorkItemImprovements") && x.RowOperation == "D").ToArray())
                    {
                         taxItemIdDel = ExtractValue(item.RowPKFilter.ToLower(), "taxitemid='", "'");
                        var existingTaxItemDel = convertedData.TaxItems.FirstOrDefault(ti => ti.Id == taxItemIdDel && ti.Action == "Delete");

                        if (existingTaxItemDel == null)
                        {
                            existingTaxItemDel = new TaxItem
                        {
                            Id = taxItemIdDel,
                            Action = "Delete"
                        };

                        convertedData.TaxItems.Add(existingTaxItemDel);
                        }


                    }


                    foreach (var item in requestUpload.data.Where(x => (x.TargetColumn.ToLower() != "id") && x.statusID == 0 && (x.TargetColumn.ToLower() != "taxitemnumber") && (ExtractValue(x.RowPKFilter.ToLower(), "taxitemid='", "'") != taxItemIdDel)).ToArray())
                    {
                        var taxItemId = ExtractValue(item.RowPKFilter.ToLower(), "taxitemid='", "'");
                        var caid = ExtractValue(item.RowPKFilter.ToLower(), "and caid=", "~");
                        var newTaxitem = ExtractValue(item.RowPKFilter.ToLower(), "new='", "'");
                        unitFlag = "0";
                        var rowOperationAddons = item.RowOperation;
                        switch (rowOperationAddons)
                        {
                            case "U":
                                rowOperationAddons = "Update";
                                break;
                            case "I":
                                rowOperationAddons = "Add";
                                break;
                            case "D":
                                rowOperationAddons = "Delete";
                                break;
                            default:
                                rowOperationAddons = "Update";
                                break;
                        }

                        var rowOperation = item.RowOperation;
                        switch (rowOperation)
                        {
                            case "U":
                                rowOperation = "Update";
                                break;
                            case "I":
                                rowOperation = "Add";
                                break;
                            case "D":
                                rowOperation = "Delete";
                                break;
                            default:
                                rowOperation = "Update";
                                break;
                        }
                        if(newTaxitem == "1")
                        {
                            rowOperation = "Add";

                        }
                        else
                        {
                            rowOperation = "Update";
                        }

                        //else
                        //{
                        //    if((item.TargetTable == "WorkItemImprovementAddons" || item.TargetTable == "WorkItemMobileHomeImprovementAddons") && rowOperation == "Delete")
                        //    {
                        //        rowOperation = "Delete";
                        //    }

                        //}


                        var existingTaxItem = convertedData.TaxItems.FirstOrDefault(ti => ti.Id == taxItemId && ti.Action == rowOperation);
                       // var existingTaxItem = convertedData.TaxItems.FirstOrDefault(ti => ti.Id == taxItemId && ti.Action == "Update");
                        if (existingTaxItem == null)
                        {
                            existingTaxItem = new TaxItem
                            {
                                Id = taxItemId,
                                Action = rowOperation, 
                                //TaxClassId = new List<TaxClassId>(),
                                //Units = new List<Unit>(),
                                DynamicProperties = new ExpandoObject(),
                                MappingParcels = new List<MappingParcel>(),
                                WorkItemImprovements = new List<WorkItemImprovement>(),
                                WorkItemMobileHomeImprovements = new List<WorkItemMobileHomeImprovement>()
                            };

                            convertedData.TaxItems.Add(existingTaxItem);
                        }


                        var MappingParcelId = ExtractValue(item.RowPKFilter, "ParcelId='", "'");
                        var existingMappingParcel = existingTaxItem.MappingParcels.FirstOrDefault(wi => wi.Id == MappingParcelId);
                        if (existingMappingParcel == null)
                        {
                            if (rowOperation == "Update")
                            {
                                existingMappingParcel = new MappingParcel
                                {
                                    Action = "Delete",
                                    Id = MappingParcelId,
                                };
                                existingTaxItem.MappingParcels.Add(existingMappingParcel);
                            }
                            //if (rowOperation == "Add")
                            //{
                                existingMappingParcel = new MappingParcel
                                {
                                    Action = "Add",
                                    Id = MappingParcelId,
                                };

                                existingTaxItem.MappingParcels.Add(existingMappingParcel);
                                
                            //}
                        }
                        //var workItemImprovementId = ExtractValue(item.RowPKFilter, "Id='", "'");
                        string workItemImprovementId = string.Empty;
                        string workItemMobileImprovementId = string.Empty;

                        var existingWorkItemImprovement = new WorkItemImprovement();
                        existingWorkItemImprovement = null;

                        var existingworkItemMobileImprovement = new WorkItemMobileHomeImprovement();
                        existingworkItemMobileImprovement = null;

                        //if (existingWorkItemImprovement == null)
                        //{
                        //    existingWorkItemImprovement = new WorkItemImprovement
                        //    {
                        //        Id = workItemImprovementId,
                        //        //Action = rowOperation,
                        //        Action = "Update",
                        //        DynamicProperties = new ExpandoObject(),
                        //        Addons = new List<WorkItemImprovementAddon>()
                        //    };
                        //    existingTaxItem.WorkItemImprovements.Add(existingWorkItemImprovement);
                        //}

                        if (item.TargetTable == "WorkItemImprovements")
                        {
                            workItemImprovementId = ExtractValue(item.RowPKFilter, "Id='", "'");
                            existingWorkItemImprovement = existingTaxItem.WorkItemImprovements.FirstOrDefault(wi => wi.Id == workItemImprovementId);
                            if (existingWorkItemImprovement == null)
                            {
                                existingWorkItemImprovement = new WorkItemImprovement
                                {
                                    Id = workItemImprovementId,
                                    Action = rowOperation,
                                    DynamicProperties = new ExpandoObject(),
                                    ApexAreas = new List<ApexArea>(),
                                    Addons = new List<WorkItemImprovementAddon>()
                                };
                                existingTaxItem.WorkItemImprovements.Add(existingWorkItemImprovement);
                                // add AppreasalYear for new building - Insert only
                                if (rowOperation == "Add")
                                {
                                    ((IDictionary<string, object>)existingWorkItemImprovement.DynamicProperties)["AppraisalDate"] = new BeforeAfter
                                    {
                                        Before = null,
                                        After = DateTime.Now.ToString("yyyy-MM-dd")
                                    };
                                }
                            }
                        }
                        else if (item.TargetTable == "WorkItemMobileHomeImprovements")
                        {
                            workItemMobileImprovementId = ExtractValue(item.RowPKFilter, "Id='", "'");
                            existingworkItemMobileImprovement = existingTaxItem.WorkItemMobileHomeImprovements.FirstOrDefault(wi => wi.Id == workItemMobileImprovementId);
                            if (existingworkItemMobileImprovement == null)
                            {
                                existingworkItemMobileImprovement = new WorkItemMobileHomeImprovement
                                {
                                    Id = workItemMobileImprovementId,
                                    Action = rowOperation,
                                    DynamicProperties = new ExpandoObject(),
                                    ApexAreas = new List<ApexArea>(),
                                    Addons = new List<WorkItemMobileHomeImprovementAddon>()
                                };
                                existingTaxItem.WorkItemMobileHomeImprovements.Add(existingworkItemMobileImprovement);
                                // add AppreasalYear for new building - Insert only
                                if (rowOperation == "Add")
                                {
                                    ((IDictionary<string, object>)existingworkItemMobileImprovement.DynamicProperties)["AppraisalDate"] = new BeforeAfter
                                    {
                                        Before = null,
                                        After = DateTime.Now.ToString("yyyy-MM-dd")
                                    };
                                }
                            }
                        }
                        else if (item.TargetTable == "WorkItemImprovementAddons")
                        {
                            workItemImprovementId = ExtractValue(item.RowPKFilter, "ImprovementId='", "'");
                             existingWorkItemImprovement = existingTaxItem.WorkItemImprovements.FirstOrDefault(wi => wi.Id == workItemImprovementId);
                            if (existingWorkItemImprovement == null)
                            {
                                existingWorkItemImprovement = new WorkItemImprovement
                                {
                                    Id = workItemImprovementId,
                                    Action = rowOperation,
                                    //Action = "Update",
                                    DynamicProperties = new ExpandoObject(),
                                    Addons = new List<WorkItemImprovementAddon>()
                                };
                                existingTaxItem.WorkItemImprovements.Add(existingWorkItemImprovement);
                                // add AppreasalYear for new building - Insert only
                                if (rowOperation == "Add")
                                {
                                    ((IDictionary<string, object>)existingWorkItemImprovement.DynamicProperties)["AppraisalDate"] = new BeforeAfter
                                    {
                                        Before = null,
                                        After = DateTime.Now.ToString("yyyy-MM-dd")
                                    };
                                }
                            }
                        }
                        else if (item.TargetTable == "WorkItemMobileHomeImprovementAddons")
                        {
                            workItemMobileImprovementId = ExtractValue(item.RowPKFilter, "MobileHomeId='", "'");
                            existingworkItemMobileImprovement = existingTaxItem.WorkItemMobileHomeImprovements.FirstOrDefault(wi => wi.Id == workItemMobileImprovementId);
                            if (existingworkItemMobileImprovement == null)
                            {
                                existingworkItemMobileImprovement = new WorkItemMobileHomeImprovement
                                {
                                    Id = workItemMobileImprovementId,
                                    Action = rowOperation,
                                    //Action = "Update",
                                    DynamicProperties = new ExpandoObject(),
                                    Addons = new List<WorkItemMobileHomeImprovementAddon>()
                                };
                                existingTaxItem.WorkItemMobileHomeImprovements.Add(existingworkItemMobileImprovement);
                                // add AppreasalYear for new building - Insert only
                                if (rowOperation == "Add")
                                {
                                    ((IDictionary<string, object>)existingworkItemMobileImprovement.DynamicProperties)["AppraisalDate"] = new BeforeAfter
                                    {
                                        Before = null,
                                        After = DateTime.Now.ToString("yyyy-MM-dd")
                                    };
                                }
                            }
                        }

                        var beforeValue = item.TargetFilter != null && item.TargetFilter.Contains("Before=")
                            ? ExtractValue(item.TargetFilter, "Before=", ",After")
                            : item.DataValue_old;
                        var afterValue = item.TargetFilter != null && item.TargetFilter.Contains("After=")
                            ? ExtractValue(item.TargetFilter, "After=", ",")
                            : item.DataValue;
                        if (beforeValue == "NULL") { beforeValue = item.DataValue_old; }
                        if (afterValue == "NULL") { afterValue = item.DataValue; }

                        if (item.TargetColumn.EndsWith("Id") && item.TargetFilter != null)
                        {
                            if (item.TargetFilter.Substring(0, item.TargetFilter.Length - 1) == item.TargetColumn.Substring(0, item.TargetColumn.Length - 2))
                            {
                                afterValue = Guid.NewGuid().ToString("D").ToUpper();
                            }
                        }

                        if (item.TargetColumn.Contains("Date"))
                        {
                            if (beforeValue != null && int.TryParse(beforeValue, out int Byear))
                            {
                                //int Byear = int.Parse(beforeValue);
                                DateTime BdateTime = new DateTime(Byear, 1, 1);
                                beforeValue = BdateTime.ToString("yyyy-MM-dd");
                            }
                            else
                            {
                                beforeValue = null;
                            }

                            // handle "Jul 18, 2024 15:29" date format for "ReappraisalDate" column
                            int Ayear;
                            DateTime afterDate;
                            string format = "MMM dd, yyyy HH:mm";
                            bool isValidFormat = DateTime.TryParseExact(afterValue, format, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out afterDate);

                            if (isValidFormat)
                            {
                                string formattedDate = afterDate.ToString("yyyy-MM-dd");
                                afterValue = formattedDate;
                                //Ayear = int.Parse(formattedDate.ToString());
                                //Console.WriteLine(formattedDate); // Output: 2024-07-18
                            }
                            else
                            {
                                if (rowOperationAddons == "Delete")
                                {
                                    afterValue = DateTime.Now.Year.ToString();
                                }
                                else
                                {
                                     Ayear = int.Parse(afterValue.ToString());

                                    DateTime AdateTime = new DateTime(Ayear, 1, 1);
                                    afterValue = AdateTime.ToString("yyyy-MM-dd");
                                }
                                //Console.WriteLine("The date is not in the expected format.");
                            }


                            //DateTime afterDate = DateTime.ParseExact(afterValue, "MMM dd, yyyy HH:mm", System.Globalization.CultureInfo.InvariantCulture);
                            //int Ayear = afterDate.Year;

                            //int Ayear = int.Parse(afterValue.ToString("yyyy-MM-dd"));

                            //DateTime AdateTime = new DateTime(Ayear, 1, 1);
                            //afterValue = AdateTime.ToString("yyyy-MM-dd");
                        }
                        if (apexAreas.Count != 0 && apexAreas != null &&  apexFlag == "0")
                        {
                            if (existingWorkItemImprovement.ApexAreas == null)
                            {
                                existingWorkItemImprovement.ApexAreas = new List<ApexArea>();
                            }
                            existingWorkItemImprovement.ApexAreas.AddRange(apexAreas);
                            //existingWorkItemImprovement.ApexAreas.AddRange(new List<ApexArea> { apexAreas[0] });
                            apexFlag = "1";
                        }
                            

                        if (item.TargetTable == "WorkItemImprovementAddons")
                        {   
                            //var addonId = ExtractValue(item.RowPKFilter, "DescriptionId='", "'");
                            var addonId = ExtractValue(item.RowPKFilter.ToLower(),  "id='","'");
                            if (item.RowOperation == "I")
                            {
                                addonId = ExtractValue(item.RowPKFilter.ToLower(), "~id='", "'");
                            }

                            var existingAddon = existingWorkItemImprovement.Addons.FirstOrDefault(a => a.Id == addonId);
                            if (existingAddon == null)
                            {
                                existingAddon = new WorkItemImprovementAddon
                                {
                                    Id = addonId,
                                    Action = rowOperationAddons,
                                    DynamicProperties = new ExpandoObject()
                                };
                                existingWorkItemImprovement.Addons.Add(existingAddon);
                            }
                            ((IDictionary<string, object>)existingAddon.DynamicProperties)[item.TargetColumn] = new BeforeAfter
                            {
                                Before = beforeValue,
                                After = afterValue
                            };
                        }
                        else if (item.TargetTable == "WorkItemMobileHomeImprovementAddons")
                        {
                            //var addonId = ExtractValue(item.RowPKFilter, "DescriptionId='", "'");
                            var addonId = ExtractValue(item.RowPKFilter.ToLower(), "id='", "'");
                            if (item.RowOperation == "I")
                            {
                                addonId = ExtractValue(item.RowPKFilter.ToLower(), "~id='", "'");
                            }

                            var existingAddon = existingworkItemMobileImprovement.Addons.FirstOrDefault(a => a.Id == addonId);
                            if (existingAddon == null)
                            {
                                existingAddon = new WorkItemMobileHomeImprovementAddon
                                {
                                    Id = addonId,
                                    Action = rowOperationAddons,
                                    DynamicProperties = new ExpandoObject()
                                };
                                existingworkItemMobileImprovement.Addons.Add(existingAddon);
                            }
                            ((IDictionary<string, object>)existingAddon.DynamicProperties)[item.TargetColumn] = new BeforeAfter
                            {
                                Before = beforeValue,
                                After = afterValue
                            };
                        }
                        else if (item.TargetTable == "WorkItemImprovements" && item.TargetColumn != "LTC_Code")
                        {
                            ((IDictionary<string, object>)existingWorkItemImprovement.DynamicProperties)[item.TargetColumn] = new BeforeAfter
                            {
                                Before = beforeValue,
                                After = afterValue
                            };
                            ((IDictionary<string, object>)existingWorkItemImprovement.DynamicProperties)["MappingParcelId"] = new BeforeAfter
                            {
                                Before = null,
                                After = MappingParcelId
                            };
                        }
                        else if (item.TargetTable == "WorkItemMobileHomeImprovements" && item.TargetColumn != "LTC_Code")
                        {
                            //if (item.TargetColumn == "WorkItemClassId")
                            //{ newTargetColum = "WorkItemMobileHomeClassId"; } else { newTargetColum = item.TargetColumn; }
                            
                            ((IDictionary<string, object>)existingworkItemMobileImprovement.DynamicProperties)[item.TargetColumn] = new BeforeAfter
                            {
                                Before = beforeValue,
                                After = afterValue
                            };
                            ((IDictionary<string, object>)existingworkItemMobileImprovement.DynamicProperties)["MappingParcelId"] = new BeforeAfter
                            {
                                Before = null,
                                After = MappingParcelId
                            };
                        }

                        if (item.TargetColumn == "LTC_Code")
                        {
                            ((IDictionary<string, object>)existingTaxItem.DynamicProperties)["TaxClassId"] = new BeforeAfter
                            {
                                Before = beforeValue,
                                After = afterValue
                            };
                        //    var taxClass = new TaxClassId
                        //    {
                        //        Before = beforeValue,
                        //        After = afterValue
                        //    };
                        //    existingTaxItem.TaxClassId.Add(taxClass);
                        }
                        if (newTaxitem == "1" && unitFlag =="0")
                        {
                            beforeValue = null;
                            afterValue = "1";
                            ((IDictionary<string, object>)existingTaxItem.DynamicProperties)["Units"] = new BeforeAfter
                            {
                                Before = beforeValue,
                                After = afterValue
                            };
                            //var unitNumber = new Unit
                            //{
                            //    Before = beforeValue,
                            //    After = afterValue
                            //};
                            //existingTaxItem.Units.Add(unitNumber);
                            unitFlag = "1";
                        }
                    }
                    //convertedData.TaxItems[].WorkItemImprovements
                    string outputJsonString = JsonConvert.SerializeObject(convertedData, Formatting.Indented);

                    //return convertedData;
                    return outputJsonString;
                }
                else { return null; }


            }

          
            public static byte[] ConvertImageToJpg(byte[] imageData)
            {
                // Create a memory stream from the image data
                using (MemoryStream imageStream = new MemoryStream(imageData))
                {
                    // Load the image from the memory stream
                    using (System.Drawing.Image image = System.Drawing.Image.FromStream(imageStream))
                    {
                        // Create a memory stream to hold the JPG data
                        using (MemoryStream jpgStream = new MemoryStream())
                        {
                            // Save the image as JPG to the memory stream
                            image.Save(jpgStream, ImageFormat.Jpeg);

                            // Return the JPG data from the memory stream
                            return jpgStream.ToArray();
                        }
                    }
                }
            }
  
            public static byte[] Resize2_640x480(byte[] byteImageIn)
            {
                byte[] currentByteImageArray = byteImageIn;
                double scale = 1f;

                MemoryStream inputMemoryStream = new MemoryStream(byteImageIn);
                System.Drawing.Image fullsizeImage = System.Drawing.Image.FromStream(inputMemoryStream);

                if (fullsizeImage.Width > 640)
                {
                    scale = 640.0f / fullsizeImage.Width;
                    if (480.0f / fullsizeImage.Height < scale)
                        scale = 480.0f / fullsizeImage.Height;

                    Bitmap fullSizeBitmap = new Bitmap(fullsizeImage, new Size((int)(fullsizeImage.Width * scale), (int)(fullsizeImage.Height * scale)));
                    MemoryStream resultStream = new MemoryStream();

                    fullSizeBitmap.Save(resultStream, fullsizeImage.RawFormat);

                    currentByteImageArray = resultStream.ToArray();
                    resultStream.Dispose();
                    resultStream.Close();
                }

                return currentByteImageArray;
            }

           
            public string ExtractValue(string source, string start, string end)
            {
                int startIndex = source.IndexOf(start, StringComparison.Ordinal);
                if (startIndex == -1)
                    return null;
                startIndex += start.Length;
                int endIndex = source.IndexOf(end, startIndex, StringComparison.Ordinal);
                if (endIndex == -1)
                    endIndex = source.Length;
                return source.Substring(startIndex, endIndex - startIndex).Trim();
            }


            public class ConvertedData
            {
                 public string UserId { get; internal set; }              
                public List<TaxItem> TaxItems { get; set; }

            }

            public class TaxItem
            {
                public string Id { get; set; }
                public string Action { get; set; }
                //public List<Unit> Units { get; set; }
                [JsonExtensionData]
                public IDictionary<string, object> DynamicProperties { get; set; }
                //public List<TaxClassId> TaxClassId { get; set; }
                public List<MappingParcel> MappingParcels { get; set; }
                public List<WorkItemImprovement> WorkItemImprovements { get; set; }
                public List<WorkItemMobileHomeImprovement> WorkItemMobileHomeImprovements { get; set; }
            }

            public class WorkItemImprovement
            {
                public string Id { get; set; }
                public string Action { get; set; }
                [JsonExtensionData]
                public IDictionary<string, object> DynamicProperties { get; set; }
                public List<ApexArea> ApexAreas { get; set; }
                public List<WorkItemImprovementAddon> Addons { get; set; }
            }
            public class WorkItemMobileHomeImprovement
            {
                public string Id { get; set; }
                public string Action { get; set; }
                [JsonExtensionData]
                public IDictionary<string, object> DynamicProperties { get; set; }
                public List<ApexArea> ApexAreas { get; set; }
                public List<WorkItemMobileHomeImprovementAddon> Addons { get; set; }
            }
            public class ApexArea
            {
                public string Code { get; set; }
                public string NetArea { get; set; }
            }
            public class WorkItemImprovementAddon
            {
                public string Id { get; set; }
                public string Action { get; set; }
                [JsonExtensionData]
                public IDictionary<string, object> DynamicProperties { get; set; }

            }
            public class WorkItemMobileHomeImprovementAddon
            {
                public string Id { get; set; }
                public string Action { get; set; }
                [JsonExtensionData]
                public IDictionary<string, object> DynamicProperties { get; set; }

            }
            public class MappingParcel
            {
                public string Action { get; set; }
                public string Id { get; set; }
            }
            public class Unit
            {
                public string Before { get; set; }
                public string After { get; set; }
            }
            public class TaxClassId
            {
                public string Before { get; set; }
                public string After { get; set; }
            }

        }
        private void LogUploadUpdatesV2(OriginalData requestUploadV2, string requestBody, string del, string dataType)
        {
            if (requestBody == null)
                return;
            try
            {
                // Check if the file exists
                if (!System.IO.File.Exists(logsFilePath + requestUploadV2.propertyID + ".txt"))
                {
                    // Create the file if it doesn't exist
                    using (StreamWriter sw = System.IO.File.CreateText(logsFilePath + requestUploadV2.propertyID + ".txt"))
                    {
                        // Append hashCode for entire property
                        sw.WriteLine(requestUploadV2.hashCode);
                        foreach (DataItem dataItem in requestUploadV2.data)
                        {
                            sw.WriteLine(dataItem.hashCode);
                        }
                       
                    }
                }
                else
                {
                    // Read existing hashcodes
                    var existingHashCodes = System.IO.File.ReadAllLines(logsFilePath + requestUploadV2.propertyID + ".txt").ToList();
                   
                    // Check if the property hashcode already exists
                    if (existingHashCodes.Contains(requestUploadV2.hashCode))
                    {
                        // remove haschcode if no update to CAMA
                        if (del == "1")
                        {
                            if (existingHashCodes.Remove(requestUploadV2.hashCode))
                            {
                                System.IO.File.WriteAllLines(logsFilePath + requestUploadV2.propertyID + ".txt", existingHashCodes);
                                requestUploadV2.statusID = 0;
                            }
                        }
                        else
                        {
                           requestUploadV2.statusID = 100;
                        }
                    }
                    else
                    {
                        // Append the new property hashcode 
                        using StreamWriter sw = System.IO.File.AppendText(logsFilePath + requestUploadV2.propertyID + ".txt");
                        sw.WriteLine(requestUploadV2.hashCode);
                    }
                   
                    // Append hashcode for each data item
                    if(dataType == "D" || dataType == "All")
                    {
                        foreach (DataItem dataItem in requestUploadV2.data)
                        {
                            // Check if the item hashcode already exists
                            if (existingHashCodes.Contains(dataItem.hashCode))
                            {
                                // remove haschcode if no update to CAMA
                                if (del == "1")
                                {
                                    if (existingHashCodes.Remove(dataItem.hashCode))
                                    {
                                        System.IO.File.WriteAllLines(logsFilePath + requestUploadV2.propertyID + ".txt", existingHashCodes);
                                        dataItem.statusID = 0;
                                    }
                                }
                                else
                                {
                                   dataItem.statusID = 100;
                                }
                            }
                            // Append the new item hashcode to the file
                            else
                            {
                                using StreamWriter sw = System.IO.File.AppendText(logsFilePath + requestUploadV2.propertyID + ".txt");
                                sw.WriteLine(dataItem.hashCode);
                            }
                        }
                    }


                    // Append hashcode for each images item
                    if (dataType == "M" || dataType == "All")
                    {
                        foreach (MediaItem mediaItem in requestUploadV2.media.Where(x => (x.IsSketch == "0")))
                        {
                            // Check if the item hashcode already exists
                            if (existingHashCodes.Contains(mediaItem.hashCode))
                            {
                                // remove haschcode if no update to CAMA
                                if (del == "1")
                                {
                                    if (existingHashCodes.Remove(mediaItem.hashCode))
                                    {
                                        System.IO.File.WriteAllLines(logsFilePath + requestUploadV2.propertyID + ".txt", existingHashCodes);
                                        mediaItem.statusID = 0;
                                    }
                                }
                                else
                                {
                                    mediaItem.statusID = 100;
                                }
                            }
                            // Append the new item hashcode to the file
                            else
                            {
                                using StreamWriter sw = System.IO.File.AppendText(logsFilePath + requestUploadV2.propertyID + ".txt");
                                sw.WriteLine(mediaItem.hashCode);
                            }

                        }
                    }
                    // Append hashcode for each sketch item
                    if (dataType == "S" || dataType == "All")
                    {
                        foreach (MediaItem mediaItem in requestUploadV2.media.Where(x => (x.IsSketch == "1")))
                        {
                            // Check if the item hashcode already exists
                            if (existingHashCodes.Contains(mediaItem.hashCode))
                            {
                                // remove haschcode if no update to CAMA
                                if (del == "1")
                                {
                                    if (existingHashCodes.Remove(mediaItem.hashCode))
                                    {
                                        System.IO.File.WriteAllLines(logsFilePath + requestUploadV2.propertyID + ".txt", existingHashCodes);
                                        mediaItem.statusID = 0;
                                    }
                                }
                                else
                                {
                                    mediaItem.statusID = 100;
                                }
                            }
                            // Append the new item hashcode to the file
                            else
                            {
                                using StreamWriter sw = System.IO.File.AppendText(logsFilePath + requestUploadV2.propertyID + ".txt");
                                sw.WriteLine(mediaItem.hashCode);
                            }

                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        private string ResizeImageBase64String(string imageDataBase64String)
        {
            string imageString = imageDataBase64String;
            string imageType = string.Empty;
            byte[] imageBlob = new byte[1];
            GetBlobAndType(imageString, ref imageBlob, ref imageType);

            imageBlob = Resize2_640x480(imageBlob);

            if (imageType == "image/png")
            {
                imageBlob = ConvertPngToJpg(imageBlob); // Convert to jpg as customCAMA only accepts jpg

            }

            imageString = "data:image/jpeg;base64," + System.Convert.ToBase64String(imageBlob);

            return imageString;
        }
        private static byte[] ConvertPngToJpg(byte[] pngByteArray)
        {
            byte[] returnValue = null;
            using (var inStream = new MemoryStream(pngByteArray))
            {
                using (var outStream = new MemoryStream())
                {
                    var imageStream = System.Drawing.Image.FromStream(inStream);
                    Bitmap bmp = new Bitmap(imageStream.Width, imageStream.Height);
                    using (var g = Graphics.FromImage(bmp))
                    {
                        g.Clear(Color.White);
                        g.DrawImageUnscaled(imageStream, 0, 0);
                    }

                    bmp.Save(outStream, ImageFormat.Jpeg);
                    returnValue = outStream.ToArray();
                }
            }

            return returnValue;
        }
        private string GetBlobAndType(string base64String, ref byte[] blob, ref string imageType)
        {
            imageType = "";

            string[] splitStr = base64String.Split(';');
            foreach (string i in splitStr)
            {
                if (i.IndexOf("data:") >= 0)
                {
                    imageType = i.Substring(i.IndexOf("data:") + 5, (i.Length - i.IndexOf("data:") - 5));
                }
                if (i.IndexOf("base64,") >= 0)
                {
                    string blobStr = i.Substring(i.IndexOf("base64,") + 7, (i.Length - i.IndexOf("base64,") - 7));
                    blob = System.Convert.FromBase64String(blobStr);
                }
            }

            return imageType;
        }
        public class ErrorResponse
        {
            public string Message { get; set; }
            public List<ErrorDetail> Errors { get; set; }
        }
        public class ErrorDetail
        {
            public string Message { get; set; }
            public string RecordType { get; set; }
            public string RecordId { get; set; }
            public string Action { get; set; }
            public List<string> MemberNames { get; set; }
            public object Value { get; set; }
        }
        public class ErrorDisplay
        {
            public string type1 { get; set; }
            public string type2 { get; set; }
            public string Message { get; set; }
        }

        [AcceptVerbs("OPTIONS")]
        public HttpResponseMessage Options()
        {
            var resp = new HttpResponseMessage(HttpStatusCode.OK);
            resp.Headers.Add("Access-Control-Allow-Methods", "GET,POST,PUT,PATCH,OPTIONS");

            return resp;
        }
        public string ExtractValue(string source, string start, string end)
        {
            int startIndex = source.IndexOf(start, StringComparison.Ordinal);
            if (startIndex == -1)
                return null;
            startIndex += start.Length;
            int endIndex = source.IndexOf(end, startIndex, StringComparison.Ordinal);
            if (endIndex == -1)
                endIndex = source.Length;
            return source.Substring(startIndex, endIndex - startIndex).Trim();
        }
        private dynamic GetSasUrlFromApi()
        {
            _client.DefaultRequestHeaders.Add("Authorization", apiKey);
            var response = _client.GetAsync(azureEndpoint).Result;

            if (response.IsSuccessStatusCode)
            {
                var content = response.Content.ReadAsAsync<dynamic>().Result;
                return new { Name = (string)content.Name, Url = (string)content.Url };
            }

            return null;
        }

    }

}
