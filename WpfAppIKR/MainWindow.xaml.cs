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
using WpfAppIKR.ModelEF;

namespace WpfAppIKR
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private Workers _currentUser;

        public MainWindow(Workers user)
        {
            InitializeComponent();
            _currentUser = user;

            lblWelcome.Text = "Добро пожаловать, " + user.FullName;
            lblRole.Text = "Роль: " + user.Roles.Name;

            if (user.Roles.Name != "Администратор")
                btnGoods.Visibility = Visibility.Collapsed;

            if (user.Roles.Name != "Продавец")
                btnSold.Visibility = Visibility.Collapsed;

            if (user.Roles.Name != "Директор")
                btnWorkers.Visibility = Visibility.Collapsed;
        }

        private void btnGoods_Click(object sender, RoutedEventArgs e)
        {
            Товары goods = new Товары();
            goods.Show();
        }

        private void btnSold_Click(object sender, RoutedEventArgs e)
        {
            ПроданныйТовар sold = new ПроданныйТовар(_currentUser);
            sold.Show();
        }

        private void btnWorkers_Click(object sender, RoutedEventArgs e)
        {
            Сотрудники workers = new Сотрудники(_currentUser);
            workers.Show();
        }

        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            Авторизация auth = new Авторизация();
            auth.Show();
            this.Close();
        }
    }
}   

