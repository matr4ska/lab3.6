using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Sberbank : IBankService
    {
        public string Name { get; set; } = "Сбербанк";



        /// <summary>
        /// Рассчитывает итоговую ЗП (сбербанк)
        /// </summary>
        /// <param name="baseSalary">Базовая ЗП</param>
        /// <returns>Итоговая ЗП</returns>
        public decimal CalculateSalary(decimal baseSalary)
        {
            return baseSalary * 99m / 100m;  
        }
    }
}
