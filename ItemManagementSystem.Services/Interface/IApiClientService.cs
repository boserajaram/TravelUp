using ItemManagementSystem.Service.Dto;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ItemManagementSystem.Service.Interface
{
    public interface IApiClientService
    {
        Task<List<ItemDto>> GetItemsAsync();
        Task<ItemDto> GetItemByIdAsync(int id);
        Task<ItemDto> AddItemAsync(ItemDto item);
        Task<ItemDto> UpdateItemAsync(ItemDto item);
        Task<bool> DeleteItemAsync(int id);
    }
}
