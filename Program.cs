using System;

namespace MathandComparison
{
    class Program
    {
        static void Main(string[] args)
        {
            //  Print program title
            Console.WriteLine("Anonymous Income Comparison Program");
            Console.WriteLine(); // blank line for readability

            //  person 1s information
            Console.WriteLine("Person 1");
            Console.Write("Hourly Rate: ");
            double hourlyRate1 = Convert.ToDouble(Console.ReadLine()); // read hourly rate

            Console.Write("Hours worked per week: ");
            double hoursPerWeek1 = Convert.ToDouble(Console.ReadLine()); // read hours
            Console.WriteLine();

            // person 2s information
            Console.WriteLine("Person 2");
            Console.Write("Hourly Rate: ");
            double hourlyRate2 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Hours worked per week: ");
            double hoursPerWeek2 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine();

            // Calculating annual salaries combingin hourly rate and hours worked
            double annualSalary1 = hourlyRate1 * hoursPerWeek1 * 52;
            double annualSalary2 = hourlyRate2 * hoursPerWeek2 * 52;

            // annual salary of person 1
            Console.WriteLine("Annual salary of Person 1:");
            Console.WriteLine(annualSalary1);
            Console.WriteLine();

            // annual salary of person 2
            Console.WriteLine("Annual salary of Person 2:");
            Console.WriteLine(annualSalary2);
            Console.WriteLine();

            // comparing the salaries
            bool doesPerson1MakeMore = annualSalary1 > annualSalary2;

            Console.WriteLine("Does Person 1 make more money than Person 2?");
            Console.WriteLine(doesPerson1MakeMore);  // prints True or False

            Console.WriteLine();
            Console.WriteLine("Press any key to exit.");
            Console.ReadKey();
        }
    }
}
