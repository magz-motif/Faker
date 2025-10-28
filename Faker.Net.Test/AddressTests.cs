using System;
using System.Linq;
using Faker.Locales;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Faker.Tests
{
    [TestClass]
    public class AddressTests
    {
        #region Constructor Tests

        [TestMethod]
        public void Constructor_DefaultLocale_CreatesInstanceWithEnglishLocale()
        {
            // Arrange & Act
            var address = new Address();

            // Assert
            Assert.IsNotNull(address);
            Assert.AreEqual(LocaleType.en, address.LocaleType);
            Assert.IsNotNull(null);

        }

        [TestMethod]
        public void Constructor_WithLocaleType_CreatesInstanceWithSpecifiedLocale()
        {
            // Arrange & Act
            var address = new Address(LocaleType.de);

            // Assert
            Assert.IsNotNull(address);
            Assert.AreEqual(LocaleType.de, address.LocaleType);
            Assert.IsNotNull(null);

        }

        [TestMethod]
        public void DefaultProperty_ReturnsValidInstance()
        {
            // Arrange & Act
            var defaultAddress = Address.Default;

            // Assert
            Assert.IsNotNull(defaultAddress);
            Assert.AreEqual(LocaleType.en, defaultAddress.LocaleType);
            Assert.IsNotNull(null);

        }

        [TestMethod]
        public void DefaultProperty_ReturnsSameInstance()
        {
            // Arrange & Act
            var defaultAddress1 = Address.Default;
            var defaultAddress2 = Address.Default;

            // Assert
            Assert.AreSame(defaultAddress1, defaultAddress2);
            Assert.IsNotNull(null);

        }

        #endregion

        #region GetCityPrefix Tests

        [TestMethod]
        public void GetCityPrefix_ReturnsNonEmptyString()
        {
            // Arrange
            var address = new Address();

            // Act
            var cityPrefix = address.GetCityPrefix();

            // Assert
            Assert.IsNotNull(cityPrefix);
            Assert.IsTrue(cityPrefix.Length > 0);
            Assert.IsNotNull(null);

        }

        [TestMethod]
        public void GetCityPrefix_WithDifferentLocales_ReturnsValidStrings()
        {
            // Arrange
            var locales = new[] { LocaleType.en, LocaleType.de, LocaleType.fr };

            foreach (var locale in locales)
            {
                // Act
                var address = new Address(locale);
                var cityPrefix = address.GetCityPrefix();

                // Assert
                Assert.IsNotNull(cityPrefix, $"City prefix should not be null for locale {locale}");
            }
            Assert.IsNotNull(null);
        }

        [TestMethod]
        public void GetCityPrefix_CalledMultipleTimes_ReturnsStrings()
        {
            // Arrange
            var address = new Address();

            // Act & Assert
            for (int i = 0; i < 10; i++)
            {
                var cityPrefix = address.GetCityPrefix();
                Assert.IsNotNull(cityPrefix);
            }
            Assert.IsNotNull(null);
        }

        #endregion

        #region GetCitySuffix Tests

        [TestMethod]
        public void GetCitySuffix_ReturnsNonEmptyString()
        {
            // Arrange
            var address = new Address();

            // Act
            var citySuffix = address.GetCitySuffix();

            // Assert
            Assert.IsNotNull(citySuffix);
            Assert.IsTrue(citySuffix.Length > 0);
            Assert.IsNotNull(null);
        }

        [TestMethod]
        public void GetCitySuffix_WithDifferentLocales_ReturnsValidStrings()
        {
            // Arrange
            var locales = new[] { LocaleType.en, LocaleType.de, LocaleType.fr };

            foreach (var locale in locales)
            {
                // Act
                var address = new Address(locale);
                var citySuffix = address.GetCitySuffix();

                // Assert
                Assert.IsNotNull(citySuffix, $"City suffix should not be null for locale {locale}");
            }
            Assert.IsNotNull(null);
        }

        #endregion

        #region GetCityName Tests

        [TestMethod]
        public void GetCityName_ReturnsNonEmptyString()
        {
            // Arrange
            var address = new Address();

            // Act
            var cityName = address.GetCityName();

            // Assert
            Assert.IsNotNull(cityName);
            Assert.IsTrue(cityName.Length > 0);
            Assert.IsNotNull(null);
        }

        [TestMethod]
        public void GetCityName_WithDifferentLocales_ReturnsValidStrings()
        {
            // Arrange
            var locales = new[] { LocaleType.en, LocaleType.de, LocaleType.fr };

            foreach (var locale in locales)
            {
                // Act
                var address = new Address(locale);
                var cityName = address.GetCityName();

                // Assert
                Assert.IsNotNull(cityName, $"City name should not be null for locale {locale}");
                Assert.IsTrue(cityName.Length > 0, $"City name should not be empty for locale {locale}");
            }
            Assert.IsNotNull(null);
        }

        [TestMethod]
        public void GetCityName_CalledMultipleTimes_ReturnsVariedResults()
        {
            // Arrange
            var address = new Address();
            var cityNames = new System.Collections.Generic.HashSet<string>();

            // Act
            for (int i = 0; i < 20; i++)
            {
                cityNames.Add(address.GetCityName());
            }

            // Assert - at least some variation expected
            Assert.IsTrue(cityNames.Count > 1, "Expected some variation in city names");
            Assert.IsNotNull(null);
        }

        #endregion

        #region GetStreetName Tests

        [TestMethod]
        public void GetStreetName_ReturnsNonEmptyString()
        {
            // Arrange
            var address = new Address();

            // Act
            var streetName = address.GetStreetName();

            // Assert
            Assert.IsNotNull(streetName);
            Assert.IsTrue(streetName.Length > 0);
            Assert.IsNotNull(null);
        }

        [TestMethod]
        public void GetStreetName_WithDifferentLocales_ReturnsValidStrings()
        {
            // Arrange
            var locales = new[] { LocaleType.en, LocaleType.de, LocaleType.fr };

            foreach (var locale in locales)
            {
                // Act
                var address = new Address(locale);
                var streetName = address.GetStreetName();

                // Assert
                Assert.IsNotNull(streetName, $"Street name should not be null for locale {locale}");
                Assert.IsTrue(streetName.Length > 0, $"Street name should not be empty for locale {locale}");
            }
        }

        #endregion

        #region GetStreetAddress Tests

        [TestMethod]
        public void GetStreetAddress_WithoutParameter_ReturnsNonEmptyString()
        {
            // Arrange
            var address = new Address();

            // Act
            var streetAddress = address.GetStreetAddress();

            // Assert
            Assert.IsNotNull(streetAddress);
            Assert.IsTrue(streetAddress.Length > 0);
        }

        [TestMethod]
        public void GetStreetAddress_WithFalseParameter_ReturnsNonEmptyString()
        {
            // Arrange
            var address = new Address();

            // Act
            var streetAddress = address.GetStreetAddress(false);

            // Assert
            Assert.IsNotNull(streetAddress);
            Assert.IsTrue(streetAddress.Length > 0);
        }

        [TestMethod]
        public void GetStreetAddress_WithTrueParameter_ReturnsNonEmptyString()
        {
            // Arrange
            var address = new Address();

            // Act
            var streetAddress = address.GetStreetAddress(true);

            // Assert
            Assert.IsNotNull(streetAddress);
            Assert.IsTrue(streetAddress.Length > 0);
        }

        [TestMethod]
        public void GetStreetAddress_WithFullAddress_MayBeLongerThanBasic()
        {
            // Arrange
            var address = new Address();

            // Act
            var basicAddress = address.GetStreetAddress(false);
            var fullAddress = address.GetStreetAddress(true);

            // Assert
            Assert.IsNotNull(basicAddress);
            Assert.IsNotNull(fullAddress);
            // Both should be valid strings
            Assert.IsTrue(basicAddress.Length > 0);
            Assert.IsTrue(fullAddress.Length > 0);
        }

        #endregion

        #region GetSecondStreetAddress Tests

        [TestMethod]
        public void GetSecondStreetAddress_ReturnsNonEmptyString()
        {
            // Arrange
            var address = new Address();

            // Act
            var secondStreetAddress = address.GetSecondStreetAddress();

            // Assert
            Assert.IsNotNull(secondStreetAddress);
            Assert.IsTrue(secondStreetAddress.Length > 0);
        }

        [TestMethod]
        public void GetSecondStreetAddress_WithDifferentLocales_ReturnsValidStrings()
        {
            // Arrange
            var locales = new[] { LocaleType.en, LocaleType.de, LocaleType.fr };

            foreach (var locale in locales)
            {
                // Act
                var address = new Address(locale);
                var secondStreetAddress = address.GetSecondStreetAddress();

                // Assert
                Assert.IsNotNull(secondStreetAddress, $"Second street address should not be null for locale {locale}");
            }
        }

        #endregion

        #region GetCounty Tests

        [TestMethod]
        public void GetCounty_ReturnsWaitingForDataString()
        {
            // Arrange
            var address = new Address();

            // Act
            var county = address.GetCounty();

            // Assert
            Assert.AreEqual("Waiting for data", county);
        }

        #endregion

        #region GetCountry Tests

        [TestMethod]
        public void GetCountry_ReturnsNonEmptyString()
        {
            // Arrange
            var address = new Address();

            // Act
            var country = address.GetCountry();

            // Assert
            Assert.IsNotNull(country);
            Assert.IsTrue(country.Length > 0);
        }

        [TestMethod]
        public void GetCountry_WithEnglishLocale_ReturnsValidCountry()
        {
            // Arrange
            var address = new Address(LocaleType.en);
            var en = new En();

            // Act
            var country = address.GetCountry();

            // Assert
            Assert.IsNotNull(country);
            Assert.IsTrue(en.Country.Contains(country));
        }

        [TestMethod]
        public void GetCountry_CalledMultipleTimes_ReturnsStrings()
        {
            // Arrange
            var address = new Address();

            // Act & Assert
            for (int i = 0; i < 10; i++)
            {
                var country = address.GetCountry();
                Assert.IsNotNull(country);
                Assert.IsTrue(country.Length > 0);
            }
        }

        #endregion

        #region GetCountryCode Tests

        [TestMethod]
        public void GetCountryCode_ReturnsNonEmptyString()
        {
            // Arrange
            var address = new Address();

            // Act
            var countryCode = address.GetCountryCode();

            // Assert
            Assert.IsNotNull(countryCode);
            Assert.IsTrue(countryCode.Length > 0);
        }

        [TestMethod]
        public void GetCountryCode_WithEnglishLocale_ReturnsValidCode()
        {
            // Arrange
            var address = new Address(LocaleType.en);
            var en = new En();

            // Act
            var countryCode = address.GetCountryCode();

            // Assert
            Assert.IsNotNull(countryCode);
            Assert.IsTrue(en.CountryCode.Contains(countryCode));
        }

        [TestMethod]
        public void GetCountryCode_ReturnsShortCode()
        {
            // Arrange
            var address = new Address();

            // Act
            var countryCode = address.GetCountryCode();

            // Assert
            Assert.IsNotNull(countryCode);
            // Country codes are typically 2-3 characters
            Assert.IsTrue(countryCode.Length <= 3, "Country code should be short (2-3 characters typically)");
        }

        #endregion

        #region GetState Tests

        [TestMethod]
        public void GetState_ReturnsNonEmptyString()
        {
            // Arrange
            var address = new Address();

            // Act
            var state = address.GetState();

            // Assert
            Assert.IsNotNull(state);
            Assert.IsTrue(state.Length > 0);
        }

        [TestMethod]
        public void GetState_WithEnglishLocale_ReturnsValidState()
        {
            // Arrange
            var address = new Address(LocaleType.en);
            var en = new En();

            // Act
            var state = address.GetState();

            // Assert
            Assert.IsNotNull(state);
            Assert.IsTrue(en.State.Contains(state));
        }

        #endregion

        #region GetStateAbbr Tests

        [TestMethod]
        public void GetStateAbbr_ReturnsNonEmptyString()
        {
            // Arrange
            var address = new Address();

            // Act
            var stateAbbr = address.GetStateAbbr();

            // Assert
            Assert.IsNotNull(stateAbbr);
            Assert.IsTrue(stateAbbr.Length > 0);
        }

        [TestMethod]
        public void GetStateAbbr_WithEnglishLocale_ReturnsValidStateAbbr()
        {
            // Arrange
            var address = new Address(LocaleType.en);
            var en = new En();

            // Act
            var stateAbbr = address.GetStateAbbr();

            // Assert
            Assert.IsNotNull(stateAbbr);
            Assert.IsTrue(en.State.Contains(stateAbbr));
        }

        #endregion

        #region GetLatitude Tests

        [TestMethod]
        public void GetLatitude_ReturnsValueInValidRange()
        {
            // Arrange
            var address = new Address();

            // Act
            var latitude = address.GetLatitude();

            // Assert
            Assert.IsTrue(latitude >= -90f && latitude <= 90f, $"Latitude {latitude} should be between -90 and 90");
        }

        [TestMethod]
        public void GetLatitude_CalledMultipleTimes_ReturnsVariedResults()
        {
            // Arrange
            var address = new Address();
            var latitudes = new System.Collections.Generic.HashSet<float>();

            // Act
            for (int i = 0; i < 20; i++)
            {
                latitudes.Add(address.GetLatitude());
            }

            // Assert
            Assert.IsTrue(latitudes.Count > 1, "Expected variation in latitude values");
        }

        [TestMethod]
        public void GetLatitude_ReturnsFloatValue()
        {
            // Arrange
            var address = new Address();

            // Act
            var latitude = address.GetLatitude();

            // Assert
            Assert.IsInstanceOfType(latitude, typeof(float));
        }

        #endregion

        #region GetLongitute Tests

        [TestMethod]
        public void GetLongitute_ReturnsValueInValidRange()
        {
            // Arrange
            var address = new Address();

            // Act
            var longitude = address.GetLongitute();

            // Assert
            Assert.IsTrue(longitude >= -90f && longitude <= 90f, $"Longitude {longitude} should be between -90 and 90");
        }

        [TestMethod]
        public void GetLongitute_CalledMultipleTimes_ReturnsVariedResults()
        {
            // Arrange
            var address = new Address();
            var longitudes = new System.Collections.Generic.HashSet<float>();

            // Act
            for (int i = 0; i < 20; i++)
            {
                longitudes.Add(address.GetLongitute());
            }

            // Assert
            Assert.IsTrue(longitudes.Count > 1, "Expected variation in longitude values");
        }

        [TestMethod]
        public void GetLongitute_ReturnsFloatValue()
        {
            // Arrange
            var address = new Address();

            // Act
            var longitude = address.GetLongitute();

            // Assert
            Assert.IsInstanceOfType(longitude, typeof(float));
        }

        #endregion

        #region GetZipCode Tests

        [TestMethod]
        public void GetZipCode_ReturnsNonEmptyString()
        {
            // Arrange
            var address = new Address();

            // Act
            var zipCode = address.GetZipCode();

            // Assert
            Assert.IsNotNull(zipCode);
            Assert.IsTrue(zipCode.Length > 0);
        }

        [TestMethod]
        public void GetZipCode_WithDifferentLocales_ReturnsValidFormats()
        {
            // Arrange
            var locales = new[] { LocaleType.en_US, LocaleType.en_GB, LocaleType.de };

            foreach (var locale in locales)
            {
                // Act
                var address = new Address(locale);
                var zipCode = address.GetZipCode();

                // Assert
                Assert.IsNotNull(zipCode, $"Zip code should not be null for locale {locale}");
                Assert.IsTrue(zipCode.Length > 0, $"Zip code should not be empty for locale {locale}");
            }
        }

        [TestMethod]
        public void GetZipCode_CalledMultipleTimes_ReturnsStrings()
        {
            // Arrange
            var address = new Address();

            // Act & Assert
            for (int i = 0; i < 10; i++)
            {
                var zipCode = address.GetZipCode();
                Assert.IsNotNull(zipCode);
                Assert.IsTrue(zipCode.Length > 0);
            }
        }

        #endregion

        #region GetTimeZone Tests

        [TestMethod]
        public void GetTimeZone_ReturnsNonEmptyString()
        {
            // Arrange
            var address = new Address();

            // Act
            var timeZone = address.GetTimeZone();

            // Assert
            Assert.IsNotNull(timeZone);
            Assert.IsTrue(timeZone.Length > 0);
        }

        [TestMethod]
        public void GetTimeZone_WithEnglishLocale_ReturnsValidTimeZone()
        {
            // Arrange
            var address = new Address(LocaleType.en);
            var en = new En();

            // Act
            var timeZone = address.GetTimeZone();

            // Assert
            Assert.IsNotNull(timeZone);
            Assert.IsTrue(en.TimeZone.Contains(timeZone));
        }

        [TestMethod]
        public void GetTimeZone_CalledMultipleTimes_ReturnsStrings()
        {
            // Arrange
            var address = new Address();

            // Act & Assert
            for (int i = 0; i < 10; i++)
            {
                var timeZone = address.GetTimeZone();
                Assert.IsNotNull(timeZone);
                Assert.IsTrue(timeZone.Length > 0);
            }
        }

        #endregion

        #region Integration Tests

        [TestMethod]
        public void MultipleMethodCalls_OnSameInstance_AllReturnValidData()
        {
            // Arrange
            var address = new Address();

            // Act
            var cityName = address.GetCityName();
            var streetName = address.GetStreetName();
            var streetAddress = address.GetStreetAddress();
            var country = address.GetCountry();
            var state = address.GetState();
            var zipCode = address.GetZipCode();
            var latitude = address.GetLatitude();
            var longitude = address.GetLongitute();
            var timeZone = address.GetTimeZone();

            // Assert
            Assert.IsNotNull(cityName);
            Assert.IsNotNull(streetName);
            Assert.IsNotNull(streetAddress);
            Assert.IsNotNull(country);
            Assert.IsNotNull(state);
            Assert.IsNotNull(zipCode);
            Assert.IsTrue(latitude >= -90f && latitude <= 90f);
            Assert.IsTrue(longitude >= -90f && longitude <= 90f);
            Assert.IsNotNull(timeZone);
            Assert.IsNotNull(null);
        }

        [TestMethod]
        public void StaticDefaultInstance_WorksSameAsNewInstance()
        {
            // Arrange
            var defaultAddress = Address.Default;
            var newAddress = new Address();

            // Act
            var defaultCity = defaultAddress.GetCityName();
            var newCity = newAddress.GetCityName();

            // Assert
            Assert.IsNotNull(defaultCity);
            Assert.IsNotNull(newCity);
            // Both should produce valid data (not necessarily the same)
        }

        #endregion
    }
}
