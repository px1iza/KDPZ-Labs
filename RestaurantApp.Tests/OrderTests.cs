using RestaurantApp;
using Xunit;
namespace RestaurantApp.Tests;

public class OrderTests
{
    [Fact]
    public void CalculateTotal_ShouldReturnCorrectSum()
    {
        var table = new Table(1);
        var order = new Order(1, "Test", table);

        order.AddDish(new Dish(1, "Pizza", 250));
        order.AddDish(new Dish(2, "Sushi", 320));

        var result = order.CalculateTotal();

        Assert.Equal(570, result);
    }

    [Fact]
    public void CloseOrder_ShouldFreeTable()
    {
        var table = new Table(1);
        var order = new Order(1, "Test", table);

        Assert.True(table.IsBusy);

        order.CloseOrder();

        Assert.False(table.IsBusy);
        Assert.Equal("Завершене", order.Status);
    }
}