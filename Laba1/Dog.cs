using System;

namespace Lab10
{
    class Dog
    {
        public string name;   // кличка
        public string breed;  // порода
        public float age;     // возраст

        // Конструктор с параметрами (требование лабораторной)
        public Dog(string name, string breed, float age)
        {
            this.name = name;
            this.breed = breed;
            this.age = age;
        }
    }
}