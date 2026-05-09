using SQLite;
using MauiRestful.Models;

namespace MauiRestful.DataAccess
{
    public class ItemData
    {
        SQLiteConnection database;

        public void Init()
        {
            if (database is not null)
            {
                return;
            }
            database = new SQLiteConnection(DatabaseConstants.DatabasePath, DatabaseConstants.Flags);
            database.CreateTable<Item>();
        }

        public List<Item> GetItems()
        {
            Init();
            return database.Table<Item>().ToList();
        }

        public int SaveItem(Item item)
        {
            Init();
            if(item.ID != 0)
            {
                return database.Update(item);
            } else
            {
                return database.Insert(item);
            }
        }
    }
}
