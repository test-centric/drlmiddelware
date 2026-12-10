using System.Collections.Generic;
using System.Runtime.Serialization;
using DataLayer.MetaData;

namespace DataLayer.MetaData
{
    [DataContract]
    public class ConfigurationMasterEntity
    {
        [DataMember(Name = "FTPPath", EmitDefaultValue = false, Order = 0)]
        public string FTPPath { get; set; }

        [DataMember(Name = "FTPUserName", EmitDefaultValue = false, Order = 1)]
        public string FTPUserName { get; set; }

        [DataMember(Name = "FTPPassword", EmitDefaultValue = false, Order = 2)]
        public string FTPPassword { get; set; }

        [DataMember(Name = "SRCZIPFilePath", EmitDefaultValue = false, Order = 3)]
        public string SRCZIPFilePath { get; set; }

        [DataMember(Name = "SRCZIPFileDate", EmitDefaultValue = false, Order = 4)]
        public string SRCZIPFileDate { get; set; }
    }

    [DataContract]
    public class ConfigurationEntity
    {
        [DataMember(Name = "ConfigID", EmitDefaultValue = false, Order = 0)]
        public int ConfigID { get; set; }

        [DataMember(Name = "KEYName", EmitDefaultValue = false, Order = 1)]
        public string KEYName { get; set; }

        [DataMember(Name = "KEYValue", EmitDefaultValue = false, Order = 2)]
        public string KEYValue { get; set; }
    }
}
