using System;
using System.Windows;
using System.Windows.Controls;

namespace pr16.Pages
{
    public partial class Statement : Page
    {
        public Statement()
        {
            InitializeComponent();
        }

        private void Next_Click(object sender, RoutedEventArgs e)
        {
            if (cbFullTime.IsChecked == cbPartTime.IsChecked)
            {
                FormData.Error("Выберите одну форму обучения.");
                return;
            }

            if (cbPaid.IsChecked == cbBudget.IsChecked)
            {
                FormData.Error("Выберите один вариант оплаты.");
                return;
            }

            if (cbPartTime.IsChecked == true && cbBudget.IsChecked == true)
            {
                FormData.Error("Заочная форма обучения доступна только по договору.");
                return;
            }

            if (string.IsNullOrWhiteSpace(tbSchool.Text))
            {
                FormData.Error("Укажите образовательную организацию.");
                return;
            }

            int year;
            if (!int.TryParse(tbYear.Text, out year) || year < 1900 || year > DateTime.Now.Year)
            {
                FormData.Error("Введите корректный год окончания.");
                return;
            }

            FormData.Values["Форма обучения"] = cbFullTime.IsChecked == true ? "Очная" : "Заочная";
            FormData.Values["Оплата"] = cbPaid.IsChecked == true ? "По договору" : "Бюджет";
            FormData.Values["Образовательная организация"] = tbSchool.Text.Trim();
            FormData.Values["Год окончания"] = year.ToString();

            NavigationService.Navigate(new Status());
        }
    }
}
