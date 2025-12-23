using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public interface IBankService
    {
        public string Name { get; set; }



        /// <summary>
        /// Рассчитывает итоговую ЗП
        /// </summary>
        /// <param name="baseSalary">Базовая ЗП</param>
        /// <returns>Итоговая ЗП</returns>
        public decimal CalculateSalary(decimal baseSalary);
    }
}
