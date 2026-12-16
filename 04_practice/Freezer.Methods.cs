using System;

namespace FreezerApp
{

    public partial class Freezer
    {

        public string Brand => _brand;
        public int VolumeLiters => _volumeLiters;
        public double Temperature => _temperature;
        public bool IsNoFrost => _isNoFrost;
        public DateTime ProductionDate => _productionDate;
        public int DrawersCount => _drawersCount;

        public static int CreatedCount => _createdCount;
        public static double MinAllowedTemp => _minAllowedTemp;
        public static double MaxAllowedTemp => _maxAllowedTemp;

        private static double ClampTemperature(double value)
        {
            if (value < _minAllowedTemp) return _minAllowedTemp;
            if (value > _maxAllowedTemp) return _maxAllowedTemp;
            return value;
        }


        public void SetTemperature(double temperature)
        {
            _temperature = ClampTemperature(temperature);
        }


        public int GetAgeInYears()
        {
            int age = DateTime.Today.Year - _productionDate.Year;
            if (_productionDate.Date > DateTime.Today.AddYears(-age)) age--;
            return age < 0 ? 0 : age;
        }

   
        public double GetVolumePerDrawer()
        {
            return (double)_volumeLiters / _drawersCount;
        }


        public string GetDefrostAdvice()
        {
            return _isNoFrost
                ? "Розморожування не потрібне (No Frost)."
                : "Потрібне ручне розморожування 1-2 рази на рік.";
        }

        public override string ToString()
        {
            return $"Морозильна камера: марка = {_brand}, об'єм = {_volumeLiters} л, " +
                   $"температура = {_temperature:F1} °C, No Frost = {(_isNoFrost ? "так" : "ні")}, " +
                   $"шухляд = {_drawersCount}, виготовлено = {_productionDate:dd.MM.yyyy} " +
                   $"(вік: {GetAgeInYears()} р.)";
        }
    }
}
