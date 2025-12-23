using Logic;

namespace ConsoleView
{
    public class Program
    {
        static void Main(string[] args)
        {
            bool result;
            EmployeeManager logic = new EmployeeManager();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("0 - Посмотреть сотрудников");
                Console.WriteLine("1 - Добавить сотрудника");
                Console.WriteLine("2 - Изменить данные сотрудника");
                Console.WriteLine("3 - Добавить крутое достижение сотрудника");
                Console.WriteLine("4 - Уволить сотрудника");

                string option = Console.ReadLine().Trim();

                Console.Clear();




                switch (option)
                {
                    case "0":
                        Console.WriteLine("Сотрудники:");
                        Console.WriteLine("");
                        Console.WriteLine("---------------------");
                        foreach (var item in logic.GetEmployees())
                        {                  
                            Console.WriteLine(logic.GetEmployeeInfo(item));
                            Console.WriteLine($"ЗП: {logic.CalculateEmployeeSalary(item)} руб.");
                            Console.WriteLine("---------------------");
                        }
                        Console.ReadLine();
                        break;




                    case "1":
                        Console.WriteLine("Введите имя: ");
                        string name = Console.ReadLine();


                        Console.Clear();
                        Console.WriteLine("Введите зпшку: ");

                        string baseSalaryParse;
                        decimal baseSalary;

                        do
                        {
                            baseSalaryParse = Console.ReadLine().Trim();
                            result = decimal.TryParse(baseSalaryParse, out baseSalary);
                        }
                        while (result == false);


                        Console.Clear();
                        Console.WriteLine("Выберите банк: ");
                        Console.WriteLine("0 - Сбербанк");
                        Console.WriteLine("1 - Газпромбанк");

                        string bankServiceIndexParse;
                        int bankServiceIndex;

                        do
                        {
                            bankServiceIndexParse = Console.ReadLine().Trim();
                            result = int.TryParse(bankServiceIndexParse, out bankServiceIndex);

                        }
                        while (result == false || bankServiceIndex < 0 || bankServiceIndex > logic.GetBankServices().Count());


                        Console.Clear();
                        Console.WriteLine("Выберите должность: ");
                        Console.WriteLine("0 - Инженер");
                        Console.WriteLine("1 - Менеджер");
                        Console.WriteLine("2 - Ученый");

                        string occupation;

                        do
                        {
                            occupation = Console.ReadLine().Trim();
                        }
                        while (occupation != "0" && occupation != "1" && occupation != "2");


                        switch (occupation)
                        {
                            case "0":
                                logic.CreateEngineer(name, baseSalary, logic.GetBankServices()[Convert.ToInt32(bankServiceIndex)]);
                                break;

                            case "1":
                                logic.CreateManager(name, baseSalary, logic.GetBankServices()[Convert.ToInt32(bankServiceIndex)]);
                                break;

                            case "2":
                                logic.CreateScientist(name, baseSalary, logic.GetBankServices()[Convert.ToInt32(bankServiceIndex)]);
                                break;
                        }

                        break;




                    case "2":
                        Console.WriteLine("Выберите сотрудника");

                        int count = 0;

                        foreach (var item in logic.GetEmployees())
                        {
                            Console.WriteLine($"{count} - {item.GetInfo()}");
                            count++;
                        }

                        string employeeIndexParse;
                        int employeeIndex;

                        do
                        {
                            employeeIndexParse = Console.ReadLine().Trim();
                            result = int.TryParse(employeeIndexParse, out employeeIndex);
                        }
                        while (result == false || employeeIndex < 0 || employeeIndex > logic.GetEmployees().Count());


                        Console.Clear();
                        Console.WriteLine("Что изменить: ");
                        Console.WriteLine("0 - Имя");
                        Console.WriteLine("1 - ЗП");
                        Console.WriteLine("2 - Банк");

                        string propertyName;

                        do
                        {
                            propertyName = Console.ReadLine().Trim();
                        }
                        while (propertyName != "0" && propertyName != "1" && propertyName != "2");

                        Console.Clear();


                        switch (propertyName)
                        {
                            case "0":
                                
                                Console.WriteLine("Введите имя: ");

                                name = Console.ReadLine();
                                logic.ChangeEmployeeName(logic.GetEmployeeByIndex(employeeIndex), name);

                                break;


                            case "1":
                                Console.WriteLine("Введите зпшку: ");

                                do
                                {
                                    baseSalaryParse = Console.ReadLine().Trim();
                                    result = decimal.TryParse(baseSalaryParse, out baseSalary);
                                }
                                while (result == false);

                                logic.ChangeEmployeeBaseSalary(logic.GetEmployeeByIndex(employeeIndex), baseSalary);

                                break;


                            case "2":
                                Console.WriteLine("Выберите банк: ");
                                Console.WriteLine("0 - Сбербанк");
                                Console.WriteLine("1 - Газпромбанк");


                                do
                                {
                                    bankServiceIndexParse = Console.ReadLine().Trim();
                                    result = int.TryParse(bankServiceIndexParse, out bankServiceIndex);
                                }
                                while (result == false || bankServiceIndex < 0 || bankServiceIndex > logic.GetBankServices().Count());


                                switch (bankServiceIndex)
                                {
                                    case 0:
                                        logic.ChangeBankServiceToSberbank(logic.GetEmployeeByIndex(employeeIndex));
                                        break;

                                    case 1:
                                        logic.ChangeBankServiceToGazprombank(logic.GetEmployeeByIndex(employeeIndex));
                                        break;
                                }

                                break;
                        }

                        break;




                    case "3":
                        Console.WriteLine("Выбери сотрудника");

                        count = 0;

                        foreach (var item in logic.GetEmployees())
                        {
                            Console.WriteLine($"{count} - {logic.GetEmployeeInfo(item)}");
                            count++;
                        }


                        do
                        {
                            employeeIndexParse = Console.ReadLine().Trim();
                            result = int.TryParse(employeeIndexParse, out employeeIndex);
                        }
                        while (result == false || employeeIndex < 0 || employeeIndex > logic.GetEmployees().Count());


                        Console.Clear();
                        Console.WriteLine("Что добавить:");
                        Console.WriteLine("0 - Научная степень");
                        Console.WriteLine("1 - Сертификат о продвинутом владении английским");

                        string achievementOption;

                        do
                        {
                            achievementOption = Console.ReadLine().Trim();

                        }
                        while (achievementOption != "0" && achievementOption != "1");


                        switch(achievementOption)
                        {
                            case "0":
                                Console.Clear();
                                Console.WriteLine("Название:");

                                string dissertationTitle = Console.ReadLine().Trim();


                                Console.Clear();
                                Console.WriteLine("Год:");

                                string yearParse;
                                int year;

                                do
                                {
                                    yearParse = Console.ReadLine().Trim();
                                    result = int.TryParse(yearParse, out year);
                                }
                                while (result == false);
                                

                                Console.Clear();
                                Console.WriteLine("Сфера науки:");

                                string scienceArea = Console.ReadLine().Trim();

                                logic.AddAcademicDegree(logic.GetEmployeeByIndex(employeeIndex), dissertationTitle, year, scienceArea);

                                break;


                            case "1":
                                Console.Clear();
                                Console.WriteLine("Название:");

                                string examinationTitle = Console.ReadLine().Trim();
 
                                
                                Console.Clear();
                                Console.WriteLine("Год:");

                                string sertificateYearParse;
                                int sertificateYear;

                                do
                                {
                                    sertificateYearParse = Console.ReadLine().Trim();
                                    result = int.TryParse(sertificateYearParse, out sertificateYear);
                                }
                                while (result == false);


                                logic.AddIntermediateEnglishCertificate(logic.GetEmployeeByIndex(employeeIndex), examinationTitle, sertificateYear);

                                break;
                        }    

                        break;




                    case "4":
                        Console.WriteLine("Выберите сотрудника");

                        count = 0;

                        foreach (var item in logic.GetEmployees())
                        {
                            Console.WriteLine($"{count} - {logic.GetEmployeeInfo(item)}");
                            count++;
                        }

                        do
                        {
                            employeeIndexParse = Console.ReadLine().Trim();
                            result = int.TryParse(employeeIndexParse, out employeeIndex);
                        }
                        while (result == false || employeeIndex < 0 || employeeIndex > logic.GetEmployees().Count());

                        logic.DeleteEmployee(logic.GetEmployeeByIndex(employeeIndex));

                        break;




                    default: break;
                }
            }
        }
    }
}
