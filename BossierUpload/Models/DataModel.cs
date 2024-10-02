using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;
using static BossierUpload.Models.MediaModel;

namespace BossierUpload.Models
{
    public class DataModel
    {
        public class ConvertedData
        {
            public string UserId { get; set; }
            public List<TaxItem> TaxItems { get; set; }
        }

        public class TaxItem
        {
            public string Id { get; set; }
            public string Action { get; set; }
            public List<WorkItemImprovement> WorkItemImprovements { get; set; }
            public List<WorkItemMobileHomeImprovement> WorkItemMobileHomeImprovements { get; set; }
        }

        public class WorkItemImprovement
        {
            public string Id { get; set; }
            public string Action { get; set; }
            public Dictionary<string, BeforeAfter> DynamicProperties { get; set; } = new Dictionary<string, BeforeAfter>();
        }

        public class WorkItemMobileHomeImprovement
        {
            public string Id { get; set; }
            public string Action { get; set; }
            public Dictionary<string, BeforeAfter> DynamicProperties { get; set; } = new Dictionary<string, BeforeAfter>();
        }

        public class BeforeAfter
        {
            public string Before { get; set; }
            public string After { get; set; }
        }

        public class OriginalData
        {
            public string propertyID { get; set; }
            public string userName { get; set; }
            public int statusID { get; set; }
            public string hashCode { get; set; }
            public string hasSkecth { get; set; }
            public string hashImage { get; set; }
            public string userExternalID { get; set; }
            //public List<DataItem> data { get; set; }
            public DataItem[] data { get; set; }
            //public List<MediaItem> media { get; set; }
            public MediaItem[] media { get; set; }
            public OriginalData()
            {
                propertyID = "";
                userName = "";
                statusID = 0;
                hashCode = "";
                hasSkecth = "";
                hashImage = "";
            }
            public string Get8CharacterMD5Hash()
            {
                string rtnHash = "";
                string val = "";
                if (propertyID != null && propertyID != "")
                    val += propertyID;
                if (userName != null && userName != "")
                    val += userName;

                // Data items
                foreach (DataItem di in data)
                {
                    val += di.Get8CharacterMD5Hash();
                }

                // Media items
                foreach (MediaItem mi in media)
                {
                    val += mi.Get8CharacterMD5Hash();
                }

                using (var md5 = MD5.Create())
                {
                    Byte[] encodedBytes = md5.ComputeHash(ASCIIEncoding.Default.GetBytes(val));
                    rtnHash = BitConverter.ToString(encodedBytes, 0, 8).Replace("-", "");
                }

                return rtnHash;
            }
        }


        public class DataItem
        {
            public int? insertedID { get; set; }
            public int statusID { get; set; }
            public string hashCode { get; set; }
            public string TargetTable { get; set; }
            public string TargetColumn { get; set; }
            public string TargetColumnType { get; set; }
            public string DataValue { get; set; }
            public string DataValue_old { get; set; }
            public string TargetFilter { get; set; }
            public string RowPKFilter { get; set; }
            public string RowOperation { get; set; }
            public string ItemOperation { get; set; }
            public string UpdateType { get; set; }
            public string ModifiedBy { get; set; }
            public string ModifiedDate { get; set; }
            public DataItem()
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

                using (var md5 = MD5.Create())
                {
                    Byte[] encodedBytes = md5.ComputeHash(ASCIIEncoding.Default.GetBytes(val));
                    rtnHash = BitConverter.ToString(encodedBytes, 0, 8).Replace("-", "");
                }
                return rtnHash;

            }
        }
}
    }