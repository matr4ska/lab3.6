using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class AcademicDegree : EmployeeDecorator
    {
        public AcademicDegree(Employee employee, string dissertationTitle, int year, string scienceArea) : base(employee)
        {
            DissertationTitle = dissertationTitle;
            Year = year;
            ScienceArea = scienceArea;
        }
        
        public string DissertationTitle { get; set; }

        public int Year { get; set; }

        public string ScienceArea { get; set; }



        /// <summary>
        /// Возвращает строку с базовой информацией о сотруднике и добавляет информацию об ученой степени
        /// </summary>
        /// <returns>Строка с информацией о сотруднике и ученой степени</returns>
        public override string GetInfo()
        {
            return Employee.GetInfo() + $"\n Ученая степень: \n " +
                $" Название диссертации - {DissertationTitle} \n " +
                $" Год защиты - {Year} \n " +
                $" Область науки - {ScienceArea}";
        }
    }
}
