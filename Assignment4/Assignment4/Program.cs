namespace Assignment4;

internal class Program
{
    static void Main(string[] args)
    {
        //Equal() method
        string s1 = "Amaan";
        string s2 = "Amaan";
        string s3 = "Kazi";
        bool result = s1.Equals(s2);
        Console.WriteLine($"Are s1 and s2 equal? {result}");

        bool result2 = s1.Equals(s3);
        Console.WriteLine($"Are s1 and s3 equal? {result2}");

        //referenceEquals() method
        bool refResult1 = object.ReferenceEquals(s1, s2);
        Console.WriteLine($"Are s1 and s2 the same object? {refResult1}");

        //GetHashCode() method
        int hash1 = s1.GetHashCode();
        int hash2 = s2.GetHashCode();
        int hash3 = s3.GetHashCode();

        Console.WriteLine($"Hash code of s1: {hash1}");
        Console.WriteLine($"Hash code of s2: {hash2}");
        Console.WriteLine($"Hash code of s3: {hash3}");

        //GetType() method
        int num = 42;
        Type t1 = s1.GetType();
        Type t2 = num.GetType();

        Console.WriteLine($"Type of s1: {t1}");
        Console.WriteLine($"Type of num: {t2}");

        //ToString() method
        string str1 = num.ToString();
        Console.WriteLine($"String representation of num: {str1}");  
    }
}
