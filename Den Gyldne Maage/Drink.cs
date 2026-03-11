using System;
using System.Collections.Generic;
using System.Text;

namespace Den_Gyldne_Maage
{
    public enum DrinkSize { small, medium, large };
    
    internal class Drink
    {
        string _name;
        double _price;
        public DrinkSize Size { get; }

        public Drink(string name, DrinkSize size)
        {
            _name = name;
            Size = size;
            
        }

        //method_______________________________________________________
        public double GetPrice()
        {
            switch (Size)
            {
                case DrinkSize.small:
                    _price = 13;
                    break;
                case DrinkSize.medium:
                    _price = 25;
                    break;
                case DrinkSize.large:
                    _price = 35;
                    break; 
                default:
                    _price = 0;
                    break;
            }
            return _price;  
        }
        public override string ToString()
        {
            return $"{_name} {Size} {GetPrice():C}";
        }
    }
}
