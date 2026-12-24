namespace restaurant;

class Restaurant
{
    private string name;
    private Dish[] dishes;
    private int countDishes;
    private SpecialDish specialDish;


    public bool AddDish(Dish d)
    {
        if (this.countDishes >= dishes.Length)
        {
            return false;
        }

        this.dishes[this.countDishes] = d;
        countDishes++;
        return true;
    }

    public string MostOrdered()
    {
        if (countDishes <= 0) return "No Dishes!!!";

        Dish most = this.dishes[0]; 
        for (int i = 1; i < countDishes; i += 1)
        {
            if (this.dishes[i].GetOrders() > most.GetOrders())
            {
                most = this.dishes[i];
            }
        }
        return most.GetName();
    }
}