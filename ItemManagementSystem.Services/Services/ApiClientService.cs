using ItemManagementSystem.Service.Dto;
using ItemManagementSystem.Service.Interface;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace ItemManagementSystem.Service.Services
{
    public class ApiClientService : IApiClientService
    {
        private readonly HttpClient _httpClient;

        public ApiClientService(string baseUrl)
        {
            var handler = new HttpClientHandler()
            {
                ServerCertificateCustomValidationCallback =
                (message, cert, chain, errors) => true
            };

            _httpClient = new HttpClient(handler)
            {
                BaseAddress = new Uri(baseUrl)
            };
            _httpClient.DefaultRequestHeaders.Accept.Clear();
            _httpClient.DefaultRequestHeaders.Accept.Add(
                new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
        }

        public async Task<List<ItemDto>> GetItemsAsync()
        {
            var response = await _httpClient.GetAsync("api/item");
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<List<ItemDto>>(json);
        }

        public async Task<ItemDto> GetItemByIdAsync(int id)
        {
            var response = await _httpClient.GetAsync($"api/item/{id}");
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<ItemDto>(json);
        }

        public async Task<ItemDto> AddItemAsync(ItemDto item)
        {
            var jsonContent = JsonConvert.SerializeObject(item);
            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("api/item", content);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<ItemDto>(json);
        }
        public async Task<ItemDto> UpdateItemAsync(ItemDto item)
        {
            var jsonContent = JsonConvert.SerializeObject(item);
            var content = new StringContent(jsonContent, Encoding.UTF8, "application/json");

            var response = await _httpClient.PutAsync($"api/item/{item.Id}", content);
            response.EnsureSuccessStatusCode();

            var json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<ItemDto>(json);
        }

        public async Task<bool> DeleteItemAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/item/{id}");
            return response.IsSuccessStatusCode;
        }
    }
}
