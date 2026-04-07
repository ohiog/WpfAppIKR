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
    /// Логика взаимодействия для ПроданныйТовар.xaml
    /// </summary>
    public partial class ПроданныйТовар : Window
    {
        private Workers _currentUser;

        public ПроданныйТовар(Workers user)
        {
            InitializeComponent();
            _currentUser = user;
            LoadSoldItems();
        }

        private void LoadSoldItems()
        {
            using (var db = new Model1())
            {
                var sold = db.Sold_item
                    .Where(s => s.Workers.ID == _currentUser.ID)
                    .Select(s => new
                    {
                        Товар = s.Goods.Name,
                        Дата = s.Date_of_sale
                    }).ToList();

                dgSold.ItemsSource = sold;
            }
        }

        private void btnBack_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
} 
