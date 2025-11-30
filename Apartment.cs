using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftwareForConstructionCompany
{
    internal class Apartment
    {
        public int Number {  get; set; }
        public double Area { get; set; }
        public Person Person { get; set; }
        public Apartment(int number, double area) 
        { 
            this.Number = number; 
            this.Area = 0;
            this.Person = null;
        }
    }
}
