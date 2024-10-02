using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.Drawing;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Net.Http;
using System.Net;
using System.Text;
using System.Web;
using static BossierUpload.Models.DataModel;
using static BossierUpload.Models.MediaModel;

namespace BossierUpload
{
    public class Class1
    {
        public class Converter

        {
            public class SketchConverter
            {
                private readonly HttpClient _clientMediaGet = new HttpClient();
                private readonly HttpClient _clientMediaPut = new HttpClient();
                private object AssessmentID;

                //private readonly byte[] imageBytes;

                public string ConvertSketchToNewStructureAsync(OriginalData requestUpload, string apiKey, string azureEndpoint)
                {

                    if (requestUpload.media.Length > 0)
                    {
                        string userId = "955612a3-05c9-4925-a42a-c141a7ca3f18";
                        var SketchConverterData = new SkectchOutputJson
                        {
                            UserId = userId,
                            TaxItems = new List<AttachmentTaxItem>()
                        };

                        //AssessmentID = requestUpload.media.

                        // Map input to output structure

                        //OutputJson outputObj = new OutputJson
                        //{
                        //    UserId = userId,
                        //    Images = new List<Image>()
                        //};

                        foreach (var item in requestUpload.media.Where(x => (x.IsSketch == "1")).ToArray())
                        {
                            //AssessmentID = Converter.ExtractValue("yyyy", "assessmentid='", "'");
                            //var taxItemId = ExtractValue(item.RowPKFilter.ToLower(), "taxitemid='", "'");
                            string base64Data = item.ImageData.ToString();
                            string base64EncodedData = base64Data.Replace("data:application/ax7;base64,", "");
                            // Decode the base64 string
                            byte[] decodedBytes = Convert.FromBase64String(base64EncodedData);

                            //string fileContent = File.ReadAllText(base64EncodedData);

                            string filePath = "C:\\Users\\radu.ienciu\\source\\repos\\BossierUpload\\BossierUpload\\decoded_ax7.bin";
                            File.WriteAllBytes(filePath, decodedBytes);
                            StringBuilder result = new StringBuilder();
                            int bytesPerLine = 64;

                            for (int i = 0; i < decodedBytes.Length; i += bytesPerLine)
                            {
                                // Print the hexadecimal values
                                for (int j = 0; j < bytesPerLine; j++)
                                {
                                    if (i + j < decodedBytes.Length)
                                    {
                                        result.AppendFormat("{0:X2} ", decodedBytes[i + j]);
                                    }
                                    else
                                    {
                                        result.Append("   ");
                                    }
                                }

                                result.Append(" | ");

                                // Print ASCII characters
                                for (int j = 0; j < bytesPerLine; j++)
                                {
                                    if (i + j < decodedBytes.Length)
                                    {
                                        byte b = decodedBytes[i + j];
                                        char c = (b >= 32 && b <= 126) ? (char)b : '.';
                                        result.Append(c);
                                    }
                                    else
                                    {
                                        result.Append(' ');
                                    }
                                }
                                result.AppendLine();
                            }

                            return result.ToString();


                            //List<Sketch> sketches = new List<Sketch>();


                            using (MemoryStream ms = new MemoryStream(decodedBytes))
                            using (BinaryReader reader = new BinaryReader(ms))
                            {
                                try
                                {
                                    while (reader.BaseStream.Position != reader.BaseStream.Length)
                                    {

                                        int someInteger = reader.ReadInt32();

                                        // Example: Read a double from the file
                                        double someDouble = reader.ReadDouble();

                                        byte[] codeBytes = reader.ReadBytes(10); // Adjust length as necessary
                                        string code = Encoding.ASCII.GetString(codeBytes).TrimEnd('\0');

                                        byte[] netAreaBytes = reader.ReadBytes(6);
                                        string netArea = Encoding.ASCII.GetString(netAreaBytes).TrimEnd('\0');

                                        //double netArea = reader.ReadDouble();

                                        //sketches.Add(new Sketch { Code = code, NetArea = netArea });
                                    }
                                }
                                catch (Exception e)
                                {
                                    Console.WriteLine($"Failed to parse data: {e.Message}");
                                }
                            }

                            string jsonData = Encoding.UTF8.GetString(decodedBytes);
                            // Deserialize the JSON data
                            //SketchData sketchData = JsonConvert.DeserializeObject<SketchData>(jsonData);
                            // Extract and display the Code and NetArea values
                            //foreach (var sketch in sketchData.Sketches)
                            //{
                            //    Console.WriteLine($"Code: {sketch.Code}, NetArea: {sketch.NetArea}");
                            //}

                        }


                        //foreach (var item in requestUpload.media.Where(x => (x.IsSketch == "0")).ToArray())
                        //{
                        //    string Name = string.Empty;
                        //    string Url = string.Empty;




                        //    //_clientMedia = new HttpClient();
                        //    _clientMediaGet.DefaultRequestHeaders.Add("Authorization", apiKey);
                        //    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                        //    var response = _clientMediaGet.GetAsync(azureEndpoint).Result;

                        //    if (response.IsSuccessStatusCode)
                        //    {
                        //        var content = response.Content.ReadAsAsync<dynamic>().Result;
                        //        //return new { Name = (string)content.Name, Url = (string)content.Url };
                        //        Name = (string)content.Name;
                        //        Url = (string)content.Url;
                        //    }

                        //    // Get the image data


                        //    //try
                        //    //{

                        //    const string base64Prefix = "data:image/jpeg;base64,";
                        //    string base64String = item.ImageData.StartsWith(base64Prefix)
                        //        ? item.ImageData.Substring(base64Prefix.Length)
                        //        : item.ImageData;


                        //    // Convert the Base64 string to a byte array
                        //    byte[] imageDataBytes = System.Convert.FromBase64String(base64String);

                        //    byte[] imageBytes = ConvertPngToJpg(imageDataBytes);

                        //    var fileContent = new ByteArrayContent(imageBytes);

                        //    // Use HttpClient to upload the file to the SAS URL
                        //    _clientMediaPut.DefaultRequestHeaders.Add("x-ms-blob-type", "BlockBlob");
                        //    fileContent.Headers.ContentType = new MediaTypeHeaderValue("image/jpeg");
                        //    ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;



                        //    var putResponse = _clientMediaPut.PutAsync(Url, fileContent).Result;
                        //    //var putContenP = putResponse.Content.ReadAsAsync<dynamic>().Result;

                        //    // Build image file name
                        //    string Filename;
                        //    Filename = string.Concat("Media_" + requestUpload.propertyID.ToString() + "_" + item.DataValue.ToString() + ".jpg");

                        //    long sizeInBytes = imageBytes.LongLength;

                        //    var imageData = new ImageData
                        //    {
                        //        Id = Guid.NewGuid().ToString("D").ToUpper(),
                        //        Action = "Add",
                        //        Name = Name,
                        //        ContentType = "image/jpeg",
                        //        SizeInBytes = sizeInBytes.ToString(),
                        //        LocalFileName = Filename,
                        //        SortOrder = "null",
                        //        MetaData = new List<MetaData>
                        //    {
                        //        new MetaData
                        //    {
                        //    Name = "Image Tag",
                        //    Value = new MetaDataValue { Before = null, After = "Primary" }
                        //    },
                        //        new MetaData
                        //        {
                        //        Name = "Image Type",
                        //        Value = new MetaDataValue { Before = null, After = "Building" }
                        //        }
                        //    }
                        //    };

                        //    mediaConverterData.Images.Add(imageData);
                        //}
                        // Serialize output object to JSON
                        string outputJsonString = JsonConvert.SerializeObject(SketchConverterData, Formatting.Indented);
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

            }

            public class MediaConverter
            {
                private readonly HttpClient _clientMediaGet = new HttpClient();
                private readonly HttpClient _clientMediaPut = new HttpClient();
                //private readonly byte[] imageBytes;

                public string ConvertMediaToNewStructureAsync(OriginalData requestUpload, string apiKey, string azureEndpoint)
                {

                    if (requestUpload.media.Length > 0)
                    {
                        string userId = "955612a3-05c9-4925-a42a-c141a7ca3f18";
                        var mediaConverterData = new OutputJson
                        {
                            UserId = userId,
                            Images = new List<ImageData>()
                        };



                        // Map input to output structure

                        //OutputJson outputObj = new OutputJson
                        //{
                        //    UserId = userId,
                        //    Images = new List<Image>()
                        //};

                        //foreach (var item in requestUpload.media.Where(x => (x.IsSketch == "1")).ToArray())
                        //{
                        //    string base64Data = item.ImageData.ToString();
                        //    string base64EncodedData = base64Data.Replace("data:application/ax7;base64,", "");
                        //    // Decode the base64 string
                        //    byte[] decodedBytes = Convert.FromBase64String(base64EncodedData);

                        //    //string fileContent = File.ReadAllText(base64EncodedData);

                        //    string filePath = "C:\\Users\\radu.ienciu\\source\\repos\\BossierUpload\\BossierUpload\\decoded_ax7.bin";
                        //    File.WriteAllBytes(filePath, decodedBytes);
                        //    StringBuilder result = new StringBuilder();
                        //    int bytesPerLine = 64;

                        //    for (int i = 0; i < decodedBytes.Length; i += bytesPerLine)
                        //    {
                        //        // Print the hexadecimal values
                        //        for (int j = 0; j < bytesPerLine; j++)
                        //        {
                        //            if (i + j < decodedBytes.Length)
                        //            {
                        //                result.AppendFormat("{0:X2} ", decodedBytes[i + j]);
                        //            }
                        //            else
                        //            {
                        //                result.Append("   ");
                        //            }
                        //        }

                        //        result.Append(" | ");

                        //        // Print ASCII characters
                        //        for (int j = 0; j < bytesPerLine; j++)
                        //        {
                        //            if (i + j < decodedBytes.Length)
                        //            {
                        //                byte b = decodedBytes[i + j];
                        //                char c = (b >= 32 && b <= 126) ? (char)b : '.';
                        //                result.Append(c);
                        //            }
                        //            else
                        //            {
                        //                result.Append(' ');
                        //            }
                        //        }
                        //        result.AppendLine();
                        //    }

                        //    return result.ToString();


                        //    List<Sketch> sketches = new List<Sketch>();


                        //    using (MemoryStream ms = new MemoryStream(decodedBytes))
                        //    using (BinaryReader reader = new BinaryReader(ms))
                        //    {
                        //        try
                        //        {
                        //            while (reader.BaseStream.Position != reader.BaseStream.Length)
                        //            {

                        //                int someInteger = reader.ReadInt32();

                        //                // Example: Read a double from the file
                        //                double someDouble = reader.ReadDouble();

                        //                byte[] codeBytes = reader.ReadBytes(10); // Adjust length as necessary
                        //                string code = Encoding.ASCII.GetString(codeBytes).TrimEnd('\0');

                        //                byte[] netAreaBytes = reader.ReadBytes(6);
                        //                string netArea = Encoding.ASCII.GetString(netAreaBytes).TrimEnd('\0');

                        //                //double netArea = reader.ReadDouble();

                        //                sketches.Add(new Sketch { Code = code, NetArea = netArea });
                        //            }
                        //        }
                        //        catch (Exception e)
                        //        {
                        //            Console.WriteLine($"Failed to parse data: {e.Message}");
                        //        }
                        //    }

                        //    string jsonData = Encoding.UTF8.GetString(decodedBytes);
                        //    // Deserialize the JSON data
                        //    SketchData sketchData = JsonConvert.DeserializeObject<SketchData>(jsonData);
                        //    // Extract and display the Code and NetArea values
                        //    foreach (var sketch in sketchData.Sketches)
                        //    {
                        //        Console.WriteLine($"Code: {sketch.Code}, NetArea: {sketch.NetArea}");
                        //    }

                        //}


                        foreach (var item in requestUpload.media.Where(x => (x.IsSketch == "0")).ToArray())
                        {
                            string Name = string.Empty;
                            string Url = string.Empty;




                            //_clientMedia = new HttpClient();
                            _clientMediaGet.DefaultRequestHeaders.Add("Authorization", apiKey);
                            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
                            var response = _clientMediaGet.GetAsync(azureEndpoint).Result;

                            if (response.IsSuccessStatusCode)
                            {
                                var content = response.Content.ReadAsAsync<dynamic>().Result;
                                //return new { Name = (string)content.Name, Url = (string)content.Url };
                                Name = (string)content.Name;
                                Url = (string)content.Url;
                            }

                            // Get the image data


                            //try
                            //{

                            const string base64Prefix = "data:image/jpeg;base64,";
                            string base64String = item.ImageData.StartsWith(base64Prefix)
                                ? item.ImageData.Substring(base64Prefix.Length)
                                : item.ImageData;


                            // Convert the Base64 string to a byte array
                            byte[] imageDataBytes = System.Convert.FromBase64String(base64String);

                            byte[] imageBytes = ConvertPngToJpg(imageDataBytes);

                            var fileContent = new ByteArrayContent(imageBytes);

                            // Use HttpClient to upload the file to the SAS URL
                            _clientMediaPut.DefaultRequestHeaders.Add("x-ms-blob-type", "BlockBlob");
                            fileContent.Headers.ContentType = new MediaTypeHeaderValue("image/jpeg");
                            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;



                            var putResponse = _clientMediaPut.PutAsync(Url, fileContent).Result;
                            //var putContenP = putResponse.Content.ReadAsAsync<dynamic>().Result;

                            // Build image file name
                            string Filename;
                            Filename = string.Concat("Media_" + requestUpload.propertyID.ToString() + "_" + item.DataValue.ToString() + ".jpg");

                            long sizeInBytes = imageBytes.LongLength;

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
                            Value = new MetaDataValue { Before = null, After = "Primary" }
                            },
                                new MetaData
                                {
                                Name = "Image Type",
                                Value = new MetaDataValue { Before = null, After = "Building" }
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

            }

            //public ConvertedData ConvertDataToNewStructure(OriginalData originalData)
            public string ConvertDataToNewStructure(OriginalData originalData)
            {
                if (originalData.data.Length > 0)
                {
                    string userId = "955612a3-05c9-4925-a42a-c141a7ca3f18";

                    var convertedData = new ConvertedData
                    {
                        UserId = userId,
                        TaxItems = new List<TaxItem>()
                    };

                    foreach (var item in originalData.data.Where(x => (x.TargetColumn != "Id")).ToArray())
                    {
                        var taxItemId = ExtractValue(item.RowPKFilter.ToLower(), "taxitemid='", "'");
                        var caid = ExtractValue(item.RowPKFilter.ToLower(), "and caid=", "~");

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
                        //var existingTaxItem = convertedData.TaxItems.FirstOrDefault(ti => ti.Id == taxItemId && ti.Action == rowOperation);
                        var existingTaxItem = convertedData.TaxItems.FirstOrDefault(ti => ti.Id == taxItemId && ti.Action == "Update");
                        if (existingTaxItem == null)
                        {
                            existingTaxItem = new TaxItem
                            {
                                Id = taxItemId,
                                //Action = rowOperation,
                                Action = "Update",
                                MappingParcels = new List<MappingParcel>(),
                                WorkItemImprovements = new List<WorkItemImprovement>()
                            };

                            convertedData.TaxItems.Add(existingTaxItem);
                        }
                        var MappingParcelId = ExtractValue(item.RowPKFilter, "ParcelId='", "'");
                        var existingMappingParcel = existingTaxItem.MappingParcels.FirstOrDefault(wi => wi.Id == MappingParcelId);
                        if (existingMappingParcel == null)
                        {
                            //if(rowOperation == "Update")
                            //{
                            //    existingMappingParcel = new MappingParcel
                            //    {
                            //        Action = "Delete",
                            //        Id = MappingParcelId,
                            //    };
                            //    existingTaxItem.MappingParcels.Add(existingMappingParcel);
                            //}

                            existingMappingParcel = new MappingParcel
                            {
                                Action = "Add",
                                Id = MappingParcelId,
                            };

                            existingTaxItem.MappingParcels.Add(existingMappingParcel);
                        }
                        var workItemImprovementId = ExtractValue(item.RowPKFilter, "Id='", "'");
                        if (item.TargetTable == "WorkItemImprovementAddons")
                        {
                            workItemImprovementId = ExtractValue(item.RowPKFilter, "ImprovementId='", "'");
                        }

                        // Get workItemImprovementId based on Action Type - RowPkFilter differs from Update to Insert ...
                        //switch (rowOperation)
                        //{
                        //    case "Update":
                        //        workItemImprovementId = ExtractValue(item.RowPKFilter, "Id='", "'");
                        //        break;
                        //    case "Add":
                        //        workItemImprovementId = ExtractValue(item.RowPKFilter, "~Id='", "'");
                        //        break;
                        //    //case "D":
                        //    //    rowOperation = "Delete";
                        //    //    break;
                        //    //default:
                        //    //    rowOperation = "Update";
                        //    //    break;
                        //}
                        //var workItemImprovementId = ExtractValue(item.RowPKFilter, "Id='", "'");



                        var existingWorkItemImprovement = existingTaxItem.WorkItemImprovements.FirstOrDefault(wi => wi.Id == workItemImprovementId);
                        //var existingWorkItemImprovement = existingTaxItem.WorkItemImprovements.FirstOrDefault(wi => wi.Id == "Update");
                        if (existingWorkItemImprovement == null)
                        {
                            existingWorkItemImprovement = new WorkItemImprovement
                            {
                                Id = workItemImprovementId,
                                //Action = rowOperation,
                                Action = "Update",
                                DynamicProperties = new ExpandoObject(),
                                Addons = new List<WorkItemImprovementAddon>()
                            };
                            existingTaxItem.WorkItemImprovements.Add(existingWorkItemImprovement);
                        }

                        var beforeValue = item.TargetFilter != null && item.TargetFilter.Contains("Before=")
                            ? ExtractValue(item.TargetFilter, "Before=", ",After")
                            : item.DataValue_old;
                        var afterValue = item.TargetFilter != null && item.TargetFilter.Contains("After=")
                            ? ExtractValue(item.TargetFilter, "After=", ",")
                            : item.DataValue;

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
                                beforeValue = BdateTime.ToString("yyyy-MM-dd HH:mm:ss.fffffff");
                            }
                            else
                            {
                                beforeValue = null;
                            }
                            int Ayear = int.Parse(afterValue);
                            DateTime AdateTime = new DateTime(Ayear, 1, 1);
                            afterValue = AdateTime.ToString("yyyy-MM-dd HH:mm:ss.fffffff");
                        }
                        if (item.TargetTable == "WorkItemImprovementAddons")
                        {
                            //var addonId = ExtractValue(item.RowPKFilter, "DescriptionId='", "'");
                            var addonId = ExtractValue(item.RowPKFilter.ToLower(), "id='", "'");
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
                                    Action = rowOperation,
                                    DynamicProperties = new ExpandoObject()
                                };
                                existingWorkItemImprovement.Addons.Add(existingAddon);
                            }

                            beforeValue = item.TargetFilter != null && item.TargetFilter.Contains("Before=")
                               ? ExtractValue(item.TargetFilter, "Before=", ",After")
                               : item.DataValue_old;
                            afterValue = item.TargetFilter != null && item.TargetFilter.Contains("After=")
                               ? ExtractValue(item.TargetFilter, "After=", "'")
                               : item.DataValue;

                            // for cases when lookup table don't have GUID. (ex. addons Gradeid)
                            if (beforeValue == "NULL") { beforeValue = item.DataValue_old; }
                            if (afterValue == "NULL") { afterValue = item.DataValue; }


                            ((IDictionary<string, object>)existingAddon.DynamicProperties)[item.TargetColumn] = new BeforeAfter
                            {
                                Before = beforeValue,
                                After = afterValue
                            };
                        }
                        else
                        {
                            beforeValue = item.TargetFilter != null && item.TargetFilter.Contains("Before=")
                               ? ExtractValue(item.TargetFilter, "Before=", ",After")
                               : item.DataValue_old;
                            afterValue = item.TargetFilter != null && item.TargetFilter.Contains("After=")
                               ? ExtractValue(item.TargetFilter, "After=", "'")
                               : item.DataValue;

                            ((IDictionary<string, object>)existingWorkItemImprovement.DynamicProperties)[item.TargetColumn] = new BeforeAfter
                            {
                                Before = beforeValue,
                                After = afterValue
                            };
                        }
                        //((IDictionary<string, object>)existingWorkItemImprovement.DynamicProperties)[item.TargetColumn] = new BeforeAfter
                        //{
                        //    Before = beforeValue,
                        //    After = afterValue
                        //};
                    }
                    string outputJsonString = JsonConvert.SerializeObject(convertedData, Formatting.Indented);

                    //return convertedData;
                    return outputJsonString;
                }
                else { return null; }


            }


