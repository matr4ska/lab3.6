using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class IntermediateEnglishCertificate : EmployeeDecorator
    {
        public IntermediateEnglishCertificate(Employee employee, string examinationTitle, int sertificateYear) : base(employee)
        {
            ExaminationTitle = examinationTitle;
            SertificateYear = sertificateYear;
        }

        public string ExaminationTitle { get; set; }

        public int SertificateYear { get; set; }



        /// <summary>
        /// Возвращает строку с базовой информацией о сотруднике и добавляет информацию о сертификате о продвинутом владении английским
        /// </summary>
        /// <returns>Строка с информацией о сотруднике и сертификате о владении английским</returns>
        public override string GetInfo()
        {
            return Employee.GetInfo() + $"\n Сертификат о продвинутом уровне владения английским: \n " +
                $" Название: {ExaminationTitle} \n " +
                $" Дата выдачи: {SertificateYear}";
        }
    }
}
