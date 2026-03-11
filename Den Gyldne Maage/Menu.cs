using System;
using System.Collections.Generic;
using System.Text;
using System.Transactions;

namespace Den_Gyldne_Maage
{
    internal class Menu
    {
       
        public Menu(string nameBurger, double priceBurger, string nameDrink, DrinkSize SizeDrink, bool withSalt, FriesSize sizeFries)
        {
            public Burger burger = new Burger(nameBurger,priceBurger);
            public Drink drink = new Drink(nameDrink, SizeDrink);
            public Fries fries = new Fries(withSalt, sizeFries);
        }
        public string GetMenu()
        {
            return $"{burger.ToString();}"
        }
       
        public double Price()
        {
            
            return
        }
    }
}
