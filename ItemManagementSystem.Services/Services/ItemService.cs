using System.Collections.Generic;
using System.Linq;
using ItemManagementSystem.Service.Model;
using ItemManagementSystem.Service.Dto;
using ItemManagementSystem.Service.Interface;

namespace ItemManagementSystem.Service.Services
{
    public class ItemService : IItemService
    {
        private static List<Item> _items = new List<Item>
        {
            new Item { Id = 1, Name = "Item 1", Description = "Demo item 1",Category = "Test" , Amount = 10.50 },
            new Item { Id = 2, Name = "Item 2", Description = "Demo item 2", Category="Test", Amount = 20 }
        };
        public IEnumerable<ItemDto> GetAll()
        {
            return _items.Select(x => new ItemDto
            {
                Id = x.Id,
                Name = x.Name,
                Description = x.Description,
                Category = x.Category,
                Amount = x.Amount
            }).ToList();
        }

        public ItemDto GetById(int id)
        {
            var item = _items.FirstOrDefault(x => x.Id == id);
            if (item == null) return null;

            return new ItemDto
            {
                Id = item.Id,
                Name = item.Name,
                Description = item.Description,
                Category = item.Category,
                Amount = item.Amount
            };
        }

        public void Add(ItemDto itemDto)
        {
            var newItem = new Item
            {
                Id = _items.Max(i => i.Id) + 1,
                Name = itemDto.Name,
                Description = itemDto.Description,
                Category = itemDto.Category,
                Amount = itemDto.Amount
                
            };
            _items.Add(newItem);
        }

        public bool Update(int id, ItemDto itemDto)
        {
            var existing = _items.FirstOrDefault(x => x.Id == id);
            if (existing == null)
                return false;

            existing.Name = itemDto.Name;
            existing.Description = itemDto.Description;
            existing.Category = itemDto.Category;
            existing.Amount = itemDto.Amount;
            return true;
        }

        public bool Delete(int id)
        {
            var existing = _items.FirstOrDefault(x => x.Id == id);
            if (existing == null)
                return false;

            _items.Remove(existing);
            return true;
        }
    }
}
