using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Engineer : Employee
    {
        public Engineer(string name, decimal baseSalary, IBankService bankService) : base(name, baseSalary, bankService) { }



        /// <summary>
        /// Возвращает строку с информацией о сотруднике - инженере
        /// </summary>
        /// <returns>Строка с информацией о сотруднике - инженере</returns>
        public override string GetInfo()
        {
            return "Инженер " + Name;
        }
    }
}
