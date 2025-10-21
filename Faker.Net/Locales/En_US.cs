namespace Faker.Locales
{
    [Locale(LocaleType.en)]
    internal class En
    {
        public virtual string[] DomainSuffix
        {
            get
            {
                return new[] {
                    "com",
                    "net",
                    "org"
                };
            }
        }

        public virtual string[] Title { get { return new string[] { }; } }
        public virtual string[] FirstName { get { return new string[] { }; } }
        public virtual string[] LastName { get { return new string[] { }; } }
        public virtual string[] NamePrefix { get { return new string[] { }; } }
        public virtual string[] NameFormat { get { return new string[] { }; } }
        public virtual string[] CityPrefix { get { return new string[] { }; } }
        public virtual string[] Country { get { return new string[] { }; } }
        public virtual string[] BuildingNumberFormat { get { return new string[] { }; } }
        public virtual string[] StreetSuffix { get { return new string[] { }; } }
        public virtual string[] SecondaryStreetNameFormat { get { return new string[] { }; } }
        public virtual string[] SecondaryStreetName { get { return new string[] { }; } }
        public virtual string[] StreetNameFormat { get { return new string[] { }; } }
        public virtual string[] StreetAddressFormat { get { return new string[] { }; } }
        public virtual string[] PostCode { get { return new string[] { }; } }
        public virtual string[] State { get { return new string[] { }; } }
        public virtual string[] StateAbbr { get { return new string[] { }; } }
        public virtual string[] TimeZone { get { return new string[] { }; } }
        public virtual string[] CityNameFormat { get { return new string[] { }; } }
        public virtual string[] CompanySuffix { get { return new string[] { }; } }
        public virtual string[] CompanyNoun { get { return new string[] { }; } }
    }

    [Locale(LocaleType.en_US)]
    internal class En_US : En
    {
        public override string[] DomainSuffix
        {
            get
            {
                return new[] {
                                    "com",
                                    "us",
                                    "biz",
                                    "info",
                                    "name",
                                    "net",
                                    "org"

                };
            }
        }
    }
}
