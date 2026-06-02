using System.Net.Http.Headers;
using System.Runtime.Serialization;
using System.Security.Cryptography.X509Certificates;

namespace _20260602
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student p1 = new Student(60, 75);
            Student p2 = new Student(78, 68);

            Console.WriteLine(p1.Mid);
            Console.WriteLine(p1.Final);


            Student savg = p1 + p2;
            Console.WriteLine(savg.Mid);
            Console.WriteLine(savg.Final);
        }
    }
}
