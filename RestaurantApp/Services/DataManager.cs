namespace RestaurantApp;

using System;
using System.IO;
using System.Text.Json;

public class DataManager
{
    private readonly string filePath = "restaurant.json";

    public void SaveRestaurant(Restaurant restaurant)
    {
        if (restaurant == null)
            throw new ArgumentNullException(nameof(restaurant));

        var json = JsonSerializer.Serialize(restaurant, new JsonSerializerOptions
        {
            WriteIndented = true
        });

        File.WriteAllText(filePath, json);

        Console.WriteLine("Дані збережені у JSON.");
    }

    public Restaurant? LoadRestaurant()
    {
        if (!File.Exists(filePath))
            return null;

        string json = File.ReadAllText(filePath);

        var restaurant = JsonSerializer.Deserialize<Restaurant>(json);

        return restaurant;
    }
}