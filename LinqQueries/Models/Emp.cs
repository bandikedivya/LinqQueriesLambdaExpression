using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LinqQueries.Models
{
    internal class Emp
    {
     
        public int Id { get; set; }
        public string Name { get; set; }
        public int DeptId { get; set; }
        public decimal Salary { get; set; }
        public bool IsActive { get; set; }
        public DateTime JoinDate { get; set; }
        public List<string> Skills { get; set; } = new List<string>();
    }
}
