using System;

namespace Lab10
{
    class Program
    {
        static void Main(string[] args)
        {
            Dog myDog = new Dog("Шарик", "Овчарка", 2.5f);
            Console.WriteLine("Кличка: " + myDog.name);
            Console.WriteLine("Порода: " + myDog.breed);
            Console.WriteLine("Возраст: " + myDog.age);

            Console.ReadKey();
        }
    }
}