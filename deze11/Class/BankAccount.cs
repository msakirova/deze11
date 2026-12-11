using labTumakov14.Enums;

namespace labTumakov14.Class
{
    public class BankAccount
    {
        private static int _lastAccountNumber = 0;
        private int _accountNumber;
        private decimal _balance;
        private BankAccountType _accountType;
        private string _holder;
        private Queue<BankTransaction> _transactions;

        #region Свойства
        public int AccountNumber { get { return _accountNumber; } }
        public BankAccountType AccountType { get { return _accountType; } }
        public string Holder
        {
            get { return _holder; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _holder = value;
            }
        }
        public decimal Balance { get { return _balance; } }

        #endregion

        #region Конструкторы

        /// <summary>
        /// Создает банковский счет с начальными значениями
        /// </summary>
        public BankAccount() : this(0, BankAccountType.Дебетовый)
        {
        }

        /// <summary>
        /// Создает счет с указанным баланса
        /// </summary>
        public BankAccount(decimal balance) : this(balance, BankAccountType.Дебетовый)
        {
        }

        /// <summary>
        /// Создает счет указанного типа
        /// </summary>
        public BankAccount(BankAccountType accountType) : this(0, accountType)
        {
        }

        /// <summary>
        /// Создает счет с указанным балансом и типом
        /// </summary>
        public BankAccount(decimal balance, BankAccountType accountType)
        {
            _lastAccountNumber++;
            _accountNumber = _lastAccountNumber;
            _balance = balance;
            _accountType = accountType;
            _holder = "Не указан";
            _transactions = new Queue<BankTransaction>();
        }

        #endregion

        #region Методы

        /// <summary>
        /// Пополняет банковский счет
        /// </summary>
        public void Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Сумма должна быть положительной");
                return;
            }

            _balance += amount;
            _transactions.Enqueue(new BankTransaction(amount));
        }

        /// <summary>
        /// Снимает деньги с банковского счета
        /// </summary>
        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Сумма должна быть положительной");
                return;
            }

            if (amount > _balance)
            {
                Console.WriteLine("Недостаточно средств");
                return;
            }

            _balance -= amount;
            _transactions.Enqueue(new BankTransaction(-amount));
        }

        /// <summary>
        /// Выводит подробную информацию о банковском счете, выполняется только при наличии символа DEBUG_ACCOUNT
        /// </summary>
        [System.Diagnostics.Conditional("DEBUG_ACCOUNT")]
        public void DumpToScreen()
        {
            Console.WriteLine($"Номер счета: {_accountNumber}");
            Console.WriteLine($"Держатель: {_holder}");
            Console.WriteLine($"Тип счета: {_accountType}");
            Console.WriteLine($"Баланс: {_balance}");
            Console.WriteLine($"Количество транзакций: {_transactions.Count}");
        }

        #endregion
    }
}