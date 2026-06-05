using RoyalVilla.DTO;
using RoyalVilla_Web.Models;
using RoyalVilla_Web.Services.IServices;

namespace RoyalVilla_Web.Services
{
    public class VillaService : BaseService, IVillaService 
    {
        //private readonly IHttpClientFactory _httpClientFactory;
     
        private readonly string _villaUrl;

        private const string API_ENDPOINT = "/api/Villa";

        public VillaService(IHttpClientFactory httpClientFactory , IConfiguration configuration) : base(httpClientFactory)
        {
            //_httpClientFactory = httpClientFactory;
            _villaUrl = configuration.GetValue<string>("ServiceUrls:VillaAPI");
        }


        public Task<T?> GetAllAsync<T>(string token)
        {
            return SendAsync<T>(new APIRequest
            {
                ApiType = SD.APIType.GET,
                Url = $"{_villaUrl}{API_ENDPOINT}",
                Token = token
            });
        }

        public Task<T?> UpdateAsync<T>(VillaUpdateDTO dto, string token)
        {
            return SendAsync<T>(new APIRequest
            {
                ApiType = SD.APIType.PUT,
                Data = dto,
                Url = $"{_villaUrl}{API_ENDPOINT}/{dto.Id}",
                Token = token
            });
        }

        public Task<T?> CreateAsync<T>(VillaCreateDTO dto, string token)
        {
            return SendAsync<T>(new APIRequest
            {
                ApiType = SD.APIType.POST,
                Data = dto,
                Url = $"{_villaUrl}{API_ENDPOINT}",
                Token = token
            });
        }



        public Task<T?> DeleteAsync<T>(int id, string token)
        {
            return SendAsync<T>(new APIRequest
            {
                ApiType = SD.APIType.DELETE,
                //Data = dto,
                Url = $"{_villaUrl}{API_ENDPOINT}/{id}",
                Token = token
            });
        }

       

        public Task<T?> GetAsync<T>(int id, string token)
        {
            return SendAsync<T>(new APIRequest
            {
                ApiType = SD.APIType.GET,
                Url = $"{_villaUrl}{API_ENDPOINT}/id",
                Token = token
            });
        }

      
    }
}
