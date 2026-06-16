namespace RestaurantApp;

public class Order
{
    public int Id { get; set; }
    public DateTime Date { get; set; }
    public string CustomerName { get; set; }
    public Table Table { get; set; }
    public List<Dish> Dishes { get; set; } = new List<Dish>();
    public string Status { get; set; }
    public Order() { }
    public Order(int id, string customerName, Table table)
    {
        Id = id;
        CustomerName = customerName;
        Table = table;
        Date = DateTime.Now;
        Status = "Активне";
        table.Occupy();
    }

    public void AddDish(Dish dish)
    {
        Dishes.Add(dish);

    }

    public void RemoveDish(int id)
    {
        Dishes.RemoveAll(d => d.Id == id);
    }

    public decimal CalculateTotal()
    {
        decimal total = 0;
        foreach (Dish dish in Dishes)
        {
            total += dish.Price;
        }
        return total;
    }
    public void ShowOrder()
    {
        Console.WriteLine("\n===== ЗАМОВЛЕННЯ =====");
        Console.WriteLine($"Клієнт: {CustomerName}");
        Console.WriteLine($"Стіл: {Table.TableNumber}");
        Console.WriteLine($"Дата: {Date}");
        Console.WriteLine("Страви:");
        foreach (Dish dish in Dishes)
        {
            Console.WriteLine($"- {dish.Name} ({dish.Price} грн)");
        }
        Console.WriteLine($"Сума: {CalculateTotal()} грн");
        Console.WriteLine($"Статус: {Status}");
    }
    public void CloseOrder()
    {
        Status = "Завершене";
        Table.Free();
        Console.WriteLine("Замовлення завершене!");
    }
}