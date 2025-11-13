using ItemManagementSystem.Service.Dto;
using System.Collections.Generic;


namespace ItemManagementSystem.Service.Interface
{
    public interface IItemSqlService
    {
        IEnumerable<ItemDto> GetAll();
        ItemDto GetById(int id);
        void Add(ItemDto item);
        bool Update(int id, ItemDto item);
        bool Delete(int id);
    }
}