            //public class MediaConverter
            //{
            //     private readonly HttpClient _clientMediaGet = new HttpClient();
            //     private readonly HttpClient _clientMediaPut = new HttpClient();
            //    //private readonly byte[] imageBytes;

            //    public string ConvertMediaToNewStructureAsync(OriginalData requestUpload, string apiKey, string azureEndpoint)
            //    {

            //        if (requestUpload.media.Count > 0)
            //        {
            //            string userId = "955612a3-05c9-4925-a42a-c141a7ca3f18";
            //            var mediaConverterData = new OutputJson
            //            {
            //                UserId = userId,
            //                Images = new List<ImageData>()
            //            };



            //            // Map input to output structure

            //            //OutputJson outputObj = new OutputJson
            //            //{
            //            //    UserId = userId,
            //            //    Images = new List<Image>()
            //            //};

            //            //foreach (var item in requestUpload.media.Where(x => (x.IsSketch == "1")).ToArray())
            //            //{
            //            //    string base64Data = item.ImageData.ToString();
            //            //    string base64EncodedData = base64Data.Replace("data:application/ax7;base64,", "");
            //            //    // Decode the base64 string
            //            //    byte[] decodedBytes = Convert.FromBase64String(base64EncodedData);

            //            //    //string fileContent = File.ReadAllText(base64EncodedData);

