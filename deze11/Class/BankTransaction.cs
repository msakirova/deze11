namespace labTumakov14.Class
{
    public class BankTransaction
    {
        private readonly DateTime _date;
        private readonly decimal _amount;

        #region Свойства
        public DateTime Date { get { return _date; } }
        public decimal Amount { get { return _amount; } }
        #endregion

        #region Конструкторы
        public BankTransaction(decimal amount)
        {
            _date = DateTime.Now;
            _amount = amount;
        }

        #endregion
    }
}