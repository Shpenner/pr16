using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;

namespace pr16.Pages
{
    public partial class Contacts : Page
    {
        public Contacts()
        {
            InitializeComponent();
        }

        private bool IsPhone(string text, int min, int max)
        {
            if (!Regex.IsMatch(text.Trim(), @"^\+?[0-9() \-]+$"))
                return false;

            string digits = Regex.Replace(text, @"[^0-9]", "");
            return digits.Length >= min && digits.Length <= max;
        }

        private void Next_Click(object sender, RoutedEventArgs e)
        {
            if (!IsPhone(tbHomePhone.Text, 5, 15))
            {
                FormData.Error("Введите корректный домашний номер.");
                return;
            }

            if (!IsPhone(tbMobilePhone.Text, 10, 11))
            {
                FormData.Error("Введите корректный мобильный номер.");
                return;
            }

            if (!Regex.IsMatch(tbEmail.Text.Trim(), @"^[^\s@]+@[^\s@]+\.[^\s@]+$"))
            {
                FormData.Error("Введите корректный электронный адрес.");
                return;
            }

            FormData.Values["Домашний номер"] = tbHomePhone.Text.Trim();
            FormData.Values["Мобильный номер"] = tbMobilePhone.Text.Trim();
            FormData.Values["Электронный адрес"] = tbEmail.Text.Trim();

            MessageBox.Show("Все поля заполнены. Заявление готово.", "Подача заявлений",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}