            //            //    string filePath = "C:\\Users\\radu.ienciu\\source\\repos\\BossierUpload\\BossierUpload\\decoded_ax7.bin";
            //            //    File.WriteAllBytes(filePath, decodedBytes);
            //            //    StringBuilder result = new StringBuilder();
            //            //    int bytesPerLine = 64;

            //            //    for (int i = 0; i < decodedBytes.Length; i += bytesPerLine)
            //            //    {
            //            //        // Print the hexadecimal values
            //            //        for (int j = 0; j < bytesPerLine; j++)
            //            //        {
            //            //            if (i + j < decodedBytes.Length)
            //            //            {
            //            //                result.AppendFormat("{0:X2} ", decodedBytes[i + j]);
            //            //            }
            //            //            else
            //            //            {
            //            //                result.Append("   ");
            //            //            }
            //            //        }

            //            //        result.Append(" | ");

            //            //        // Print ASCII characters
            //            //        for (int j = 0; j < bytesPerLine; j++)
            //            //        {
            //            //            if (i + j < decodedBytes.Length)
            //            //            {
            //            //                byte b = decodedBytes[i + j];
            //            //                char c = (b >= 32 && b <= 126) ? (char)b : '.';
            //            //                result.Append(c);
            //            //            }
            //            //            else
            //            //            {
            //            //                result.Append(' ');
            //            //            }
            //            //        }
            //            //        result.AppendLine();
            //            //    }

