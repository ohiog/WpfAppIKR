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
using WpfAppIKR.ModelEF;

namespace WpfAppIKR.ModelEF
{
    /// <summary>
    /// Логика взаимодействия для Товары.xaml
    /// </summary>
    public partial class Товары : Window
    {
        public Товары()
        {
            InitializeComponent();
            LoadGoods();
        }

            private void LoadGoods()
            {
            using (var db = new Model1())
            {
                    // Вывод всех товаров из таблицы Goods
                    var goods = db.Goods.Select(g => new
                    {
                        g.Id,
                        g.Name
                    }).ToList();

                    dgGoods.ItemsSource = goods;
                }
            }

            private void btnBack_Click(object sender, RoutedEventArgs e)
            {
                // Закрываем форму товаров
                this.Close();
            }
        
    }
}
    

