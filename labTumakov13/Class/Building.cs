namespace labTumakov13.Class
{
    public class Building
    {
        private static int _lastBuildingNumber = 0;

        private string _buildingNumber;
        private double _height;
        private int _floorCount;
        private int _apartmentCount;
        private int _entranceCount;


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

        #region Методы

        /// <summary>
        /// Вычисляет высоту одного этажа
        /// </summary>
        public double CalculateFloorHeight()
        {
            return _height / _floorCount;
        }

        /// <summary>
        /// Вычисляет количество квартир в одном подъезде
        /// </summary>
        public int CalculateApartmentsPerEntrance()
        {
            return _apartmentCount / _entranceCount;
        }

        /// <summary>
        /// Вычисляет количество квартир на одном этаже
        /// </summary>
        public int CalculateApartmentsPerFloor()
        {
            return _apartmentCount / _floorCount;
        }

        /// <summary>
        /// Вычисляет количество квартир на этаже одного подъезда
        /// </summary>
        public int CalculateApartmentsPerEntranceFloor()
        {
            return _apartmentCount / (_entranceCount * _floorCount);
        }

        /// <summary>
        /// Выводит информацию о здании
        /// </summary>
        public void PrintInformation()
        {
            Console.WriteLine($"Номер здания: {_buildingNumber}");
            Console.WriteLine($"Высота: {_height}");
            Console.WriteLine($"Количество этажей: {_floorCount}");
            Console.WriteLine($"Количество квартир: {_apartmentCount}");
            Console.WriteLine($"Количество подъездов: {_entranceCount}");
            Console.WriteLine($"Высота этажа: {CalculateFloorHeight()}");
            Console.WriteLine($"Квартир в подъезде: {CalculateApartmentsPerEntrance()}");
            Console.WriteLine($"Квартир на этаже: {CalculateApartmentsPerFloor()}");
            Console.WriteLine($"Квартир на этаже подъезда: {CalculateApartmentsPerEntranceFloor()}");
        }

        #endregion
    }
}