            //            //    return result.ToString();


            //            //    List<Sketch> sketches = new List<Sketch>();


            //            //    using (MemoryStream ms = new MemoryStream(decodedBytes))
            //            //    using (BinaryReader reader = new BinaryReader(ms))
            //            //    {
            //            //        try
            //            //        {
            //            //            while (reader.BaseStream.Position != reader.BaseStream.Length)
            //            //            {

            //            //                int someInteger = reader.ReadInt32();

            //            //                // Example: Read a double from the file
            //            //                double someDouble = reader.ReadDouble();

            //            //                byte[] codeBytes = reader.ReadBytes(10); // Adjust length as necessary
            //            //                string code = Encoding.ASCII.GetString(codeBytes).TrimEnd('\0');

            //            //                byte[] netAreaBytes = reader.ReadBytes(6);
            //            //                string netArea = Encoding.ASCII.GetString(netAreaBytes).TrimEnd('\0');

            //            //                //double netArea = reader.ReadDouble();

            //            //                sketches.Add(new Sketch { Code = code, NetArea = netArea });
            //            //            }
            //            //        }
            //            //        catch (Exception e)
            //            //        {
            //            //            Console.WriteLine($"Failed to parse data: {e.Message}");
            //            //        }
            //            //    }

            //            //    string jsonData = Encoding.UTF8.GetString(decodedBytes);
            //            //    // Deserialize the JSON data
            //            //    SketchData sketchData = JsonConvert.DeserializeObject<SketchData>(jsonData);
            //            //    // Extract and display the Code and NetArea values
            //            //    foreach (var sketch in sketchData.Sketches)
            //            //    {
            //            //        Console.WriteLine($"Code: {sketch.Code}, NetArea: {sketch.NetArea}");
            //            //    }

