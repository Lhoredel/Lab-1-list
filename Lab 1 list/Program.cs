using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab_1_list
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<string> names = new List<string>();
            string input;

            Console.WriteLine("Enter student names (type 'done' to finish):");
            while (true)
            {
                input = Console.ReadLine();
                if (input.ToLower() == "done") break;
                names.Add(input.ToUpper());
            }

            Console.WriteLine("\nStudents Present:");
            int countA = 0;
            foreach (string name in names)
            {
                Console.WriteLine(name);
                if (name.StartsWith("A")) countA++;
            }
            Console.WriteLine($"Names starting with 'A': {countA}");
        }
    }
    }

