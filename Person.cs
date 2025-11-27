using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftwareForConstructionCompany
{
    internal class Person
    {
        public string FullName { get; set; }
        public string Passport { get; set; }
        public Person(string fullName, string passport)
        {
            this.FullName = fullName;
            this.Passport = passport;
        }      
    }
}
