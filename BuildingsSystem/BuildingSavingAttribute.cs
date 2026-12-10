namespace BankSystem
{
    [AttributeUsage(AttributeTargets.All, AllowMultiple = true)]
    public class BuildingSavingAttribute : Attribute
    {
        public string DeveloperName { get; }
        public string OrganizationName { get; }

        public BuildingSavingAttribute(string developerName, string organizationName)
        {
            DeveloperName = developerName;
            OrganizationName = organizationName;
        }
    }
}
