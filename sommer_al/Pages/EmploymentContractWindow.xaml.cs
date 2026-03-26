using System;
using System.IO;
using System.Windows;
using Xceed.Words.NET;
using sommer_al.Models;

namespace sommer_al
{
    public partial class EmploymentContractWindow : Window
    {
        private Employees _employee;

        public EmploymentContractWindow(Employees employee)
        {
            InitializeComponent();
            _employee = employee;

            EmployeeNameTextBlock.Text = $"{_employee.LastName} {_employee.FirstName} {_employee.SurName}";
            EmployeePositionTextBlock.Text = _employee.Positions?.PositionName ?? "Не указана";

            ContractDayTextBox.Text = DateTime.Now.Day.ToString();
            ContractMonthTextBox.Text = DateTime.Now.ToString("MMMM");
        }

        private void CreateContractButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string templatePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "blank-trudovogo-dogovora.docx");

                if (!File.Exists(templatePath))
                {
                    MessageBox.Show("Файл шаблона не найден в папке Resources!");
                    return;
                }

                string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
                string outputPath = Path.Combine(desktopPath, $"Договор_{_employee.LastName}.docx");

                string empShort = $"{_employee.LastName} {(_employee.FirstName.Length > 0 ? _employee.FirstName[0] + "." : "")} {(_employee.SurName.Length > 0 ? _employee.SurName[0] + "." : "")}";

                using (var document = DocX.Load(templatePath))
                {
                    // Работодатель
                    document.ReplaceText("{ContractNumber}", ContractNumberTextBox.Text);
                    document.ReplaceText("{City}", CityTextBox.Text);
                    document.ReplaceText("{ContractDay}", ContractDayTextBox.Text);
                    document.ReplaceText("{ContractMonth}", ContractMonthTextBox.Text);
                    document.ReplaceText("{ContractYear}", ContractYearTextBox.Text);

                    document.ReplaceText("{EmployerType}", EmployerTypeTextBox.Text);
                    document.ReplaceText("{EmployerName}", EmployerNameTextBox.Text);
                    document.ReplaceText("{EmployerInnKpp}", EmployerInnKppTextBox.Text);
                    document.ReplaceText("{EmployerAddress}", EmployerAddressTextBox.Text);
                    document.ReplaceText("{DirectorName}", DirectorNameTextBox.Text);
                    document.ReplaceText("{DirectorShortName}", DirectorNameTextBox.Text.Split(' ')[0]); 

                    // Сотрудник и условия
                    document.ReplaceText("{EmployeeFullName}", EmployeeNameTextBlock.Text);
                    document.ReplaceText("{EmployeeShortName}", empShort);
                    document.ReplaceText("{EmployeePosition}", EmployeePositionTextBlock.Text);
                    document.ReplaceText("{Department}", DepartmentTextBox.Text);
                    document.ReplaceText("{WorkLocation}", WorkLocationTextBox.Text);
                    document.ReplaceText("{StartDay}", StartDayTextBox.Text);
                    document.ReplaceText("{StartMonthYear}", StartMonthYearTextBox.Text);
                    document.ReplaceText("{TestPeriod}", TestPeriodTextBox.Text);
                    document.ReplaceText("{EmployeeSalary}", EmployeeSalaryTextBox.Text);

                    // Паспорт
                    document.ReplaceText("{PassSer}", PassportSeriesTextBox.Text);
                    document.ReplaceText("{PassNum}", PassportNumberTextBox.Text);
                    document.ReplaceText("{PassportIssuedBy}", PassportIssuedByTextBox.Text);

                    document.SaveAs(outputPath);
                }

                MessageBox.Show($"Договор сохранен на рабочий стол:\n{outputPath}", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e) => this.Close();
    }
}