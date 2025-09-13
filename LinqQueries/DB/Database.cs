using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LinqQueries.Models;  //to get the data(fields are delared in the Model)

namespace LinqQueries.DB
{
    internal class Database
    {
        public List<Dept> GetDepartments()
        {

            var departments = new List<Dept>
                {
                    new Dept { Id = 1, Name = "HR" },
                    new Dept { Id = 2, Name = "IT" },
                    new Dept { Id = 3, Name = "Finance" }
                };

            return departments;

        }

        public List<Emp> GetEmployees()
        {

            DateTime today = DateTime.Today;

            var employees = new List<Emp>
                {
                    new Emp { Id = 1, Name = "Alice",   DeptId = 1, Salary = 60000,  IsActive = true,  JoinDate = today.AddMonths(-12), Skills = new List<string>() {"Excel","Payroll"} },
                    new Emp { Id = 2, Name = "Bob",     DeptId = 2, Salary = 75000,  IsActive = true,  JoinDate = today.AddMonths(-6),  Skills = new List<string>() {"C#","SQL","Azure"} },
                    new Emp { Id = 3, Name = "Charlie", DeptId = 2, Salary = 50000,  IsActive = false, JoinDate = today.AddMonths(-24), Skills = new List<string>() {"Angular","JavaScript"} },
                    new Emp { Id = 4, Name = "David",   DeptId = 3, Salary = 90000,  IsActive = true,  JoinDate = today.AddMonths(-3),  Skills = new List<string>() {"Tally","Taxation"} },
                    new Emp { Id = 5, Name = "Eve",     DeptId = 1, Salary = 40000,  IsActive = true,  JoinDate = today.AddMonths(-18), Skills = new List<string>() {"Recruitment","Onboarding"} },
                    new Emp { Id = 6, Name = "Madan",   DeptId = 2, Salary = 120000, IsActive = true,  JoinDate = today.AddDays(-10),   Skills = new List<string>() {"C#","Angular","Azure"} },
                    new Emp { Id = 7, Name = "Riya",    DeptId = 3, Salary = 68000,  IsActive = true,  JoinDate = today.AddMonths(-2),  Skills = new List<string>() {"Excel","Taxation"} },
                };

            return employees;

        }
    }
}
