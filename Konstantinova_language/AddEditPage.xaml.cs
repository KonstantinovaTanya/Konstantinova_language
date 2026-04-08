using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Konstantinova_language
{
    /// <summary>
    /// Логика взаимодействия для AddEditPage.xaml
    /// </summary>
    public partial class AddEditPage : Page
    {
        private Client currentClient = new Client();
        public AddEditPage(Client selectedClient)
        {
            InitializeComponent();

            if (selectedClient != null)
            {
                currentClient = selectedClient;
                IDTextBlock.Visibility = Visibility.Visible;
                IDTextBox.Visibility = Visibility.Visible;
                IDTextBox.Text = currentClient.ID.ToString();

                if (currentClient.GenderCode == "м")
                    MaleRadio.IsChecked = true;
                else if (currentClient.GenderCode == "ж")
                    FemaleRadio.IsChecked = true;

                if (currentClient.Birthday > DateTime.MinValue)
                    BirthDatePicker.SelectedDate = currentClient.Birthday;
            }
            else
            {
                currentClient.RegistrationDate = DateTime.Now;
                IDTextBlock.Visibility = Visibility.Hidden;
                IDTextBox.Visibility = Visibility.Hidden;
            }

            DataContext = currentClient;
        }


        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();

            int maxNameLength = 50;

            if (string.IsNullOrWhiteSpace(currentClient.FirstName))
                errors.AppendLine("Укажите фамилию");
            else if (currentClient.FirstName.Length > maxNameLength)
                errors.AppendLine($"Фамилия не может быть длиннее {maxNameLength} символов");
            else if (!currentClient.FirstName.All(ch => char.IsLetter(ch) || ch == ' ' || ch == '-'))
                errors.AppendLine("Фамилия может содержать только буквы и следующие символы: пробел и дефис");

            if (string.IsNullOrWhiteSpace(currentClient.LastName))
                errors.AppendLine("Укажите имя");
            else if (currentClient.LastName.Length > maxNameLength)
                errors.AppendLine($"Имя не может быть длиннее {maxNameLength} символов");
            else if (!currentClient.LastName.All(ch => char.IsLetter(ch) || ch == ' ' || ch == '-'))
                errors.AppendLine("Имя может содержать только буквы и следующие символы: пробел и дефис");

            if (!string.IsNullOrWhiteSpace(currentClient.Patronymic) && currentClient.Patronymic.Length > maxNameLength)
                errors.AppendLine($"Отчество не может быть длиннее {maxNameLength} символов");
            else if (!string.IsNullOrWhiteSpace(currentClient.Patronymic) && !currentClient.Patronymic.All(ch => char.IsLetter(ch) || ch == ' ' || ch == '-'))
                errors.AppendLine("Отчество может содержать только буквы и следующие символы: пробел и дефис");

            if (string.IsNullOrWhiteSpace(currentClient.Email))
                errors.AppendLine("Укажите email");
            else 
            {
                string pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-].[a-zA-Z]{2,}";
                if (!Regex.IsMatch(currentClient.Email, pattern)) errors.AppendLine("Укажите корректную почту");
            }

            if (string.IsNullOrWhiteSpace(currentClient.Phone))
                errors.AppendLine("Укажите номер телефона");
            else if (!currentClient.Phone.All(ch => char.IsDigit(ch) ||ch == '+' || ch == '-' || ch == '(' || ch == ')' || ch == ' '))
                errors.AppendLine("Телефон может содержать только цифры и символы: + - ( ) пробел");
            else
            {
                string ph = new string(currentClient.Phone.Where(char.IsDigit).ToArray());
                if (ph.Length < 10 || ph.Length > 12)
                {
                    errors.AppendLine("Телефон должен содержать 10-12 цифр");
                }
                else
                {
                    char firstDigit = ph[0];
                    if (firstDigit != '7' && firstDigit != '8' && firstDigit != '3')
                    {
                        errors.AppendLine("Телефон должен начинаться с 7, 8 или 3");
                    }
                }
            }

            if (BirthDatePicker.SelectedDate.HasValue)
            {
                if (BirthDatePicker.SelectedDate.Value > DateTime.Today)
                    errors.AppendLine("Дата рождения не может быть в будущем");
                else
                    currentClient.Birthday = BirthDatePicker.SelectedDate.Value.Date;
            }
            else
            {
                errors.AppendLine("Укажите дату рождения");
            }


            if (MaleRadio.IsChecked == true)
                currentClient.GenderCode = "м"; 
            else if (FemaleRadio.IsChecked == true)
                currentClient.GenderCode = "ж";

            if (FemaleRadio.IsChecked == false && MaleRadio.IsChecked == false)
                errors.AppendLine("Укажите пол");

            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString());
                return;
            }

            if (currentClient.ID == 0)
                Konstantinova_languageEntities.GetContext().Client.Add(currentClient);

            try
            {
                Konstantinova_languageEntities.GetContext().SaveChanges();

                DataContext = null;
                DataContext = currentClient;
                MessageBox.Show("Информация сохранена");
                Manager.MainFrame.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }
        }

        private void ChangePictureBtn_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog myOpenFileDialog = new OpenFileDialog();
            myOpenFileDialog.Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
            if (myOpenFileDialog.ShowDialog() == true)
            {
                string fullPath = myOpenFileDialog.FileName;
                string fileName = System.IO.Path.GetFileName(fullPath);

                string projectPath = System.IO.Path.GetFullPath(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\.."));
                string clientFolder = System.IO.Path.Combine(projectPath, "Клиенты");

                string destPath = System.IO.Path.Combine(clientFolder, fileName);

                System.IO.File.Copy(fullPath, destPath, true);

                string relativePath = $"Клиенты\\{fileName}";

                currentClient.PhotoPath = relativePath;

                LogoImage.Source = new BitmapImage(new Uri(fullPath));
            }
        }
    }
}
