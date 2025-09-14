using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Models
{
    internal class Employee
    {
        //ORM:EF CORE Searches for Integral property :Id -EmployeeId

        //Public Integral Property Namedas Id or EmployeeId
        //Automatically Assumed as it PK of table + Identity Constraint (1,1)
        public int Id { get; set; } 
        // Name Mapped as Nvarchar(max) , Allow Null in SQL
        public string?Name { get; set; }
        //Value Type
        //Salary Will Be Mapped Deciaml(18,2) Not allow Null
        public decimal Salary { get; set; }
        //Value Type
        //Age Mapped to Int Not Allow Null
        public int Age { get; set; }

    }
}
