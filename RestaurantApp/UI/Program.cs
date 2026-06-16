using System;
using System.Collections.Generic;
using System.Linq;

namespace RestaurantApp;

class Program
{
    static void Main()
    {
        Restaurant restaurant = new Restaurant(1);
        DataManager manager = new DataManager();

        restaurant.AddTable(new Table(1));
        restaurant.AddTable(new Table(2));
        restaurant.AddTable(new Table(3));

        restaurant.Menu.AddDish(new Dish(1, "Піца", 250));
        restaurant.Menu.AddDish(new Dish(2, "Суші", 320));
        restaurant.Menu.AddDish(new Dish(3, "Цезар", 180));

        List<Order> orders = new List<Order>();

        while (true)
        {
            ShowHeader("RESTAURANT MANAGEMENT");
            ShowMainMenu();

            int choice = ReadInt("Ваш вибір: ");

            Console.Clear();

            switch (choice)
            {
                case 1:
                    restaurant.Menu.GetDishes();
                    Pause();
                    break;

                case 2:
                    restaurant.ShowTables();
                    Pause();
                    break;

                case 3:
                    CreateOrder(restaurant, orders);
                    break;

                case 4:
                    ShowOrders(orders);
                    break;

                case 5:
                    CloseOrder(orders);
                    break;

                case 6:
                    SaveJson(manager, restaurant);
                    break;

                case 0:
                    Console.WriteLine("Програму завершено!");
                    return;

                default:
                    ShowError("Невірний пункт меню!");
                    break;
            }
        }
    }

    static void ShowMainMenu()
    {
        Console.WriteLine("1. Показати меню");
        Console.WriteLine("2. Показати столи");
        Console.WriteLine("3. Створити замовлення");
        Console.WriteLine("4. Показати замовлення");
        Console.WriteLine("5. Завершити замовлення");
        Console.WriteLine("6. Зберегти JSON");
        Console.WriteLine("0. Вихід");
    }

    static void CreateOrder(Restaurant restaurant, List<Order> orders)
    {
        string customerName = ReadString("Ім'я клієнта: ");

        ShowFreeTables(restaurant);

        int tableNumber = ReadInt("Номер столу: ");

        Table? table = restaurant.Tables.FirstOrDefault(t => t.TableNumber == tableNumber);

        if (table == null)
        {
            ShowError("Такого столу не існує!");
            return;
        }

        if (table.IsBusy)
        {
            ShowError("Стіл уже зайнятий!");
            return;
        }

        Order order = new Order(orders.Count + 1, customerName, table);

        restaurant.Menu.GetDishes();

        Dish? dish = null;

        while (dish == null)
        {
            int dishId = ReadInt("ID страви: ");

            dish = restaurant.Menu.Dishes.FirstOrDefault(d => d.Id == dishId);

            if (dish == null)
            {
                ShowError("Страву не знайдено! Спробуйте ще раз.");
            }
        }
        order.AddDish(dish);
        orders.Add(order);

        Console.WriteLine("Замовлення успішно створено!");
        Pause();
    }

    static void ShowOrders(List<Order> orders)
    {
        if (orders.Count == 0)
        {
            ShowError("Замовлень поки немає.");
            return;
        }

        foreach (Order order in orders)
        {
            order.ShowOrder();
        }

        Pause();
    }

    static void CloseOrder(List<Order> orders)
    {
        if (orders.Count == 0)
        {
            ShowError("Немає замовлень для завершення.");
            return;
        }

        int orderId = ReadInt("ID замовлення: ");
        Order? found = orders.FirstOrDefault(o => o.Id == orderId);

        if (found == null)
        {
            ShowError("Замовлення не знайдено!");
            return;
        }

        if (found.Status == "Завершене")
        {
            ShowError("Замовлення вже завершене!");
            return;
        }

        found.CloseOrder();
        Pause();
    }

    static void SaveJson(DataManager manager, Restaurant restaurant)
    {
        try
        {
            manager.SaveRestaurant(restaurant);
            Console.WriteLine("JSON успішно збережено!");
        }
        catch
        {
            ShowError("Помилка при збереженні JSON!");
        }

        Pause();
    }

    static void ShowFreeTables(Restaurant restaurant)
    {
        Console.WriteLine("\nВільні столи:");

        var freeTables = restaurant.Tables.Where(t => !t.IsBusy).ToList();

        if (freeTables.Count == 0)
        {
            Console.WriteLine("Немає вільних столів.");
            return;
        }

        foreach (var table in freeTables)
        {
            Console.WriteLine($"- Стіл {table.TableNumber}");
        }
    }

    static void ShowHeader(string title)
    {
        Console.Clear();
        Console.WriteLine("==================================");
        Console.WriteLine($"       {title}");
        Console.WriteLine("==================================");
    }

    static int ReadInt(string message)
    {
        while (true)
        {
            Console.Write(message);
            string? input = Console.ReadLine();

            if (int.TryParse(input, out int result))
                return result;

            ShowError("Потрібно ввести число!");
        }
    }

    static string ReadString(string message)
    {
        while (true)
        {
            Console.Write(message);
            string? input = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(input))
                return input.Trim();

            ShowError("Поле не може бути порожнім!");
        }
    }

    static void ShowError(string message)
    {
        Console.WriteLine($"\nПОМИЛКА: {message}");
        Pause();
    }

    static void Pause()
    {
        Console.WriteLine("\nНатисніть будь-яку клавішу...");
        Console.ReadKey();
    }
}