namespace RestaurantApp;

public class Restaurant
{
    public int Id { get; set; }
    public List<Table> Tables { get; set; } = new List<Table>();
    public Menu Menu { get; set; } = new Menu();
    public Restaurant() { }
    public Restaurant(int id)
    {
        Id = id;
    }
    public void AddTable(Table table)
    {
        Tables.Add(table);
    }
    public void RemoveTable(int number)
    {
        Tables.RemoveAll(t => t.TableNumber == number);
    }
    public void ShowTables()
    {
        Console.WriteLine("\n===== TABLES =====");
        foreach (Table table in Tables)
        {
            Console.WriteLine($"Стіл {table.TableNumber} - {table.GetStatus()}");
        }
    }
    public Menu GetMenu()
    {
        return Menu;
    }
}