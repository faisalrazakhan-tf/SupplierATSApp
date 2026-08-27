using SupplierATSApp.Helpers;
using SupplierATSApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SupplierATSApp.Models
{
    public class GlobalSetting
    {
        // Singleton instance.
        private static readonly GlobalSetting _instance = new GlobalSetting();
        public static GlobalSetting Instance => _instance;

        //private const string BaseUrl = "https://tkmapi-test.tkm.co.in/supplierAts/";
        private const string BaseUrl = "http://10.10.7.14:8443/api/SupplierATS/"; 
        public const string EndPointURL = BaseUrl;

        public string BaseEndpoint { get; set; }
        public string AccessToken { get; set; }
        public string UserName { get; internal set; }

        //Model
        public UserMaster_OP User { get; set; }
        public string Token { get;  set; }

        private GlobalSetting()
        {
            BaseEndpoint = EndPointURL;
        }
    }
}
