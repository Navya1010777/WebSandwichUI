using Microsoft.AspNetCore.Http.HttpResults;
using System.Net.Http;
using System.Text.Json;

namespace WebSandwichUI
{
    public class SandwichService
    {
        public async Task<List<SandwichModel>> GetSandwiches()
        {
            try
            {
                HttpClient client = new HttpClient();
                await using Stream stream = await client.GetStreamAsync("https://localhost:7143/api/Sandwiches");
                var sandwiches = await JsonSerializer.DeserializeAsync<List<SandwichModel>>(stream);
                return sandwiches;
            }
            catch (Exception ex) 
            {
                Console.WriteLine(ex.Message);
                return null;
            }
            
        }

        public async Task<SandwichModel> AddSandwich(SandwichModel sandwich)
        {
            try
            {
                using HttpClient client = new HttpClient();
                var response = await client.PostAsJsonAsync("https://localhost:7143/api/Sandwiches", sandwich);
                response.EnsureSuccessStatusCode();
                var createdSandwich = await response.Content.ReadFromJsonAsync<SandwichModel>();
                return createdSandwich;
            }
            catch(Exception ex)
            {
                throw;
            }
        }

        public async Task<bool> DeleteSandwich(int id)
        {
            HttpClient httpClient = new HttpClient();
            var response = await httpClient.DeleteAsync($"https://localhost:7143/api/Sandwiches/{id}");
            if (response.IsSuccessStatusCode)
            {
                return true;
            }
            return false;
        }

        public async Task<bool> UpdateSandwich(int id, SandwichModel sandwich)
        {
            HttpClient httpClient = new HttpClient();
            var response = await httpClient.PutAsJsonAsync($"https://localhost:7143/api/Sandwiches/{id}", sandwich);
            if (response.IsSuccessStatusCode)
            {
                return true;
            }
            return false;
        }

        public async Task<SandwichModel> GetSandwichById(int id)
        {
            HttpClient httpClient = new HttpClient();
            var response = await httpClient.GetAsync($"https://localhost:7143/api/Sandwiches/{id}");
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadFromJsonAsync<SandwichModel>();
            }
            return null;
        }
    }
}
