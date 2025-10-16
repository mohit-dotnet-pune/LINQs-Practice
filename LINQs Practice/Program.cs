using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQs_Practice
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Department { get; set; }
        public decimal Salary { get; set; }
        public int DepartmentId { get; set; }
    };

    public class Department
    {
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; }
    };

    
    internal class Program
    {
        
        static void Main(string[] args)
        {
            List<Employee> employees = new List<Employee> {

        new Employee { Id = 1, Name = "John", Department = "IT", Salary = 60000, DepartmentId = 1 },
        new Employee { Id = 2, Name = "Sarah", Department = "HR", Salary = 50000, DepartmentId = 2 },
        new Employee { Id = 3, Name = "Steve", Department = "IT", Salary = 70000, DepartmentId = 1 },
        new Employee { Id = 4, Name = "Anna", Department = "Finance", Salary = 80000, DepartmentId = 3 },
        new Employee { Id = 5, Name = "Mike", Department = "Finance", Salary = 65000, DepartmentId = 3 },
        new Employee { Id = 6, Name = "John", Department = "IT", Salary = 60000, DepartmentId = 1 },
    };

            List<Department> departments = new List<Department>
        {
            new Department { DepartmentId = 1, DepartmentName = "IT" },
            new Department { DepartmentId = 2, DepartmentName = "HR" },
            new Department { DepartmentId = 3, DepartmentName = "Finance" },

        };

            Console.WriteLine("Filtering data"); 
            IEnumerable<Employee> emp = employees.Where(e => e.Salary > 60000);
            foreach (var e in emp)
            {
                Console.WriteLine(e.Name+" "+e.Department+" "+e.Salary+" "+e.DepartmentId);
            }
            Console.WriteLine();

            Console.WriteLine("Projection"); 
            var projection = employees.Select(e => new { e.Name,e.Salary});
            foreach (var e in projection)
            {
                Console.WriteLine(e.Name + " "+ e.Salary);
            }
            Console.WriteLine();

            Console.WriteLine("Sorting by name in ascending");
            var sortedType = employees.OrderBy(e => e.Name);
            foreach (var e in sortedType)
            { Console.WriteLine(e.Name + " " + e.Salary); }
            Console.WriteLine();

            Console.WriteLine("Sorting by Salary");
            var SortedBySalary = employees.OrderByDescending(e => e.Salary);
                foreach(var e in SortedBySalary)
            {
                Console.WriteLine($"{e.Name} - {e.Salary}");
            }
            Console.WriteLine();

            Console.WriteLine("Grouping by Department");
            var groupByDept = employees.GroupBy(e => e.Department);
            foreach(var e in groupByDept)
            {
                Console.WriteLine(e.Key);
                foreach(var emp1 in e)
                {
                    Console.WriteLine(emp1.Name);
                }
            }
            Console.WriteLine();

            Console.WriteLine("Inner Join & Employee");
            var innerJoin = employees.Join(
                departments,
                e => e.DepartmentId,
                d => d.DepartmentId,
                (e, d) => new { e.Name, d.DepartmentName }
            );

            foreach (var e in innerJoin)
            { Console.WriteLine(e.Name + " " + e.DepartmentName); }
            Console.WriteLine();

            Console.WriteLine("Group Join"); 
            var groupJoin = departments.GroupJoin(
                employees,
                d => d.DepartmentId,
                e => e.DepartmentId,
                (d, emps) => new { d.DepartmentName, employees = emps }
                );

            foreach(var d in groupJoin)
            {
                Console.WriteLine("Departments : " + d.DepartmentName );

                foreach(var emp1 in d.employees)
                {
                    Console.WriteLine(emp1.Name);
                }
            }
            Console.WriteLine();

            Console.WriteLine("Distinct Employee Names");
            var distinctEmp = employees.Select(e => e.Name).Distinct();
            foreach(var name  in distinctEmp)
            {
                Console.WriteLine(name);
            }
            Console.WriteLine();

            Console.WriteLine("Pagination");
            var page2 = employees.Skip(2).Take(2);

            foreach(var emp1 in page2)
            {
                Console.WriteLine(emp1.Name+ " - "+ emp1.Salary);
            }
        }
    }
}
