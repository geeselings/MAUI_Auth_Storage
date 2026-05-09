using System.Text;
using System.Net.Http.Headers;

namespace MauiAuthStoreApp.DataAccess
{
    public class UserAuthentication
    {
        public bool AuthenticateUser(string username, string password)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("http://localhost:58734/");

                var authToken =
                    Convert.ToBase64String(Encoding.UTF8.GetBytes($"{username}:{password}"));
                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Basic", authToken);

                var endpoint = "api/Values";

                var response = client.GetAsync(endpoint).Result;

                return response.IsSuccessStatusCode;
            }
        }
        public async Task<bool> AuthenticateUserAsync(string username, string password)
        {
            using (var client = new HttpClient())
            {
                client.BaseAddress = new Uri("http://localhost:58734/");

                var authToken = 
                    Convert.ToBase64String(Encoding.UTF8.GetBytes($"{username}:{password}"));

                client.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Basic", authToken);

                var endpoint = "api/Values";
                var response = await client.GetAsync(endpoint);
                return response.IsSuccessStatusCode;
            }
        }
    }
}
