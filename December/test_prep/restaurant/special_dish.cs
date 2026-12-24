namespace restaurant;

class SpecialDish : Dish
{

    private int extra;
    public SpecialDish(string name, int price, int orders, int extra) : base(name, price, orders)
    {
        this.extra = extra;
    }

    public override int Income()
    {
        return base.Income() + extra * GetOrders();
    }
}