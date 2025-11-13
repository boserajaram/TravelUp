using ItemManagementSystem.Service.Dto;
using ItemManagementSystem.Service.Interface;
using ItemManagementSystem.Service.Model;
using ItemManagementSystem.Services;
using System.Collections.Generic;
using System.Linq;

namespace ItemManagementSystem.Service
{
    public class ItemSqlService : IItemSqlService
    {
        private readonly AppDbContext _context;

        public ItemSqlService()
        {
            _context = new AppDbContext();
        }

        public IEnumerable<ItemDto> GetAll()
        {
            return _context.Items.Select(x => new ItemDto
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
            var item = _context.Items.FirstOrDefault(x => x.Id == id);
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
                Id = _context.Items.Any() ? _context.Items.Max(i => i.Id) + 1 : 1,
                Name = itemDto.Name,
                Description = itemDto.Description,
                Category = itemDto.Category,
                Amount = itemDto.Amount

            };
            _context.Items.Add(newItem);
            _context.SaveChanges();
        }

        public bool Update(int id, ItemDto itemDto)
        {
            var existing = _context.Items.FirstOrDefault(x => x.Id == id);
            if (existing == null)
                return false;

            existing.Name = itemDto.Name;
            existing.Description = itemDto.Description;
            existing.Category = itemDto.Category;
            existing.Amount = itemDto.Amount;

            _context.SaveChanges();
            return true;
        }

        public bool Delete(int id)
        {
            var existing = _context.Items.FirstOrDefault(x => x.Id == id);
            if (existing == null)
                return false;

            _context.Items.Remove(existing);
            _context.SaveChanges();
            return true;
        }
    }
}
