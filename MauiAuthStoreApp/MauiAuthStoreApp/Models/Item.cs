using SQLite;

namespace MauiAuthStoreApp.Models
{
    public class Item
    {
        [PrimaryKey, AutoIncrement]
        public int ID { get; set; }
        public string ItemId { get; set; }
        public string Name { get; set; }
        public string Desc { get; set; }
    }
}
