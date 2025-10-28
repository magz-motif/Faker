namespace Faker.Locales
{
    [Locale(LocaleType.en)]
    internal class En
    {
        public virtual string[] PhoneNumberFormat
        {
            get
            {
                return new string[0]; // Default empty implementation
            }
        }

        public virtual string[] DomainSuffix
        {
            get
            {
                return new string[0]; // Default empty implementation
            }
        }

        public virtual string[] FirstName
        {
            get
            {
                return new string[0]; // Default empty implementation
            }
        }

        public virtual string[] LastName
        {
            get
            {
                return new string[0]; // Default empty implementation
            }
        }

        public virtual string[] State
        {
            get
            {
                return new string[0]; // Default empty implementation
            }
        }

        public virtual string[] StateAbbr
        {
            get
            {
                return new string[0]; // Default empty implementation
            }
        }

        public virtual string[] FreeEmailDomain
        {
            get
            {
                return new string[0]; // Default empty implementation
            }
        }

        public virtual string[] CompanySuffix
        {
            get
            {
                return new string[0]; // Default empty implementation
            }
        }

        public virtual string[] Title
        {
            get
            {
                return new string[0]; // Default empty implementation
            }
        }

        public virtual string[] NamePrefix
        {
            get
            {
                return new string[0]; // Default empty implementation
            }
        }

        public virtual string[] NameFormat
        {
            get
            {
                return new string[0]; // Default empty implementation
            }
        }

        public virtual string[] BuildingNumberFormat
        {
            get
            {
                return new string[0]; // Default empty implementation
            }
        }

        public virtual string[] SecondaryStreetNameFormat
        {
            get
            {
                return new string[0]; // Default empty implementation
            }
        }

        public virtual string[] PostCode
        {
            get
            {
                return new string[0]; // Default empty implementation
            }
        }

        public virtual string[] CityNameFormat
        {
            get
            {
                return new string[0]; // Default empty implementation
            }
        }

        public virtual string[] StreetSuffix
        {
            get
            {
                return new string[0]; // Default empty implementation
            }
        }

        public virtual string[] StreetNameFormat
        {
            get
            {
                return new string[0]; // Default empty implementation
            }
        }
    }

    [Locale(LocaleType.en_GB)]
    internal class En_GB : En
    {
        public override string[] PhoneNumberFormat
        {
            get
            {
                return new[] {
                                    "01#### #####",
                                    "01### ######",
                                    "01#1 ### ####",
                                    "011# ### ####",
                                    "02# #### ####",
                                    "03## ### ####",
                                    "055 #### ####",
                                    "056 #### ####",
                                    "0800 ### ####",
                                    "08## ### ####",
                                    "09## ### ####",
                                    "016977 ####",
                                    "01### #####",
                                    "0500 ######",
                                    "0800 ######"};
            }
        }
    }
}
