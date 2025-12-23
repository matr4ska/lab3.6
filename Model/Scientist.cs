using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Scientist : Employee
    {
        public Scientist(string name, decimal baseSalary, IBankService bankService) : base(name, baseSalary, bankService) { }



        /// <summary>
        /// Возвращает строку с информацией о сотруднике - ученом
        /// </summary>
        /// <returns>Строка с информацией о сотруднике - ученом</returns>
        public override string GetInfo()
        {
            return "Ученый " + Name;
        }
    }
}
