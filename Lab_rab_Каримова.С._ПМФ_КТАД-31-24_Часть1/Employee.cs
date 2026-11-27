using System;
using System.Collections.Generic;
using System.Text;

namespace Lab_rab_Каримова.С._ПМФ_КТАД_31_24_Часть1
{
    internal class Employee
    {
        private string surname;
        private decimal salary;
        private int hireYear;
        public string Surname
        {
            get { return surname; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Фамилия не может быть пустой.");
                surname = value.Trim();
            }
        }
        public decimal Salary
        {
            get { return salary; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Оклад не может быть отрицательным.");
                salary = value;
            }
        }

        public int HireYear
        {
            get { return hireYear; }
            set
            {
                int currentYear = DateTime.Now.Year;
                if (value < 1900 || value > currentYear)
                    throw new ArgumentException($"Год поступления должен быть от 1900 до {currentYear}.");
                hireYear = value;
            }
        }
        public Employee(string surname, decimal salary, int hireYear)
        {
            Surname = surname;
            Salary = salary;
            HireYear = hireYear;
        }
        public int GetExperienceYears()
        {
            return DateTime.Now.Year - HireYear;
        }
        public int GetDaysSinceHireYear()
        {
            // Берем 1 января года поступления и считаем разницу с сегодняшним днем
            DateTime hireDateStart = new DateTime(HireYear, 1, 1);
            return (DateTime.Now - hireDateStart).Days;
        }
    }
}
