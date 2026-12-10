using System.Runtime.Serialization;
using DataLayer.MetaData;
using System.Collections.Generic;
using System;


namespace DataLayer.ResponseModel
{
    [DataContract]
    public class DeviceInformationResponse : BaseResponse
    {
        [DataMember(Name = "downloadurl")]
        public string DownloadURL { get; set; }
        [DataMember(Name = "releasenote")]
        public string ReleaseNote { get; set; }
        [DataMember(Name = "displaymessage")]
        public string DisplayMessage { get; set; }
        [DataMember(Name = "appversion")]
        public string AppVersion { get; set; }
    }

    [DataContract]
    public class ApplicationUpdateResponse : BaseResponse
    {
        [DataMember(Name = "downloadurl")]
        public string DownloadURL { get; set; }
        [DataMember(Name = "releasenote")]
        public string ReleaseNote { get; set; }
    }

    [DataContract]
    public class DeviceInformationRequest
    {
        [DataMember(Name = "applicationversion")]
        public string ApplicationVersion { get; set; }

        [DataMember(Name = "devicetoken")]
        public string DeviceToken { get; set; }

        [DataMember(Name = "deviceuniqueid")]
        public string DeviceUniqueId { get; set; }

        [DataMember(Name = "iosversion")]
        public string IOSVersion { get; set; }

        [DataMember(Name = "updatetype")]
        public int UpdateType { get; set; }

        [DataMember(Name = "userid")]
        public long UserId { get; set; }
    }

    [DataContract]
    public class ApplicationUpdateRequest
    {
        [DataMember(Name = "applicationversion")]
        public string ApplicationVersion { get; set; }

        [DataMember(Name = "userid")]
        public long UserId { get; set; }
    }

}
