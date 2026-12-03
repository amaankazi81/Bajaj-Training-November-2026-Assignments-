namespace TypeCasting;

    class Animal
{
    public void Eat()
    {
        Console.WriteLine("Animal is eating");
    }
}

class Dog : Animal
{
    public void Bark()
    {
        Console.WriteLine("Dog is barking");
    }
}

class Casting
{
    static void Main()
    {
        // Creating child class object
        Dog dog = new Dog();

        // Upcasting: Child to Parent
        Animal animal = dog;

        // Calling parent class method
        animal.Eat();

        // Downcasting: Parent to Child
        Dog newDog = (Dog) animal;

        // Accessing child class method
        newDog.Bark();

    }
}
