using ItemApi.Models;

namespace ItemApi.Services
{
    public class ItemService : IItemService
    {
        private static List<Item> items = new List<Item>()
        {
            new Item{Id=1, Title="Laptop", Description="Dell Laptop"},
            new Item{Id=2, Title="Phone", Description="iPhone"}
        };

        public List<Item> GetAll()
        {
            return items;
        }

        public Item GetById(int id)
        {
            return items.FirstOrDefault(x => x.Id == id);
        }

        public Item Add(Item item)
        {
            item.Id = items.Max(x => x.Id) + 1;
            items.Add(item);
            return item;
        }

        public bool Update(int id, Item item)
        {
            var existing = items.FirstOrDefault(x => x.Id == id);

            if (existing == null)
                return false;

            existing.Title = item.Title;
            existing.Description = item.Description;

            return true;
        }
    }
}