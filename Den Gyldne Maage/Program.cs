namespace Den_Gyldne_Maage
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Drink drink = new Drink("Harboe Cola", DrinkSize.small);
            Console.WriteLine(drink.ToString());

            Fries fries = new Fries(true, FriesSize.large);
            Console.WriteLine(fries.ToString());

            Burger burger = new Burger("MeatFree", 50);
            Console.WriteLine(burger);

        }
    }
}
