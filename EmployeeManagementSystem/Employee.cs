using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeManagementSystem
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("=== EMPLOYEE MANAGEMENT SYSTEM ===");

            IEmployee fullTime = new FullTimeEmployee("Richel", "Tenerife", "CS", "Software Engineer", 5000);
            fullTime.DisplaySalary();

            PartTimeEmployee partTime = new PartTimeEmployee("MaJudith", "Dupalco", "Security", "Cybersecurity Analyst", 50);
            partTime.AddHours(120);
            partTime.DisplaySalary();

            Intern intern = new Intern("Trisha", "Montante", "Research and Development", "Data Scientist", 15);
            intern.AddHours(100);
            intern.DisplaySalary();

            ContractEmployee contract = new ContractEmployee("Jonalyn", "Subion", "Customer Service", "Support Specialist", 80);
            contract.AddHours(200);
            contract.DisplaySalary();
        }
    }
}
