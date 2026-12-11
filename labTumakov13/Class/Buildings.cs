namespace labTumakov13.Class
{
    public class Buildings
    {
        private const int MaxBuildings = 10;
        private Building[] _buildings;


        #region Конструктор
        public Buildings()
        {
            _buildings = new Building[MaxBuildings];
        }

        #endregion

        #region Индексатор

        /// <summary>
        /// Возвращает или изменяет здание по его индексу
        /// </summary>
        public Building this[int index]
        {
            get
            {
                if (index < 0 || index >= _buildings.Length)
                    throw new IndexOutOfRangeException("Неверный номер здания");

                return _buildings[index];
            }
            set
            {
                if (index < 0 || index >= _buildings.Length)
                    throw new IndexOutOfRangeException("Неверный номер здания.");

                _buildings[index] = value;
            }
        }

        #endregion
    }
}