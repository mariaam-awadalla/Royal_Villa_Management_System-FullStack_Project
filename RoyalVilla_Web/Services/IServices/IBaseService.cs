using Microsoft.AspNetCore.Mvc.ApiExplorer;
using RoyalVilla.DTO;
using RoyalVilla_Web.Models;

namespace RoyalVilla_Web.Services.IServices
{
    public interface IBaseService
    {
        APIResponse<object> ResponseModel { get; set; }
        Task<T?> SendAsync<T>(APIRequest apiRequest);
    }
}
