namespace RestaurantApp;

public class Menu
{
    public List<Dish> Dishes { get; set; } = new List<Dish>();
    public void AddDish(Dish dish)
    {
        Dishes.Add(dish);
    }
    public void RemoveDish(int id)
    {
        Dishes.RemoveAll(d => d.Id == id);
    }
    public void GetDishes()
    {
        Console.WriteLine("\n===== MENU =====");
        foreach (Dish dish in Dishes)
        {
            Console.WriteLine(dish.GetInfo());
        }
    }
}