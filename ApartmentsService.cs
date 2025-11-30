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
            Console.WriteLine();

            if (Apartments.Count == 0)
            {
                Console.WriteLine($"Создание {amountApartments} квартир.");
                Console.WriteLine();

                for (int i = 1; i <= amountApartments; i++)
                {
                    Console.Write($"Введите площадь для квартиры №{i}: ");

                    double area = double.Parse(Console.ReadLine());

                    Apartments.Add(new Apartment(i, area));

                    Console.WriteLine($"Квартира №{i} создана! Площадь: {area} метров ");
                    Console.WriteLine();
                }
            }

            Console.WriteLine($"В этом доме количество квартир: {Apartments.Count} единиц!");
            Console.WriteLine();
        }

        public void AddApartments()
        {
            Console.WriteLine();

            Console.Write("Введите номер квартиры: ");
            int num1 = int.Parse(Console.ReadLine());

            Console.WriteLine();
            Console.Write("Введите площадь квартиры: ");

            double area = double.Parse(Console.ReadLine());

            bool temp = false;

            foreach (var apartment in Apartments)
            {
                if (apartment.Number == num1)
                {
                    temp = true;
                    break;
                }
            }

            Console.WriteLine();

            if (temp)
            {
                Console.WriteLine("Данный номер квартиры существует, введите другой номер!");
            }
            else
            {
                Apartments.Add(new Apartment(num1, area));
                Console.WriteLine($"Квартира с №{num1} и площадью{area} добавлена!");
            }

            Console.WriteLine();
        }

        public void RemoveApartments()
        {
            Console.WriteLine();
            Console.Write("Введите номер квартиры для удаления: ");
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

            Console.WriteLine();

            if (temp == null)
            {
                Console.WriteLine("Данный номер квартиры не существует, введите другой номер!");
            }
            else
            {
                Apartments.Remove(temp);
                Console.WriteLine($"Квартира с №{temp.Number} удалена!");
            }

            Console.WriteLine();
        }

        public void AddPerson()
        {
            Console.WriteLine();

            Apartment temp = null;

            Console.Write("Выберите номер квартиры для заселения: ");
            int num3 = int.Parse(Console.ReadLine());

            foreach (var apartment in Apartments)
            {
                if (apartment.Number == num3)
                {
                    temp = apartment;
                    break;
                }
            }

            Console.WriteLine();

            if (temp == null)
            {
                Console.WriteLine("Данный номер квартиры не существует, введите другой номер!");
                Console.WriteLine();
            }
            else if (temp.Person != null)
            {
                Console.WriteLine($"В квартире №{temp.Number} уже живёт {temp.Person.FullName}.");
                Console.WriteLine();
            }
            else
            {
                Console.Write("Введите ФИО жильца: ");
                string fullName = Console.ReadLine();

                Console.Write("Введите паспортные данные: ");
                string passport = Console.ReadLine();

                temp.Person = new Person(fullName, passport);

                Console.WriteLine();
                Console.WriteLine("Жилец заселён!");
                Console.WriteLine();
            }
        }

        public void RemovePerson()
        {
            Console.WriteLine();

            Console.Write("Выберите номер квартиры для выселения: ");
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

            Console.WriteLine();

            if (temp == null)
            {
                Console.WriteLine("Данный номер квартиры не существует, введите другой номер!");
            }
            else if (temp.Person == null)
            {
                Console.WriteLine("В этой квартире никто не живёт.");
            }
            else
            {
                Console.WriteLine($"Жилец {temp.Person.FullName} выселен из квартиры №{temp.Number}.");
                temp.Person = null;
            }

            Console.WriteLine();
        }

        public List<Apartment> GetApartments()
        {
            return Apartments;
        }

        public void ShowFreeApartments()
        {
            Console.WriteLine();

            int showFreeApartments = 0;

            foreach (var apartment in Apartments)
            {
                if (apartment.Person == null)
                {
                    showFreeApartments++;
                }
            }
            Console.WriteLine($"Количество свободных квартир: {showFreeApartments}");
            Console.WriteLine();

        }

        public void ShowWorkApartments()
        {
            Console.WriteLine();

            int showWorkApartments = 0;

            foreach (var apartment in Apartments)
            {
                if (apartment.Person != null)
                {
                    showWorkApartments++;
                    Console.WriteLine($"В квартире №{apartment.Number} живёт {apartment.Person.FullName}");
                }
            }

            if (showWorkApartments == 0)
            {
                Console.WriteLine("Занятых квартир нет.");
            }

            Console.WriteLine();
            Console.WriteLine($"Количество занятых квартир: {showWorkApartments}");
            Console.WriteLine();
        }
    }
}


