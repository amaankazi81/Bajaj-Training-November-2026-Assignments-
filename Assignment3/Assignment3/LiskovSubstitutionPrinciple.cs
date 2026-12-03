namespace Assignment3;
internal class LiskovSubstitutionPrinciple
{

    public class Bird
    {
        public void Eat()
        {
            Console.WriteLine("Bird is eating");
        }
    }

    public interface IFlyable
    {
        void Fly();
    }

    public class Sparrow : Bird, IFlyable
    {
        public void Fly()
        {
            Console.WriteLine("Sparrow is flying");
        }
    }

    public class Ostrich : Bird
    {
        public void Run()
        {
            Console.WriteLine("Ostrich is running");
        }
    }

}
