using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public abstract class EmployeeDecorator : Employee
    {
        public Employee Employee { get; set; }

        public EmployeeDecorator(Employee employee) : base(employee.Name, employee.BaseSalary, employee.BankService)
        {
            Employee = employee;
        }
    }
}
