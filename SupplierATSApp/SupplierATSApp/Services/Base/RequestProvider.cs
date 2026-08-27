using SupplierATSApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http.Headers;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using Newtonsoft.Json.Converters;
using SupplierATSApp.Services.Interface;


namespace SupplierATSApp.Services.Base
{
    public class RequestProvider : IRequestProvider
    {
        /// <summary>
        /// The serializer settings
        /// </summary>
        private readonly JsonSerializerSettings _serializerSettings;
        /// <summary>
        /// Initializes a new instance of the <see cref="RequestProvider"/> class.
        /// </summary>
        public RequestProvider()
        {
            _serializerSettings = new JsonSerializerSettings
            {
                ContractResolver = new CamelCasePropertyNamesContractResolver(),
                DateTimeZoneHandling = DateTimeZoneHandling.Utc,
                NullValueHandling = NullValueHandling.Ignore
            };
            _serializerSettings.Converters.Add(new StringEnumConverter());
        }
        /// <summary>
        /// Get method
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="uri"></param>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<TResult> GetAsync<TResult>(string uri, string token = "")
        {
            HttpClient httpClient = CreateHttpClient(token);
            HttpResponseMessage response = await httpClient.GetAsync(uri);
            string serialized = await response.Content.ReadAsStringAsync();
            TResult result = await Task.Run(() =>
                JsonConvert.DeserializeObject<TResult>(serialized, _serializerSettings));
            return result;
        }

        public async Task<TResult> GetAsync<TRequest, TResult>(string uri, TRequest data, string token = "")
        {
            HttpClient httpClient = CreateHttpClient(token);
            var temp = JsonConvert.SerializeObject(data);
            StringContent content = new StringContent(temp);
            content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
            HttpResponseMessage response = await httpClient.PostAsync(uri, content);
            string serialized = await response.Content.ReadAsStringAsync();
            TResult result = await Task.Run(() =>
                JsonConvert.DeserializeObject<TResult>(serialized, _serializerSettings));
            return result;
        }


        /// <summary>
        /// Post Method
        /// </summary>
        /// <typeparam name="TResult"></typeparam>
        /// <param name="uri"></param>
        /// <param name="data"></param>
        /// <param name="token"></param>
        /// <param name="header"></param>
        /// <returns></returns>
        public async Task<TResult> PostAsync<TRequest, TResult>(string uri, TRequest data, string token = "", string header = "")
        {
            HttpClient httpClient = CreateHttpClient(token);

            //HttpClient httpClient = new HttpClient();

            if (!string.IsNullOrEmpty(header))
            {
                AddHeaderParameter(httpClient, header);
            }

            var temp = JsonConvert.SerializeObject(data);
            string reqT = DateTime.Now.ToString() + DateTime.Now.Millisecond;
            StringContent content = new StringContent(temp);
            content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
            System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls12;
            HttpResponseMessage response = null;
            try
            {
                response = await httpClient.PostAsync(uri, content);
            }
            catch (Exception ex)
            {

            }
            string respT = DateTime.Now.ToString() + DateTime.Now.Millisecond;
            string serialized = await response.Content.ReadAsStringAsync();
            TResult result = await Task.Run(() =>
            JsonConvert.DeserializeObject<TResult>(serialized, _serializerSettings));

            // App.WriteLog.APILog(uri, response.ReasonPhrase, GlobalSettings.Instance.GlobalUserID + "-" + GlobalSettings.Instance.GlobalProcessCode, reqT, respT);
            //if(response.ReasonPhrase == "Bad Request")
            //{
            //    return response.ReasonPhrase.ToString();
            //}
            return result;

        }
        public Task<TResult> PostAsync<TResult>(string uri, TResult data, string token = "", string header = "")
        {
            return PostAsync<TResult, TResult>(uri, data);
        }
        /// <summary>
        /// Adds header parameter
        /// </summary>
        /// <param name="httpClient"></param>
        /// <param name="parameter"></param>
        private void AddHeaderParameter(HttpClient httpClient, string parameter)
        {
            if (httpClient == null)
                return;

            if (string.IsNullOrEmpty(parameter))
                return;

            httpClient.DefaultRequestHeaders.Add(parameter, Guid.NewGuid().ToString());
        }
        /// <summary>
        /// Create HTTP client
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        private HttpClient CreateHttpClient(string token = "")
        {
            var handler = new HttpClientHandler
            {
                UseDefaultCredentials = true,
                ClientCertificateOptions = ClientCertificateOption.Manual,
                ServerCertificateCustomValidationCallback =
                    (msg, cert, chain, errors) => true
            };

            var httpClient = new HttpClient(handler)
            {
                Timeout = TimeSpan.FromMinutes(30)
            };

            // 🔐 JWT TOKEN (FINAL FIX)
            string jwt = !string.IsNullOrWhiteSpace(token)
                ? token
                : GlobalSetting.Instance.Token;

            if (!string.IsNullOrWhiteSpace(jwt))
            {
                httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", jwt);
            }

            // Device info header (optional)
            string deviceType = "android";
            //if (Device.RuntimePlatform == Device.iOS)
            //    deviceType = "ios";
            //else if (Device.RuntimePlatform == Device.UWP)
            //    deviceType = "windows";

            httpClient.DefaultRequestHeaders.Add("applicationType", deviceType);
            httpClient.DefaultRequestHeaders.Accept.Add(
                new MediaTypeWithQualityHeaderValue("application/json"));

            return httpClient;
        }
    }
}
