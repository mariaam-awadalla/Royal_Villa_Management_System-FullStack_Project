using RoyalVilla.DTO;
using RoyalVilla_Web.Models;
using RoyalVilla_Web.Services.IServices;
using System.Text.Json;
using static RoyalVilla_Web.SD;

namespace RoyalVilla_Web.Services
{
    public class BaseService : IBaseService
    {
     
            private readonly IHttpClientFactory _httpClientFactory;
        private static readonly JsonSerializerOptions jsonOptions = new JsonSerializerOptions()
        {
            PropertyNameCaseInsensitive = true,
        };

            public APIResponse<object> ResponseModel { get; set; }
        public BaseService(IHttpClientFactory httpClientFactory)
            {
                _httpClientFactory = httpClientFactory;
                ResponseModel = new();
            }

        public async Task<T?> SendAsync<T>(APIRequest apiRequest)
        {
            try
            {
                //JsonSerializerOptions options = new()
                //{
                //    PropertyNameCaseInsensitive = true
                //};

                var client = _httpClientFactory.CreateClient("RoyalVillaAPI");

                HttpRequestMessage message = new()
                {
                    RequestUri = new Uri(apiRequest.Url),
                    Method = GetHttpMethod(apiRequest.ApiType)
                    //Method = HttpMethod.Post,
                };

                if (apiRequest.Data != null)
                {
                    message.Content = JsonContent.Create(
                        apiRequest.Data,
                        options: jsonOptions
                    );
                }

                var apiResponse = await client.SendAsync(message);

                var apiContent = await apiResponse.Content.ReadFromJsonAsync<T>(jsonOptions);

                return apiContent;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message); 
                return default;
            }
        }

        private static HttpMethod GetHttpMethod(SD.APIType apiType)
        {
            switch (apiType)
            {
                case APIType.POST:
                    return HttpMethod.Post;

                case APIType.PUT:
                    return HttpMethod.Put;

                case APIType.DELETE:
                    return HttpMethod.Delete;

                default:
                    return HttpMethod.Get;
            }
        }
    }
    }

