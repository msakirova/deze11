namespace labTumakov14.Attributes
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
    public class DeveloperInfoAttribute : System.Attribute
    {
        #region Свойства
        public string DeveloperName { get; private set; }
        public string DevelopmentDate { get; private set; }

        #endregion

        #region Конструкторы

        /// <summary>
        /// Создает атрибут с именем разработчика
        /// </summary>
        public DeveloperInfoAttribute(string developerName)
        {
            DeveloperName = developerName;
            DevelopmentDate = "Не указана";
        }

        /// <summary>
        /// Создает атрибут с именем разработчика и датой
        /// </summary>
        public DeveloperInfoAttribute(string developerName, string developmentDate)
        {
            DeveloperName = developerName;
            DevelopmentDate = developmentDate;
        }

        #endregion
    }
}