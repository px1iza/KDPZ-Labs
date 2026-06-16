namespace RestaurantApp
{
    public class Dish
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public Dish() { }
        public Dish(int id, string name, decimal price)
        {
            Id = id;
            Name = name;
            Price = price;
        }
        public string GetInfo()
        {
            return $"{Id}. {Name} - {Price} грн";
        }
    }
}