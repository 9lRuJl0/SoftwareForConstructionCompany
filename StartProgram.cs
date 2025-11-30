using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SoftwareForConstructionCompany
{
    internal class StartProgram
    {

        public StartProgram()
        {
            ApartmentsService apartmentsService = new ApartmentsService();

            apartmentsService.ApartmentsList();

            while (true)
            {
                Console.WriteLine("=== Меню строительной компании ===");
                Console.WriteLine();

                Console.WriteLine("1. - Показать наличие всех квартир");
                Console.WriteLine();

                Console.WriteLine("2. - Показать количество занятых квартир");
                Console.WriteLine();

                Console.WriteLine("3. - Показать количество свободных квартир");
                Console.WriteLine();

                Console.WriteLine("4. - Добавить квартиру");
                Console.WriteLine();

                Console.WriteLine("5. - Удалить квартиру");
                Console.WriteLine();

                Console.WriteLine("6. - Заcелить жильца");
                Console.WriteLine();

                Console.WriteLine("7. - Выселить жильца");
                Console.WriteLine();

                Console.WriteLine("0 - выход");
                Console.WriteLine();

                Console.WriteLine("Выберите пункт меню: ");
                Console.WriteLine();

                string read = Console.ReadLine();

                switch (read)
                {
                    case "1":
                        apartmentsService.ApartmentsList();
                        break;

                    case "2":                       
                        apartmentsService.ShowWorkApartments();
                        break;

                    case "3":
                        apartmentsService.ShowFreeApartments(); 
                        break;

                    case "4":
                        apartmentsService.AddApartments();  
                        break;

                    case "5":
                        apartmentsService.RemoveApartments();   
                        break;

                    case "6":
                        apartmentsService.AddPerson();  
                        break;

                    case "7":
                        apartmentsService.RemovePerson();
                        break;

                    case "0":

                        Console.WriteLine("Выход из программы");
                        return;

                    default:

                        Console.WriteLine("Неизвестная команда. Попробуйте ещё раз.");
                        break;
                }

                Console.WriteLine();
                Console.WriteLine("Нажмите любую клавишу, чтобы вернуться в меню...");
               
                Console.ReadKey();
            }

        }
    }
}
