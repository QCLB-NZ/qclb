using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace Avarta.UI.Net
{
    public static class ApiClient
    {
        private static readonly HttpClient Client = new() { Timeout = TimeSpan.FromSeconds(10) };
        private static string BaseUrl => Config.BaseURL;

        public static async Task<T> Get<T>(string endpoint) where T : class
        {
            try
            {
                var json = await Client.GetStringAsync(BaseUrl + endpoint);
                return JsonConvert.DeserializeObject<T>(json);
            }
            catch (Exception ex)
            {
                Log.Error($"[ApiClient] GET {endpoint} 失败: {ex.Message}");
                return null;
            }
        }

        public static async Task<T> Post<T>(string endpoint, object data = null) where T : class
        {
            try
            {
                var json = data != null ? JsonConvert.SerializeObject(data) : "{}";
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var resp = await Client.PostAsync(BaseUrl + endpoint, content);
                var body = await resp.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<T>(body);
            }
            catch (Exception ex)
            {
                Log.Error($"[ApiClient] POST {endpoint} 失败: {ex.Message}");
                return null;
            }
        }

        public static async Task<bool> Post(string endpoint, object data)
        {
            try
            {
                var json = JsonConvert.SerializeObject(data);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var resp = await Client.PostAsync(BaseUrl + endpoint, content);
                return resp.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Log.Error($"[ApiClient] POST {endpoint} 失败: {ex.Message}");
                return false;
            }
        }

        public static async Task<bool> Put(string endpoint, object data)
        {
            try
            {
                var json = JsonConvert.SerializeObject(data);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var resp = await Client.PutAsync(BaseUrl + endpoint, content);
                return resp.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                Log.Error($"[ApiClient] PUT {endpoint} 失败: {ex.Message}");
                return false;
            }
        }

        private static class Log
        {
            public static void Error(string msg) => Exiled.API.Features.Log.Error(msg);
            public static void Info(string msg) => Exiled.API.Features.Log.Info(msg);
        }
    }
}
