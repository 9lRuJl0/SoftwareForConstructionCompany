using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace SoftwareForConstructionCompany
{
    internal class ApartmentsService
    {
        private List<Apartment> Apartments = new List<Apartment>();

        private int amountApartments = 10;
        public void ApartmentsList()
        {
            if (Apartments.Count == 0)
            {
                for (int i = 1; i <= amountApartments; i++)
                {
                    Apartments.Add(new Apartment(i));
                }
            }
            Console.WriteLine($"В этом доме количество квартир: {Apartments.Count} единиц!");
        }
        public void AddApartments()
        {
            Console.Write("Введите номер квартиры: ");

            int num1 = int.Parse(Console.ReadLine());

            bool temp = false;

            foreach (var apartment in Apartments)
            {
                if (apartment.Number == num1)
                {
                    temp = true;
                    break;
                }
            }
            if (temp)
            {
                Console.WriteLine("Данный номер квартиры существует, введите другой номер! ");
            }
            else
            {
                Apartments.Add(new Apartment(num1));
                Console.WriteLine($"Квартира с №{num1} добавлена! ");
            }

        }
        public void RemoveApartments()
        {
            int num2 = int.Parse(Console.ReadLine());

            Apartment temp = null;

            foreach (var apartment in Apartments)
            {
                if (apartment.Number == num2)
                {
                    temp = apartment;
                    break;
                }
            }

            if (temp == null)
            {
                Console.WriteLine("Данный номер квартиры не существует, введите другой номер! ");
            }
            else
            {
                Apartments.Remove(temp);
                Console.WriteLine($"Квартира с №{temp} удалена! ");
            }
        }


        public void AddPerson()
        {
            Apartment temp = null;

            Console.Write("Выбирете номер квартиры для заселения : ");

            int num3 = int.Parse(Console.ReadLine());

            foreach (var apartment in Apartments)
            {
                if (apartment.Number == num3)
                {
                    temp = apartment;
                    break;
                }
            }
            if (temp == null)
            {
                Console.WriteLine("Данный номер квартиры не существует, введите другой номер! ");
            }
            else
            {
                Console.Write("Введите ФИО жильца: ");
                string fullName = Console.ReadLine();

                Console.Write("Введите паспортные данные: ");
                string passport = Console.ReadLine();

                temp.Person = new Person(fullName, passport);

                Console.WriteLine("Жилец заселен! ");
            }
        }
        public void RemovePerson()
        {
            Console.WriteLine("Выбирете номер квартиры для выселения: ");

            int num4 = int.Parse(Console.ReadLine());

            Apartment temp = null;

            foreach (var apartment in Apartments)
            {
                if (apartment.Number == num4)
                {
                    temp = apartment;
                    break;
                }
            }

            if (temp == null)
            {
                Console.WriteLine("Данный номер квартиры не существует, введите другой номер! ");
            }
            else
            {
                temp.Person = null;
            }
        }
        public List<Apartment> GetApartments()
        {
            return Apartments;
        }
        public void ShowFreeApartments()
        {
            int showFreeApartments = 0;

            foreach (var apartment in Apartments)
            {
                if (apartment.Person == null)
                {
                    showFreeApartments++;
                }
            }
            Console.WriteLine($"Количество свободных квартир: {showFreeApartments} ");

        }
        public void ShowWorkApartments()
        {
            int showWorkApartments = 0;

            foreach (var apartment in Apartments)
            {
                if (apartment.Person != null)
                {
                    showWorkApartments++;

                    Console.WriteLine($"В квартире №{apartment.Number} живет {apartment.Person.FullName} ");

                }
            }
            Console.WriteLine($"Количество занятых квартир: {showWorkApartments} ");
        }
    }

}

