using ProvaAPI.Domain.Entities;

namespace ProvaAPI.Domain.Interfaces
{
    public interface IItemRepository
    {
        void Add(Item item);
        void Update(Item item);
        void Delete(int id);
        Item? GetById(int id);
        List<Item> GetAll();
        List<Item> SearchByName(string name);
    }
}
