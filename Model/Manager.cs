using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Manager : Employee
    {
        public Manager(string name, decimal baseSalary, IBankService bankService) : base(name, baseSalary, bankService) { }



        /// <summary>
        /// Возвращает строку с информацией о сотруднике - менеджере
        /// </summary>
        /// <returns>Строка с информацией о сотруднике - менеджере</returns>
        public override string GetInfo()
        {
            return "Менеджер " + Name;
        } 
    }
}
