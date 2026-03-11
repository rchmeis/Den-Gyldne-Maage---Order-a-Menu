using System;
using System.Collections.Generic;
using System.Text;

namespace Den_Gyldne_Maage
{
    internal class Burger
    {
        double _price;
        string _name;

        public Burger(string name, double price)
        {
            _price = price;
            _name = name;
        }

        public override string ToString()
        {
            return $"{_name} {_price:C}";
        }
    }
}
