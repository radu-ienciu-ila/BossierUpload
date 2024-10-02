using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace BossierUpload.Models
{
    public class MediaModel
    {



        public class ApexInfo
        {
            public double AverageWallHeight { get; set; }
            public double BaseArea { get; set; }
            public string Code { get; set; }
            public string Description { get; set; }
            public int Multiplier { get; set; }
            public string Name { get; set; }
            public double NetArea { get; set; }
            public int PageIndex { get; set; }
            public double Perimeter { get; set; }
            public int Sign { get; set; }
            public object SubtractedAreaIds { get; set; }
            public int SubtractedFromAreaId { get; set; }
            public List<List<string>> Tags { get; set; }
            public int UniqueId { get; set; }
            public double WallArea { get; set; }
        }

        public class ApexData
        {
            public List<ApexInfo> Sketches { get; set; }
        }
        public class MediaItem
        {
            public int? insertedID { get; set; }
            public int statusID { get; set; }
            public string hashCode { get; set; }
            public string? TargetTable { get; set; }
            public string? TargetColumn { get; set; }
            public string? TargetColumnType { get; set; }
            public string DataValue { get; set; }
            public object? DataValue_old { get; set; }
            public object? TargetFilter { get; set; }
            public string? RowPKFilter { get; set; }
            public string RowOperation { get; set; }
            public string ItemOperation { get; set; }
            public string UpdateType { get; set; }
            public string ModifiedBy { get; set; }
            public DateTime ModifiedDate { get; set; }
            public string DescType { get; set; }
            public string DescString { get; set; }
            public string DescNote { get; set; }
            public string ImageData { get; set; }
            public string IsSketch { get; set; }
            public string url { get; set; }
            public MediaItem()
            {
                insertedID = null;
                statusID = 0;
                hashCode = "";

            }
            public string Get8CharacterMD5Hash()
            {
                string rtnHash = "";

                string val = "";
                if (TargetTable != null && TargetTable != "")
                    val += TargetTable;
                if (TargetColumn != null && TargetColumn != "")
                    val += TargetColumn;
                if (TargetColumnType != null && TargetColumnType != "")
                    val += TargetColumnType;
                if (DataValue != null && DataValue != "")
                    val += DataValue;
                if (DataValue_old != null && DataValue_old != "")
                    val += DataValue_old;
                if (TargetFilter != null && TargetFilter != "")
                    val += TargetFilter;
                if (RowPKFilter != null && RowPKFilter != "")
                    val += RowPKFilter;
                if (RowOperation != null && RowOperation != "")
                    val += RowOperation;
                if (ItemOperation != null && ItemOperation != "")
                    val += ItemOperation;
                if (UpdateType != null && UpdateType != "")
                    val += UpdateType;

                // 5 Extra for media
                if (DescType != null && DescType != "")
                    val += DescType;
                if (DescString != null && DescString != "")
                    val += DescString;
                if (DescNote != null && DescNote != "")
                    val += DescNote;
                if (ImageData != null && ImageData != "")
                    val += ImageData;
                if (IsSketch != null && IsSketch != "")
                    val += IsSketch;

                using (var md5 = MD5.Create())
                {
                    Byte[] encodedBytes = md5.ComputeHash(ASCIIEncoding.Default.GetBytes(val));
                    rtnHash = BitConverter.ToString(encodedBytes, 0, 8).Replace("-", "");
                }
                return rtnHash;

            }
        }
        public class InputJson
        {
            public string propertyID { get; set; }
            public string userName { get; set; }
            public string userExternalID { get; set; }
            public List<object> data { get; set; }
            public List<MediaItem> media { get; set; }
        }

        public class MetaDataValue
        {
            public object Before { get; set; }
            public string After { get; set; }
        }

        public class MetaData
        {
            public string Name { get; set; }
            public MetaDataValue Value { get; set; }
        }

        public class ImageData
        {
            public string Id { get; set; }
            public string Action { get; set; }
            public string Name { get; set; }
            public string ContentType { get; set; }
            public string SizeInBytes { get; set; }
            public string LocalFileName { get; set; }
            public string SortOrder { get; set; }
            public List<MetaData> MetaData { get; set; }
        }

        public class AttachmentTaxItem
        {
            public string Id { get; set; }
            public List<AttachmentData> TaxItemAttachments { get; set; } = new List<AttachmentData>();
        }
        public class AttachmentData
        {
            public string Id { get; set; }
            public string Action { get; set; }
            public string? Name { get; set; }
            public string? ContentType { get; set; }
            public string? SizeInBytes { get; set; }
            public string? AttachmentTypeDescription { get; set; }
            public string? LocalFileName { get; set; }
        }

        public class AttachmentDataDelete
        {
            public string Id { get; set; }
            public string Action { get; set; }
        }

        public class OutputJson
        {
            public string UserId { get; set; }
            public List<ImageData> Images { get; set; }
        }

        public class SkectchOutputJson
        {
            public string UserId { get; set; }
            public List<AttachmentTaxItem> TaxItems { get; set; } = new List<AttachmentTaxItem>();
        }

    }
}
