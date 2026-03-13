using static System.Net.Mime.MediaTypeNames;

namespace class_0313_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Test joe, mary, tom;

            joe = new Test();
            mary=new Test();
       
            joe.SetGrade(70, 80);
            mary.SetGrade(70, 90);

            Console.WriteLine(joe.GetAvg);


        }
    }
}
