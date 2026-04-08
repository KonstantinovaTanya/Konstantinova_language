using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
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
    /// Логика взаимодействия для ClientPage.xaml
    /// </summary>
    public partial class ClientPage : Page
    {
        
        List<Client> CurrentPageList = new List<Client>();
        List<Client> TableList;
        public ClientPage()
        {
            InitializeComponent();
            var currentClient = Konstantinova_languageEntities.GetContext().Client.ToList();
            ClientListView.ItemsSource = currentClient;
            TableList = currentClient;
            PageSizeCB.SelectedIndex = 0;

            GenderComboBox.SelectedIndex = 0;
            SortComboBox.SelectedIndex = 0;
            UpdateClient();
        }

        private void UpdateClient()
        {
            var currentClient = Konstantinova_languageEntities.GetContext().Client.ToList();
            ClientListView.ItemsSource = currentClient;

            string searchText = TBoxSearch.Text?.ToLower() ?? "";

            string cleanSearchText = new string(searchText.Where(c => char.IsDigit(c)).ToArray());

            if (cleanSearchText.StartsWith("8"))
            {
                cleanSearchText = "7" + cleanSearchText.Substring(1);
            }

            currentClient = currentClient.Where(p =>

                    ($"{p.LastName} {p.FirstName} {p.Patronymic}".ToLower().Contains(searchText) ||

                    (!string.IsNullOrEmpty(p.Email) && p.Email.ToLower().Contains(searchText)) ||

                    (!string.IsNullOrEmpty(p.Phone) && !string.IsNullOrEmpty(cleanSearchText) &&
                     new string(p.Phone.Where(c => char.IsDigit(c)).ToArray()).Contains(cleanSearchText)))).ToList();

            switch (GenderComboBox.SelectedIndex)
            {
                case 1:
                    currentClient = currentClient.Where(p => (p.GenderCode == "ж")).ToList(); break;
                case 2:
                    currentClient = currentClient.Where(p => (p.GenderCode == "м")).ToList(); break;
            }

            switch (SortComboBox.SelectedIndex)
            {
                case 1:
                    currentClient = currentClient.OrderBy(p => p.FirstName).ToList(); break;
                case 2:
                    currentClient = currentClient.OrderByDescending(p => p.LastVisitDate).ToList(); break;
                case 3:
                    currentClient = currentClient.OrderByDescending(p => p.countLesson).ToList(); break;
            }

            ClientListView.ItemsSource = currentClient;

            TableList = currentClient;

            ChangePage(0, 0);
        }

        int CountRecords;
        int CountPage;
        int CurrentPage = 0;
        int PageSize;

        private void ChangePage(int direction, int? selectedPage)
        {
            CurrentPageList.Clear();
            CountRecords = TableList.Count;
            CountPage = (int)Math.Ceiling((double)CountRecords / PageSize);

            if (selectedPage.HasValue)
            {
                if (selectedPage >= 0 && selectedPage < CountPage)
                    CurrentPage = selectedPage.Value;
            }
            else
            {
                int newPage = CurrentPage + (direction == 1 ? -1 : direction == 2 ? 1 : 0);
                if (newPage >= 0 && newPage < CountPage)
                    CurrentPage = newPage;
            }

            CurrentPageList.Clear();
            int startIndex = CurrentPage * PageSize;
            int endIndex = Math.Min(startIndex + PageSize, CountRecords);

            for (int i = startIndex; i < endIndex; i++)
            {
                CurrentPageList.Add(TableList[i]);
            }

            PageListBox.Items.Clear();
            for (int i = 1; i <= CountPage; i++)
            {
                PageListBox.Items.Add(i);
            }
            PageListBox.SelectedIndex = CurrentPage;

            PageTextBlock.Text = $"{endIndex} из {CountRecords}";

            ClientListView.ItemsSource = CurrentPageList;
            ClientListView.Items.Refresh();
        }
        private void ClientListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            
        }

        private void LeftDirBtn_Click(object sender, RoutedEventArgs e)
        {
            ChangePage(1, null);
        }

        private void RightDirBtn_Click(object sender, RoutedEventArgs e)
        {
            ChangePage(2, null);
        }

        private void PageListBox_MouseUp(object sender, MouseButtonEventArgs e)
        {
            ChangePage(0, Convert.ToInt32(PageListBox.SelectedItem.ToString()) - 1);
        }

        private void PageSizeCB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (PageSizeCB.SelectedIndex == 0)
                PageSize = 10;
            else if (PageSizeCB.SelectedIndex == 1)
                PageSize = 50;
            else if (PageSizeCB.SelectedIndex == 2)
                PageSize = 200;
            else if (PageSizeCB.SelectedIndex == 3)
                PageSize = CountRecords;

            CurrentPage = 0;
            ChangePage(0, 0);
        }

        private void DeleteBtn_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show($"Вы действительно хотите удалить клиента ?", "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    var currentClient = (sender as Button).DataContext as Client;

                    var currentClientServices = Konstantinova_languageEntities.GetContext().ClientService.ToList();

                    currentClientServices = currentClientServices.Where(p => p.ClientID == currentClient.ID).ToList();

                    if (currentClientServices.Count != 0)
                    {
                        MessageBox.Show("Невозможно удалить, так как есть информация о посещениях");
                    }
                    else
                    {
                        Konstantinova_languageEntities.GetContext().Client.Remove(currentClient);
                        Konstantinova_languageEntities.GetContext().SaveChanges();

                        ClientListView.ItemsSource = Konstantinova_languageEntities.GetContext().Service.ToList();
                        UpdateClient();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message.ToString());
                }
            }
        }

        private void TBoxSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateClient();
        }

        private void SortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateClient();
        }

        private void GenderComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateClient();
        }

        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(new AddEditPage(null));
        }

        private void EditBtn_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(new AddEditPage((sender as Button).DataContext as Client));
        }
    }
}