            //            //}


            //            foreach (var item in requestUpload.media.Where(x => (x.IsSketch == "0")).ToArray())
            //            {
            //                string Name = string.Empty;
            //                string Url = string.Empty;




            //                //_clientMedia = new HttpClient();
            //                _clientMediaGet.DefaultRequestHeaders.Add("Authorization", apiKey);
            //                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
            //                var response = _clientMediaGet.GetAsync(azureEndpoint).Result;

            //                if (response.IsSuccessStatusCode)
            //                {
            //                    var content = response.Content.ReadAsAsync<dynamic>().Result;
            //                    //return new { Name = (string)content.Name, Url = (string)content.Url };
            //                    Name = (string)content.Name;
            //                    Url = (string)content.Url;
            //                }

            //                // Get the image data


            //                //try
            //                //{

            //                const string base64Prefix = "data:image/jpeg;base64,";
            //                string base64String = item.ImageData.StartsWith(base64Prefix)
            //                    ? item.ImageData.Substring(base64Prefix.Length)
            //                    : item.ImageData;


            //                // Convert the Base64 string to a byte array
            //                byte[] imageDataBytes = System.Convert.FromBase64String(base64String);

            //                byte[] imageBytes = ConvertPngToJpg(imageDataBytes);

            //                var fileContent = new ByteArrayContent(imageBytes);

