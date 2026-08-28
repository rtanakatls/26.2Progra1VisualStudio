using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp16
{
    internal class Menu
    {
        private List<Person> people;
        public void Execute()
        {
            people = new List<Person>();
            Console.WriteLine("Vamos a crear una nueva persona:");
            CreatePerson();
        }

        private void CreatePerson()
        {
            Person p = new Person(GetName(), GetAge());
            people.Add(p);
        }
        private void CreateStudent()
        {
            Student s = new Student(GetName(), GetAge());
            people.Add(s);
        }

        private string GetName()
        {
            string name = "";
            while (name.Length == 0)
            {
                Console.WriteLine("Introduce el nombre de la persona:");
                name = Console.ReadLine();
                if (name.Length == 0)
                {
                    Console.WriteLine("El nombre no puede estar vacío.");
                }
            }
            return name;
        }

        private int GetAge()
        {
            int age = 0;
            while (age <= 0)
            {
                Console.WriteLine("Introduce la edad de la persona:");
                age = int.Parse(Console.ReadLine());
                if (age <= 0)
                {
                    Console.WriteLine("La edad debe ser positiva");
                }
            }
            return age;
        }
    }
}
