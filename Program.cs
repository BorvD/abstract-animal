namespace abstract_animal
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Making a dog that that barks
            Dog dog = new Dog();
            dog.MakeSound();

            // Making a cat that meows
            Cat cat = new Cat();
            cat.MakeSound();
        }
    }
}
