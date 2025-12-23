using Model;
using System.Xml.Linq;

namespace Logic
{
    public class EmployeeManager
    {
        private static List<IBankService> bankServices = new List<IBankService>()
        {
            new Sberbank(),
            new Gazprombank()
        };

        private List<Employee> employees = new List<Employee>()
        {
            new Engineer("Клюка", 78000, bankServices[0]),
            new Manager("Жлюка", 35000, bankServices[1]),
            new Scientist("Злюка", 42000, bankServices[0])
        };



        /// <summary>
        /// Получает список всех сотрудников
        /// </summary>
        /// <returns>Список всех сотрудников</returns>
        public List<Employee> GetEmployees()
        {
            return employees;
        }



        /// <summary>
        /// Возвращает список статичных объектов всех банковских сервисов
        /// </summary>
        /// <returns>Список обхъектов банковских сервисов</returns>
        public List<IBankService> GetBankServices()
        {
            return bankServices;
        }



        /// <summary>
        /// Создает нового сотрудника - инженера, добавляет его в список всех сотрудников
        /// </summary>
        /// <param name="name">Имя</param>
        /// <param name="baseSalary">Базовая ЗП</param>
        /// <param name="bankService">Банковский сервис</param>
        public void CreateEngineer(string name, decimal baseSalary, object bankService)
        {
            Employee engineer = new Engineer(name, baseSalary, (IBankService)bankService);
            employees.Add(engineer);
        }



        /// <summary>
        /// Создает нового сотрудника - менеджера, добавляет его в список всех сотрудников
        /// </summary>
        /// <param name="name">Имя</param>
        /// <param name="baseSalary">Базовая ЗП</param>
        /// <param name="bankService">Банковский сервис</param>
        public void CreateManager(string name, decimal baseSalary, object bankService)
        {
            Employee manager = new Manager(name, baseSalary, (IBankService)bankService);
            employees.Add(manager);
        }



        /// <summary>
        /// Создает нового сотрудника - ученого, добавляет его в список всех сотрудников
        /// </summary>
        /// <param name="name">Имя</param>
        /// <param name="baseSalary">Базовая ЗП</param>
        /// <param name="bankService">Банковский сервис</param>
        public void CreateScientist(string name, decimal baseSalary, object bankService)
        {
            Employee scientist = new Scientist(name, baseSalary, (IBankService)bankService);
            employees.Add(scientist);
        }



        /// <summary>
        /// Получает сотрудника их списка всех сотрудников по индексу
        /// </summary>
        /// <param name="index">Индекс</param>
        /// <returns>Объект сотрудника. Null если сотрудник не найден</returns>
        public Employee GetEmployeeByIndex(int index)
        {
            if (index > employees.Count() || index < 0)
            {
                return null;
            }

            return employees[index];
        }



        /// <summary>
        /// Меняет имя сотрудника
        /// </summary>
        /// <param name="employee">Объект сотрудника</param>
        /// <param name="name">Новое имя</param>
        public void ChangeEmployeeName(Employee employee, string name)
        {
            employees[employees.IndexOf(employee)].Name = name;
        }



        /// <summary>
        /// Меняет боазовую ЗП сотрудника
        /// </summary>
        /// <param name="employee">Объект сотрудника</param>
        /// <param name="baseSalary">Новая базовая ЗП</param>
        public void ChangeEmployeeBaseSalary(Employee employee, decimal baseSalary)
        {
            employees[employees.IndexOf(employee)].BaseSalary = baseSalary;
        }



        /// <summary>
        /// Меняет сотруднику банковский сервис на сбербанк
        /// </summary>
        /// <param name="employee">Объект сотрудника</param>
        public void ChangeBankServiceToSberbank(Employee employee)
        {
            employees[employees.IndexOf(employee)].BankService = bankServices[0];
        }



        /// <summary>
        /// Меняет сотруднику банковский сервис на газпромбанк
        /// </summary>
        /// <param name="employee">Объект сотрудника</param>
        public void ChangeBankServiceToGazprombank(Employee employee)
        {
            employees[employees.IndexOf(employee)].BankService = bankServices[1];
        }



        /// <summary>
        /// Удаляет сотрудника из списка сотрудников
        /// </summary>
        /// <param name="employee">Объект сотрудника</param>
        public void DeleteEmployee(Employee employee)
        {
            employees.Remove(employee);
        }



        /// <summary>
        /// Добавляет сотруднику информацию об ученой степени
        /// </summary>
        /// <param name="employee">Объект сотрудника</param>
        /// <param name="dissertationTitle">Название диссертации</param>
        /// <param name="year">Год защиты</param>
        /// <param name="scienceArea">Область науки</param>
        public void AddAcademicDegree(Employee employee, string dissertationTitle, int year, string scienceArea)
        {
            employees[employees.IndexOf(employee)] = new AcademicDegree(employees[employees.IndexOf(employee)], dissertationTitle, year, scienceArea);
        }



        /// <summary>
        /// Добавляет сотруднику информацию о сертификате о продвинутом владении английским
        /// </summary>
        /// <param name="employee">Объект сотрудника</param>
        /// <param name="examinationTitle">Название сертификата</param>
        /// <param name="sertificateYear">Год получения</param>
        public void AddIntermediateEnglishCertificate(Employee employee, string examinationTitle, int sertificateYear)
        {
            employees[employees.IndexOf(employee)] = new IntermediateEnglishCertificate(employees[employees.IndexOf(employee)], examinationTitle, sertificateYear);
        }



        /// <summary>
        /// Вызывает метод вывода информации у сотрудника
        /// </summary>
        /// <param name="employee">Объект сотрудника</param>
        /// <returns>Строка с информацией о сотруднике</returns>
        public string GetEmployeeInfo(Employee employee)
        {
            return employees[employees.IndexOf(employee)].GetInfo();
        }



        /// <summary>
        /// Вызввает метод расчета итоговой ЗП у сотрудника
        /// </summary>
        /// <param name="employee">Объект сотрудника</param>
        /// <returns>Значение итоговой ЗП сотрудника</returns>
        public decimal CalculateEmployeeSalary(Employee employee)
        {
            return employees[employees.IndexOf(employee)].CalculateSalary();
        }
    }
}
