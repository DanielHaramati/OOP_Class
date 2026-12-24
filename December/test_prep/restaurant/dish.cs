namespace restaurant;

class Dish
{
    private string name;
    private int price;
    private int orders;
    private static int count;
    public Dish(string name, int price, int orders)
    {
        this.name = name;
        this.price = price;
        this.orders = orders;
        Dish.count++;
    }

    public virtual int Income()
    {
        return Dish.count * this.price;
    }

    public string GetName()
    {
        return this.name;
    }
    public int GetOrders()
    {
        return Dish.count;
    }
    
}