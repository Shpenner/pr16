using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows;

namespace pr16
{
    public static class FormData
    {
        public static Dictionary<string, string> Values = new Dictionary<string, string>();

        public static void Error(string text)
        {
            MessageBox.Show(text, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        public static bool IsName(string text)
        {
            return Regex.IsMatch(text.Trim(), @"^\p{L}+([ '\-]\p{L}+)*$");
        }

        public static bool ValidFiles(string[] files)
        {
            if (files.Length == 0)
                return false;

            try
            {
                foreach (string file in files)
                {
                    FileInfo info = new FileInfo(file);
                    string extension = info.Extension.ToLower();

                    if (!info.Exists || info.Length == 0 || info.Length > 5 * 1024 * 1024)
                        return false;

                    if (extension != ".png" && extension != ".jpg" && extension != ".jpeg" && extension != ".pdf")
                        return false;
                }
            }
            catch
            {
                return false;
            }

            return true;
        }

        public static string[] ChooseFiles()
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Filter = "Документы|*.png;*.jpg;*.jpeg;*.pdf";
            dialog.Multiselect = true;

            if (dialog.ShowDialog() != true)
                return null;

            if (!ValidFiles(dialog.FileNames))
            {
                Error("Выберите документы PNG, JPEG или PDF размером не более 5 МБ каждый.");
                return null;
            }

            return dialog.FileNames;
        }
    }
}
