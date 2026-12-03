namespace Assignment3;
internal class InterfaceSegregationPrinciple
{

    public interface IPrint
    {
        void Print();
    }

    public interface IScan
    {
        void Scan();
    }

    public interface IFax
    {
        void Fax();
    }

    // Normal Printer
    public class NormalPrinter : IPrint
    {
        public void Print()
        {
            Console.WriteLine("Printing document");
        }
    }

    // Advanced Printer
    public class AdvancedPrinter : IPrint, IScan, IFax
    {
        public void Print()
        {
            Console.WriteLine("Printing document");
        }

        public void Scan()
        {
            Console.WriteLine("Scanning document");
        }

        public void Fax()
        {
            Console.WriteLine("Sending fax");
        }
    }

}
