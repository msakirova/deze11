using labTumakov14.Attributes;

namespace labTumakov14.Class
{
    [BuildingDeveloperInfo("Миляуша Шакирова", "КФУ")]
    public class Building
    {
        #region Поля

        private static int _lastBuildingNumber = 0;

        private string _buildingNumber;
        private double _height;
        private int _floorCount;
        private int _apartmentCount;
        private int _entranceCount;

        #endregion

        #region Свойства
        public string BuildingNumber { get { return _buildingNumber; } }
        public double Height
        {
            get { return _height; }
            set
            {
                if (value > 0)
                    _height = value;
            }
        }
        public int FloorCount
        {
            get { return _floorCount; }
            set
            {
                if (value > 0)
                    _floorCount = value;
            }
        }

        public int ApartmentCount
        {
            get { return _apartmentCount; }
            set
            {
                if (value > 0)
                    _apartmentCount = value;
            }
        }
        public int EntranceCount
        {
            get { return _entranceCount; }
            set
            {
                if (value > 0)
                    _entranceCount = value;
            }
        }

        #endregion

        #region Конструкторы
        public Building(double height, int floorCount, int apartmentCount, int entranceCount)
        {
            _lastBuildingNumber++;
            _buildingNumber = $"{_lastBuildingNumber:D6}";
            Height = height;
            FloorCount = floorCount;
            ApartmentCount = apartmentCount;
            EntranceCount = entranceCount;
        }

        #endregion
    }
}