namespace labTumakov14.Attributes
{
    [AttributeUsage(AttributeTargets.Class)]
    public class BuildingDeveloperInfoAttribute : Attribute
    {
        #region Свойства
        public string DeveloperName { get; private set; }
        public string Organization { get; private set; }

        #endregion

        #region Конструкторы
        public BuildingDeveloperInfoAttribute( string developerName, string organization)
        {
            DeveloperName = developerName;
            Organization = organization;
        }

        #endregion
    }
}