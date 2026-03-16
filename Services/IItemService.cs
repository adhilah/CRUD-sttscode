using ItemApi.Models;

namespace ItemApi.Services
{
    public interface IItemService
    {
        List<Item> GetAll();
        Item GetById(int id);
        Item Add(Item item);
        bool Update(int id, Item item);
    }
}