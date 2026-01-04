using System;
using System.Collections.Generic;
using System.Text;

namespace HighSchool.Labb3.Models
{
    public class Department
    {
            public int DepartmentID { get; set; }   
            public string ?Name { get; set; }       
        public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    }
}
