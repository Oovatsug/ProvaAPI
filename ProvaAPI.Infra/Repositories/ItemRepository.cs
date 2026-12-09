using ProvaAPI.Domain.Entities;
using ProvaAPI.Domain.Interfaces;

namespace ProvaAPI.Infra.Repositories
{
    public class ItemRepository : IItemRepository
    {
        private static readonly List<Item> _items = new()
        {
            new Item { Id = 1, Name = "Item Exemplo 1", Description = "Registro inicial em memoria", Value = 10.50m },
            new Item { Id = 2, Name = "Item Exemplo 2", Description = "Segundo registro inicial", Value = 25.00m }
        };

        private static int _nextId = 3;

        public void Add(Item item)
        {
            ArgumentNullException.ThrowIfNull(item);
            item.Id = _nextId++;
            _items.Add(item);
        }

        public void Delete(int id)
        {
            var existing = GetById(id);
            if (existing is not null)
            {
                _items.Remove(existing);
            }
        }

        public List<Item> GetAll()
        {
            return _items.ToList();
        }

        public List<Item> SearchByName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return GetAll();

            return _items
                .Where(x => x.Name.Contains(name, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public Item? GetById(int id)
        {
            return _items.FirstOrDefault(x => x.Id == id);
        }

        public void Update(Item item)
        {
            ArgumentNullException.ThrowIfNull(item);
            var existing = GetById(item.Id);
            if (existing is null)
                return;

            existing.Name = item.Name;
            existing.Description = item.Description;
            existing.Value = item.Value;
        }
    }
}
