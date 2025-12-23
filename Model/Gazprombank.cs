using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Gazprombank : IBankService
    {
        public string Name { get; set; } = "Газпромбанк";



        /// <summary>
        /// Рассчитывает итоговую ЗП (газпромбанк)
        /// </summary>
        /// <param name="baseSalary">Базовая ЗП</param>
        /// <returns>Итоговая ЗП</returns>
        public decimal CalculateSalary(decimal baseSalary)
        {
            return baseSalary * 98.5m / 100m;
        }
    }
}
