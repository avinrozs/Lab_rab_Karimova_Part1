using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Lab_rab_Каримова.С._ПМФ_КТАД_31_24_Часть1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Employee currentEmployee;
        public MainWindow()
        {
            InitializeComponent();
        }
        private void TextBoxSurname_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            foreach (char c in e.Text)
            {
                if (!char.IsLetter(c) && c != ' ' && c != '-')
                {
                    e.Handled = true; // отклоняем ввод (цифры не печатаются)
                    return;
                }
            }
        }
        private void TextBoxSalary_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            foreach (char c in e.Text)
            {
                if (char.IsDigit(c)) continue;
                if ((c == ',' || c == '.') && !TextBoxSalary.Text.Contains(',') && !TextBoxSalary.Text.Contains('.'))
                    continue;
                e.Handled = true;
            }
        }

        private void TextBoxSalary_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space) e.Handled = true; // запрещаем пробел
        }
        private void TextBoxHireYear_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (!e.Text.All(char.IsDigit) || TextBoxHireYear.Text.Length >= 4)
            {
                e.Handled = true;
            }
        }

        private void TextBoxHireYear_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space) e.Handled = true; // запрещаем пробел
        }
        private void ButtonExperience_Click(object sender, RoutedEventArgs e)
        {
            if (!TryCreateEmployee()) return;
            int years = currentEmployee.GetExperienceYears();
            TextBlockResult.Text = $"Стаж работы: {years} {YearsWord(years)}";
        }

        // Кнопка: Сколько дней прошло
        private void ButtonDays_Click(object sender, RoutedEventArgs e)
        {
            if (!TryCreateEmployee()) return;
            int days = currentEmployee.GetDaysSinceHireYear();
            TextBlockResult.Text = $"Дней с начала {currentEmployee.HireYear} года: {days}";
        }
        private bool TryCreateEmployee()
        {
            if (string.IsNullOrWhiteSpace(TextBoxSurname.Text))
            {
                MessageBox.Show("Введите фамилию.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!decimal.TryParse(TextBoxSalary.Text.Replace('.', ','), out decimal salary))
            {
                MessageBox.Show("Введите корректный оклад (число).", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            if (!int.TryParse(TextBoxHireYear.Text, out int hireYear))
            {
                MessageBox.Show("Введите корректный год (4 цифры).", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            try
            {
                currentEmployee = new Employee(TextBoxSurname.Text, salary, hireYear);
                return true;
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }
        }
            private string YearsWord(int n)
        {
            int lastTwo = n % 100;
            int last = n % 10;
            if (lastTwo >= 11 && lastTwo <= 14) return "лет";
            if (last == 1) return "год";
            if (last >= 2 && last <= 4) return "года";
            return "лет";
        }
    }
}