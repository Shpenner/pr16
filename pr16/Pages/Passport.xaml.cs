using System;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;

namespace pr16
{
    public partial class Passport : Page
    {
        private string[] files = new string[0];

        public Passport()
        {
            InitializeComponent();
        }

        private void ChooseFile_Click(object sender, RoutedEventArgs e)
        {
            string[] selected = FormData.ChooseFiles();

            if (selected != null)
            {
                files = selected;
                tbPassportFile.Text = string.Join("; ", files);
            }
        }

        private bool ReadDate(string text, out DateTime date)
        {
            return DateTime.TryParseExact(text.Trim(), new string[] { "dd.MM.yyyy", "d.M.yyyy" },
                CultureInfo.InvariantCulture, DateTimeStyles.None, out date);
        }

        private void Next_Click(object sender, RoutedEventArgs e)
        {
            if (!FormData.IsName(tbSurname.Text) || !FormData.IsName(tbName.Text) || !FormData.IsName(tbPatronymic.Text))
            {
                FormData.Error("Введите корректные фамилию, имя и отчество.");
                return;
            }

            DateTime birthDate;
            if (!ReadDate(tbBirthDate.Text, out birthDate) || birthDate >= DateTime.Today)
            {
                FormData.Error("Введите дату рождения в формате ДД.ММ.ГГГГ.");
                return;
            }

            if (!FormData.IsName(tbCitizenship.Text) || string.IsNullOrWhiteSpace(tbBirthPlace.Text))
            {
                FormData.Error("Укажите гражданство и место рождения.");
                return;
            }

            if (!Regex.IsMatch(tbPassportNumber.Text.Trim(), @"^[0-9]{2} ?[0-9]{2} ?[0-9]{6}$"))
            {
                FormData.Error("Введите серию и номер паспорта: 10 цифр.");
                return;
            }

            DateTime issueDate;
            if (!ReadDate(tbIssueDate.Text, out issueDate) || issueDate <= birthDate || issueDate > DateTime.Today)
            {
                FormData.Error("Введите корректную дату выдачи паспорта в формате ДД.ММ.ГГГГ.");
                return;
            }

            if (!Regex.IsMatch(tbDivisionCode.Text.Trim(), @"^[0-9]{3}-?[0-9]{3}$"))
            {
                FormData.Error("Введите код подразделения из 6 цифр.");
                return;
            }

            if (string.IsNullOrWhiteSpace(tbIssuedBy.Text) ||
                string.IsNullOrWhiteSpace(tbRegistrationAddress.Text) ||
                string.IsNullOrWhiteSpace(tbRegistrationDistrict.Text) ||
                string.IsNullOrWhiteSpace(tbActualAddress.Text) ||
                string.IsNullOrWhiteSpace(tbActualDistrict.Text))
            {
                FormData.Error("Заполните сведения о выдаче паспорта, адреса и районы.");
                return;
            }

            if (!FormData.ValidFiles(files))
            {
                FormData.Error("Прикрепите сканы паспорта в допустимом формате.");
                return;
            }

            FormData.Values["Фамилия"] = tbSurname.Text.Trim();
            FormData.Values["Имя"] = tbName.Text.Trim();
            FormData.Values["Отчество"] = tbPatronymic.Text.Trim();
            FormData.Values["Дата рождения"] = birthDate.ToString("dd.MM.yyyy");
            FormData.Values["Гражданство"] = tbCitizenship.Text.Trim();
            FormData.Values["Место рождения"] = tbBirthPlace.Text.Trim();
            FormData.Values["Серия и номер паспорта"] = tbPassportNumber.Text.Trim();
            FormData.Values["Дата выдачи"] = issueDate.ToString("dd.MM.yyyy");
            FormData.Values["Код подразделения"] = tbDivisionCode.Text.Trim();
            FormData.Values["Кем выдан"] = tbIssuedBy.Text.Trim();
            FormData.Values["Адрес по прописке"] = tbRegistrationAddress.Text.Trim();
            FormData.Values["Район по прописке"] = tbRegistrationDistrict.Text.Trim();
            FormData.Values["Адрес проживания"] = tbActualAddress.Text.Trim();
            FormData.Values["Район проживания"] = tbActualDistrict.Text.Trim();
            FormData.Values["Сканы паспорта"] = string.Join("; ", files);

            NavigationService.Navigate(new Pages.Contacts());
        }
    }
}
