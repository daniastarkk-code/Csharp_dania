using System;

namespace FreezerApp
{

    public partial class Freezer
    {
       
        private string _brand;             
        private int _volumeLiters;       
        private double _temperature;       
        private bool _isNoFrost;          
        private DateTime _productionDate; 
        private int _drawersCount;        

        private static int _createdCount;           
        private static string _defaultBrand;        
        private static double _minAllowedTemp;     
        private static double _maxAllowedTemp;      


        static Freezer()
        {
            _createdCount = 0;
            _defaultBrand = "Unknown";
            _minAllowedTemp = -40.0;
            _maxAllowedTemp = -10.0;
        }

 

    
        public Freezer()
            : this(_defaultBrand, 100, -18.0, false, DateTime.Today, 3)
        {
        }

     
        public Freezer(string brand)
            : this(brand, 100, -18.0, false, DateTime.Today, 3)
        {
        }

   
        public Freezer(string brand, int volumeLiters)
            : this(brand, volumeLiters, -18.0, false, DateTime.Today, 3)
        {
        }


        public Freezer(string brand, int volumeLiters, double temperature)
            : this(brand, volumeLiters, temperature, false, DateTime.Today, 3)
        {
        }

  
        public Freezer(string brand, int volumeLiters, double temperature, bool isNoFrost)
            : this(brand, volumeLiters, temperature, isNoFrost, DateTime.Today, 3)
        {
        }

   
        public Freezer(string brand, int volumeLiters, double temperature,
                       bool isNoFrost, DateTime productionDate, int drawersCount)
        {
            _brand = string.IsNullOrWhiteSpace(brand) ? _defaultBrand : brand;
            _volumeLiters = volumeLiters > 0 ? volumeLiters : 100;
            _temperature = ClampTemperature(temperature);
            _isNoFrost = isNoFrost;
            _productionDate = productionDate;
            _drawersCount = drawersCount > 0 ? drawersCount : 1;

            _createdCount++;
        }
    }
}
