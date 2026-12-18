using System;
using System.Collections.Generic;

namespace ExampleProj
{
    class Person
    {
        public string Name { get; set; } = string.Empty;
        public int Age;
    }
    public class Program
    {
        public static void Main(string[] args)
        {
            List<Person> people = new List<Person>()
            {
                new Person() {Name = "John", Age = 30},
                new Person() {Name = "Mike", Age = 27},
                new Person() {Name = "Sarah", Age = 25},
                new Person() {Name = "Mary", Age = 32},

            };

            int oldestPersonAge = people.Select(x => x.Age).Max();
            Console.WriteLine(oldestPersonAge);
        }
    }
}