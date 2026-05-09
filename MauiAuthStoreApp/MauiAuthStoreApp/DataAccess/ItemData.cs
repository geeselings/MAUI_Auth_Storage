using SQLite;
using MauiAuthStoreApp.Models;
using Newtonsoft.Json;
using System.Text.Json.Serialization;


namespace MauiAuthStoreApp.DataAccess
{
    public class ItemData
    {
        public async Task<List<Item>> GetItemsAsync()
        {
            HttpClient client;

            try
            {
                client = new HttpClient();
                client.DefaultRequestHeaders.TryAddWithoutValidation("Accept", "application.json");
                List<Item> items = new List<Item>();

                var response = await client.GetAsync("http://localhost:58734/api/Item");
                if(response.IsSuccessStatusCode)
                {
                    var content = response.Content.ReadAsStringAsync().Result;
                    if(!String.IsNullOrEmpty(content))
                    {
                        items = JsonConvert.DeserializeObject<List<Item>>(content);
                    }
                }

                return items;
            } catch (Exception e)
            {
                throw e;
            }
        }

        public async Task<int> SaveItemAsync(Item item)
        {
            HttpClient client;

            try
            {
                client = new HttpClient();
                client.DefaultRequestHeaders.TryAddWithoutValidation("Accept", "application/json");

                var content = JsonConvert.SerializeObject(item);
                var buff = System.Text.Encoding.UTF8.GetBytes(content);
                var byteContent = new ByteArrayContent(buff);
                byteContent.Headers.ContentType =
                    new System.Net.Http.Headers.MediaTypeHeaderValue("application/json");

                HttpResponseMessage response =
                    client.PostAsync("http://localhost:58734/api/Item", byteContent).Result;
                return response.IsSuccessStatusCode ? 1 : 0;
            } catch (Exception e)
            {
                throw e;
            }
        }
    }
}