            //                // Use HttpClient to upload the file to the SAS URL
            //                _clientMediaPut.DefaultRequestHeaders.Add("x-ms-blob-type", "BlockBlob");
            //                fileContent.Headers.ContentType = new MediaTypeHeaderValue("image/jpeg");
            //                ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;



            //                var putResponse = _clientMediaPut.PutAsync(Url, fileContent).Result;
            //                //var putContenP = putResponse.Content.ReadAsAsync<dynamic>().Result;

            //                // Build image file name
            //                string Filename;
            //                Filename = string.Concat("Media_" + requestUpload.propertyID.ToString() + "_" + item.DataValue.ToString() + ".jpg");

            //                long sizeInBytes = imageBytes.LongLength;

            //                var imageData = new ImageData
            //                {
            //                    Id = Guid.NewGuid().ToString("D").ToUpper(),
            //                    Action = "Add",
            //                    Name = Name,
            //                    ContentType = "image/jpeg",
            //                    SizeInBytes = sizeInBytes.ToString(),
            //                    LocalFileName = Filename,
            //                    SortOrder = "null",
            //                    MetaData = new List<MetaData>
            //                {
            //                    new MetaData
            //                {
            //                Name = "Image Tag",
            //                Value = new MetaDataValue { Before = null, After = "Primary" }
            //                },
            //                    new MetaData
            //                    {
            //                    Name = "Image Type",
            //                    Value = new MetaDataValue { Before = null, After = "Building" }
            //                    }
            //                }
            //                };

            //                mediaConverterData.Images.Add(imageData);
            //            }
            //            // Serialize output object to JSON
            //            string outputJsonString = JsonConvert.SerializeObject(mediaConverterData, Formatting.Indented);
            //            //return mediaConverterData;
            //            return outputJsonString;

            //        }
            //        else { return null; }
            //    }
            //    static long GetImageSizeInBytes(System.Drawing.Image image)
            //    {
            //        using (MemoryStream ms = new MemoryStream())
            //        {
            //            // Save the image to the memory stream in its original format
            //            image.Save(ms, image.RawFormat);

            //            // Return the length of the memory stream which is the size in bytes
            //            return ms.Length;
            //        }
            //    }

            //}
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
                public List<MappingParcel> MappingParcels { get; set; }
                public List<WorkItemImprovement> WorkItemImprovements { get; set; }
            }

            public class WorkItemImprovement
            {
                public string Id { get; set; }
                public string Action { get; set; }
                [JsonExtensionData]
                public IDictionary<string, object> DynamicProperties { get; set; }
                public List<WorkItemImprovementAddon> Addons { get; set; }
            }

            public class WorkItemImprovementAddon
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



        }
    }

}