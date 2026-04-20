using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace WpfApp1.windows
{
    /// <summary>
    /// Логика взаимодействия для menuWindow.xaml
    /// </summary>
    public partial class menuWindow : Window
    {
        v5Entities bd = new v5Entities();
        int cmbs = 2;
        public menuWindow()
        {
            InitializeComponent();
            Title = "Меню: Гость";

            listProd.ItemsSource = bd.products.ToList();
        }

        public menuWindow(users user)
        {
            InitializeComponent();
            textBlockFIO.Text = user.name;

            switch (user.idRole)
            {
                case 1:
                    Title = "Меню: Администратор";
                    listProd.MouseDoubleClick += listProd_MouseDoubleClick;
                    gridButtons.Visibility = Visibility.Visible;
                    break;
                case 2:
                    Title = "Меню: Менеджер";
                    break;
                case 3:
                    Title = "Меню: Клиент";
                    break;
            }

            if (user.idRole != 3)
            {
                gridSearching.Visibility = Visibility.Visible;
            }
            refresh();
        }

        private void exitButton_Click(object sender, RoutedEventArgs e)
        {
            authWindow authWindow = new authWindow();
            authWindow.Show();
            Close();
        }

        private void addProdButton_Click(object sender, RoutedEventArgs e)
        {
            addEditProdWindow addEditProdWindow = new addEditProdWindow();
            if (addEditProdWindow.ShowDialog() == true)
            {
                refresh();
            }
        }

        private void delProdButton_Click(object sender, RoutedEventArgs e)
        {
            var prod = listProd.SelectedItem as products;

            if (prod != null)
            {
                orderDetails ord = bd.orderDetails.FirstOrDefault(o => o.idProduct == prod.id);
                if (ord != null)
                {
                    MessageBox.Show("Этот товар уже есть в заказе", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                else
                {
                    var pr = bd.products.Find(prod.id);

                    bd.products.Remove(pr);

                    bd.SaveChanges();
                    refresh();
                }
            }
            else
            {
                MessageBox.Show("Выберите товар", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Search_SelectionChanged(object sender, EventArgs e)
        {
            var cmb = (ComboBox)sender;
            if (cmb.Name == "comboboxSortPrice")
            {
                cmbs = 0;
            }
            else if (cmb.Name == "comboboxSortQunatity")
            {
                cmbs = 1;
            }
            refresh();
        }


        public void refresh()
        {
            if (listProd == null)
                return;

            var prod = bd.products.AsNoTracking().AsQueryable();

            var text = textBoxSearch.Text.Trim();
            var sortPrice = comboboxSortPrice.SelectedItem as ComboBoxItem;
            var sortQuantity = comboboxSortQunatity.SelectedItem as ComboBoxItem;
            var sortDiscount = comboboxDiscount.SelectedItem as ComboBoxItem;

            if (!string.IsNullOrEmpty(text))
            {
                prod = prod.Where(p => p.name.ToLower().Contains(text));
            }
            //Сортировка по цене
            if (cmbs == 0)
            {
                if (sortPrice != null)
                {
                    if (sortPrice.Tag.ToString() == "asc")
                    {
                        prod = prod.OrderBy(p => p.price);
                    }
                    else
                    {
                        prod = prod.OrderByDescending(p => p.price);
                    }
                }
            }
            //Сортировка по количеству
            if (cmbs == 1)
            {
                if (sortQuantity != null)
                {
                    if (sortQuantity.Tag.ToString() == "asc")
                    {
                        prod = prod.OrderBy(p => p.quantity);
                    }
                    else
                    {
                        prod = prod.OrderByDescending(p => p.quantity);
                    }
                }
            }
            if (sortDiscount != null && sortDiscount.Tag.ToString() != "0")
            {
                if (sortDiscount.Tag.ToString() == "1")
                {
                    prod = prod.Where(p => p.discount >= 0 && p.discount < 11);
                }
                else if (sortDiscount.Tag.ToString() == "2")
                {
                    prod = prod.Where(p => p.discount >= 11 && p.discount < 15);
                }
                else if (sortDiscount.Tag.ToString() == "3")
                {
                    prod = prod.Where(p => p.discount >= 15);
                }
            }

            listProd.ItemsSource = prod.ToList();
        }

        private void listProd_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            var prod = listProd.SelectedItem as products;

            if (prod != null)
            {
                var pr = bd.products.Find(prod.id);

                addEditProdWindow addEditProdWindow = new addEditProdWindow(pr);
                if (addEditProdWindow.ShowDialog() == true)
                {
                    refresh();
                }

            }
            else
            {
                MessageBox.Show("Выберите товар", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
