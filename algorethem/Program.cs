using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using algorethem;

namespace algorethemTree
{
    enum Grade
    {
        Fail,
        Good,
        Very_Good,
        Excellent
    }

    internal class Program
    {
        static void Main(string[] args)
        {

            BinaryTree tree = new BinaryTree();

            for (int i = 1; i <= 5; i++)
            {
                Student s = new Student();

                 Console.Write("id: ");
                 s.Id = int.Parse(Console.ReadLine());
              //  Console.WriteLine(i);

                Console.Write("name: ");
                s.FullName = Console.ReadLine();

                Console.Write("governortate: ");
                s.City = Console.ReadLine();
                do
                {
                    Console.Write("first mark: ");
                    s.Exam1 = double.Parse(Console.ReadLine());
                } while (s.Exam1 < 0 || s.Exam1 > 100);
                do
                {
                    Console.Write("second mark: ");
                    s.Exam2 = double.Parse(Console.ReadLine());
                } while (s.Exam2 < 0 || s.Exam2 > 100);

                s.CalculateResult();
                tree.Insert(s);

                Console.WriteLine("----------------");
            }

            Console.WriteLine("all student:");
            tree.Display();

            Console.WriteLine(" the student mark most of 85:");
            tree.DisplayExcellent();

            Console.Write("\n enter the id student for delet: ");
            int id = int.Parse(Console.ReadLine());
            tree.Delete(id);

            Console.WriteLine("after delet \n:");
            tree.Display();


        }
    }
}
