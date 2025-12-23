namespace Model
{
    public abstract class Employee
    {
        public Employee(string name, decimal baseSalary, IBankService bankService)
        {
            Name = name;
            BaseSalary = baseSalary;
            BankService = bankService;
        }

        public string Name { get; set; }
        public decimal BaseSalary { get; set; }
        public IBankService BankService { get; set; }



        /// <summary>
        /// Возвращает строку с информацией о сотруднике
        /// </summary>
        /// <returns>Строка с информацией о сотруднике</returns>
        public abstract string GetInfo();



        /// <summary>
        /// Рассчитывает итоговую ЗП сотрудника
        /// </summary>
        /// <returns>Итоговая ЗП сотрудника</returns>
        public decimal CalculateSalary()
        {
            return BankService.CalculateSalary(BaseSalary);
        }
    }
}
