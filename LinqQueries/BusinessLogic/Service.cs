using LinqQueries.DB;
using LinqQueries.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace LinqQueries.BusinessLogic
{
    internal class Service
    {
      
        public static void GetEmpGreater50k()
        {
            Console.WriteLine("Employee More than 50K Are:  ");

            Database db = new Database();
            var emplist = db.GetEmployees();
            var deptlist = db.GetDepartments();

            IEnumerable<Emp> list = emplist.Where((employees) => employees.Salary > 50000);
            foreach (var employee in list)
            {
                Console.WriteLine($" {employee.Name}: {employee.Salary}");
            }

            //IEnumerable -- is a collection namespace which organizes the list of items
            var empsal = emplist.Where((employee) => employee.Salary == 50000);

            var emplistAsc = emplist.OrderBy((employee) => employee.Name);

            var emplistDesc = emplist.OrderByDescending((employee) => employee.Name);

            var Empgettwlist = emplist.Take(2); // gives two list( by using Take Method)

            var JoinTwoList = emplist.Join(deptlist, e => e.DeptId, d=> d.Id, (e, d)=> new {empname = e.Name, deptname =  d.Name, empSal = e.Salary});

            var empgrupby = emplist.GroupBy(dept => dept.DeptId);

            foreach (var group in empgrupby)
            {
                Console.WriteLine(group);

                Console.WriteLine(group.Key);  //1


                //5 
                var empData = group.Select((emp) => new { empsal = emp.Salary, empname = emp.Name });

                Console.WriteLine(empData);

                //if you find list then use foreach for print the dat
                foreach (var emp in empData)
                {
                    Console.WriteLine(emp.empsal);
                }

                //Console.WriteLine(group)

            }


            Console.WriteLine(empgrupby);

        }
        static void Main()
        {
            Service.GetEmpGreater50k();
        }
    }
}

