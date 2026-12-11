using labTumakov14.Attributes;

namespace Tumakov14.Class
{
    /// <summary>
    /// Представляет рациональное число.
    /// </summary>
    [DeveloperInfo("Миляуша Шакирова")]
    [DeveloperInfo("Миляуша Шакирова", "09.12.2026")]
    public class RationalNumber
    {
        private int _numerator;
        private int _denominator;

        #region Свойства
        public int Numerator { get { return _numerator; } }
        public int Denominator { get { return _denominator; } }

        #endregion

        #region Конструкторы

        public RationalNumber(int numerator, int denominator)
        {
            if (denominator == 0)
                throw new ArgumentException("Знаменатель не может быть равен нулю");

            if (denominator < 0)
            {
                numerator = -numerator;
                denominator = -denominator;
            }

            _numerator = numerator;
            _denominator = denominator;

            ReduceFraction();
        }

        #endregion

        #region Методы

        /// <summary>
        /// Сокращает рациональное число
        /// </summary>
        public void ReduceFraction()
        {
            int firstNumber = Math.Abs(_numerator);
            int secondNumber = _denominator;

            while (secondNumber != 0)
            {
                int remainder = firstNumber % secondNumber;
                firstNumber = secondNumber;
                secondNumber = remainder;
            }

            if (firstNumber != 0)
            {
                _numerator /= firstNumber;
                _denominator /= firstNumber;
            }
        }

        /// <summary>
        /// Преобразует рациональное число в строку
        /// </summary>
        public override string ToString()
        {
            return $"{_numerator}/{_denominator}";
        }

        #endregion
    }
}