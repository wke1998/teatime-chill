using Newtonsoft.Json;
using Order.App_Code;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Web;

namespace Order.API
{
    public class APIHandle : BasePage
    {
        private static readonly HttpClient client = new HttpClient();

        // Post 請求使用
        public HttpResponseMessage PostAPI(string url, object parm = null, string token = null)
        {
            HttpResponseMessage response;
            string jsonData = parm != null ? JsonConvert.SerializeObject(parm) : string.Empty;
            try
            {
                var content = new StringContent(jsonData, Encoding.UTF8, "application/json");
                if (token != null)
                {
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                }
                response = client.PostAsync(url, content).GetAwaiter().GetResult();
                if (!response.IsSuccessStatusCode)
                {
                    SendErrorEmail("訂餐系統API呼叫失敗", response.ReasonPhrase);
                }
                return response;
            }
            catch (Exception ex)
            {
                SendErrorEmail("訂餐系統API呼叫失敗", ex);
                return new HttpResponseMessage(System.Net.HttpStatusCode.InternalServerError);
            }
        }
    }
}