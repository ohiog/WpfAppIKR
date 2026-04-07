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
using System.Windows.Shapes;

namespace WpfAppIKR.ModelEF
{
    /// <summary>
    /// Логика взаимодействия для Сотрудники.xaml
    /// </summary>
    public partial class Сотрудники : Window
    {
        private Workers _currentUser;

        public Сотрудники(Workers user)
        {
            InitializeComponent();
            _currentUser = user;
            LoadWorkers();
        }

        private void LoadWorkers()
        {
            using (var db = new Model1())
            {
                var workers = db.Workers.Select(w => new
                {
                    w.ID,
                    w.First_Name,
                    w.Login,
                    Роль = w.Roles
                }).ToList();

                dgWorkers.ItemsSource = workers;
            }
        }

        private void LoadWorkers(string searchText)
        {
            using (var db = new Model1())
            {
                var workers = db.Workers
                    .Where(w => w.First_Name.Contains(searchText) || w.Login.Contains(searchText))
                    .Select(w => new
                    {
                        w.ID,
                        w.First_Name,
                        w.Login,
                        Роль = w.Roles
                    }).ToList();

                dgWorkers.ItemsSource = workers;
            }
        }

        private void txtSearch_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                LoadWorkers();
            }
            else
            {
                LoadWorkers(txtSearch.Text);
            }
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (dgWorkers.SelectedItem == null)
            {
                MessageBox.Show("Выберите сотрудника для изменения!", "Внимание",
                               MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            dynamic selected = dgWorkers.SelectedItem;
            int id = selected.Id;

        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dgWorkers.SelectedItem == null)
            {
                MessageBox.Show("Выберите сотрудника для удаления!", "Внимание",
                               MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            dynamic selected = dgWorkers.SelectedItem;
            int id = selected.Id;

            var result = MessageBox.Show($"Удалить сотрудника \"{selected.FullName}\"?",
                                         "Подтверждение",
                                         MessageBoxButton.YesNo,
                                         MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                using (var db = new Model1())
                {
                    var worker = db.Workers.Find(id);
                    db.Workers.Remove(worker);
                    db.SaveChanges();
                }
                LoadWorkers();
                MessageBox.Show("Сотрудник удален!", "Успех",
                               MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}

