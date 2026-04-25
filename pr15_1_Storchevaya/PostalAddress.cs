using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr15_1_Storchevaya
{
    public class PostalAddress
    {
        public string Org;
        public string Street;
        public string Build;
        public string Office;
        public string City;
        public string Region;
        public string Index;
        public string Country;

        public PostalAddress(string org, string street, string build,
                      string office, string city, string region,
                      string index, string country)
        {
            Org = org;
            Street = street;
            Build = build;
            Office = office;
            City = city;
            Region = region;
            Index = index;
            Country = country;
        }

        public override string ToString()
        {
            return Org + ", " + City;
        }

        public string Full()
        {
            return Org + "\n" +
                   Index + ", " + City + ", " + Street + " " + Build;
        }

        public void Change(string field, string newValue)
        {
            switch (field.ToLower())
            {
                case "org": Org = newValue; break;
                case "street": Street = newValue; break;
                case "build": Build = newValue; break;
                case "office": Office = newValue; break;
                case "city": City = newValue; break;
                case "region": Region = newValue; break;
                case "index": Index = newValue; break;
                case "country": Country = newValue; break;
            }
        }
    }
}
