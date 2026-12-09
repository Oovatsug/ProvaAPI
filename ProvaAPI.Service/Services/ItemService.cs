using ProvaAPI.Domain.Entities;
using ProvaAPI.Domain.Interfaces;

namespace ProvaAPI.Service.Services
{
    public class ItemService : IItemService
    {
        private readonly IItemRepository _itemRepository;

        public ItemService(IItemRepository itemRepository)
        {
            _itemRepository = itemRepository;
        }

        public void Add(Item item)
        {
            _itemRepository.Add(item);
        }

        public void Delete(int id)
        {
            _itemRepository.Delete(id);
        }

        public List<Item> GetAll()
        {
            return _itemRepository.GetAll();
        }

        public List<Item> SearchByName(string name)
        {
            return _itemRepository.SearchByName(name);
        }

        public Item? GetById(int id)
        {
            return _itemRepository.GetById(id);
        }

        public void Update(Item item)
        {
            _itemRepository.Update(item);
        }
    }
}
