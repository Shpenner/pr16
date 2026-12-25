using System;
using System.Windows;
using System.Windows.Controls;

namespace pr16.Pages
{
    public partial class Status : Page
    {
        private string[] files = new string[0];

        public Status()
        {
            InitializeComponent();
        }

        private void ChooseFile_Click(object sender, RoutedEventArgs e)
        {
            string[] selected = FormData.ChooseFiles();

            if (selected != null)
            {
                files = selected;
                tbMilitaryFile.Text = string.Join("; ", files);
            }
        }

        private void Next_Click(object sender, RoutedEventArgs e)
        {
            if (rbMilitaryYes.IsChecked != true && rbMilitaryNo.IsChecked != true)
            {
                FormData.Error("Выберите наличие военного билета или приписного удостоверения.");
                return;
            }

            if (rbMilitaryYes.IsChecked == true && !FormData.ValidFiles(files))
            {
                FormData.Error("Прикрепите сканы военного билета или приписного удостоверения.");
                return;
            }

            FormData.Values["Сирота"] = (cbOrphan.IsChecked == true).ToString();
            FormData.Values["Инвалид"] = (cbDisabled.IsChecked == true).ToString();
            FormData.Values["Малообеспеченный"] = (cbLowIncome.IsChecked == true).ToString();
            FormData.Values["Военный билет"] = (rbMilitaryYes.IsChecked == true).ToString();
            FormData.Values["Сканы военного билета"] = rbMilitaryYes.IsChecked == true ? string.Join("; ", files) : "";

            NavigationService.Navigate(new pr16.Passport());
        }
    }
}
