using System.Threading.Channels;

namespace laba_8
{
    internal class Person
    {
        //private string name = "Undefined";
        //private int age = 1;
        //private int Age
        //{
        //    set
        //    {
        //        if (value < 1 || value > 120)
        //            Console.WriteLine("Возраст должен быть в диапозоне от 1 до 120");
        //        else
        //            age = value;
        //    }
        //    get { return age; }
        //}
        //public string Name
        //{
        //    get { return name; }
        //    set { name = value; }
        //}
        //static void Main(string[] args)
        //{
        //    Person person = new Person();
        //    Console.WriteLine(person.Age);
        //    person.Age = 37;
        //    Console.WriteLine(person.Age);
        //}


        string name = "Tom";
        int age = 1;
        public int Age { set { age = value; } }
        public string Name { get { return name; } }
        public void Print() => Console.WriteLine($"Name: {name} Age: {age}");

    }
}
