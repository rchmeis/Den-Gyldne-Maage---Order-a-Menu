using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace Den_Gyldne_Maage
{
    public enum FriesSize { medium, large, xlarge };
    internal class Fries
    {
        bool _salt;
        double _priceFries;
        public FriesSize Size { get; }

        public Fries(bool withSalt, FriesSize size)
        {
            _salt = withSalt;
            Size = size;
        }
        public double GetPrice()
        {
            switch(Size)
                {
                case FriesSize.medium:
                    _priceFries = 24;
                     break;
                case FriesSize.large:
                    _priceFries = 33;
                    break;
                case FriesSize.xlarge:
                    _priceFries = 50;
                    break;
                default:
                    _priceFries = 0;
                    break;                                     
                }
            return _priceFries;
        }

        public override string ToString()
        {
            return $"{Size} {GetPrice():C} Salt: {_salt}";
        }
    }
}
