namespace RestaurantApp;

public class Table
{
    public int TableNumber { get; set; }
    public bool IsBusy { get; set; }
    public Table() { }
    public Table(int number)
    {
        TableNumber = number;
        IsBusy = false;
    }
    public void Occupy()
    {
        IsBusy = true;
    }
    public void Free()
    {
        IsBusy = false;
    }
    public string GetStatus()
    {
        return IsBusy ? "Зайнятий" : "Вільний";
    }
}