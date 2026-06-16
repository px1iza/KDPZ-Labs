using RestaurantApp.Entities;
using RestaurantApp.Services;
using Xunit;

namespace RestaurantApp.Tests;

public class DataManagerTests
{
    [Fact]
    public void SaveRestaurant_Null_ShouldThrowException()
    {
        var manager = new DataManager();

        Assert.Throws<ArgumentNullException>(() =>
            manager.SaveRestaurant(null!));
    }

    [Fact]
    public void LoadRestaurant_ShouldReturnData()
    {
        var manager = new DataManager();

        var restaurant = new Restaurant(1);
        restaurant.AddTable(new Table(1));
        restaurant.Menu.AddDish(new Dish(1, "Pizza", 250));

        manager.SaveRestaurant(restaurant);

        var result = manager.LoadRestaurant();

        Assert.NotNull(result);
        Assert.Equal(1, result!.Id);
    }
}