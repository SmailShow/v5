using Microsoft.Win32;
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

namespace WpfApp1.windows
{
    /// <summary>
    /// Логика взаимодействия для addEditProdWindow.xaml
    /// </summary>
    public partial class addEditProdWindow : Window
    {
        v5Entities bd = new v5Entities();
        Uri uri = new Uri("/images/picture.png", UriKind.RelativeOrAbsolute);
        products pr;

        public addEditProdWindow()
        {
            InitializeComponent();

            comboboxLoad();
        }

        public addEditProdWindow(products product)
        {
            InitializeComponent();

            pr = bd.products.Find(product.id);

            comboboxLoad();

            textBoxArticle.Text = pr.article;
            textBoxName.Text = pr.name;
            textBoxPrice.Text = pr.price.ToString();
            textBoxDiscount.Text = pr.discount.ToString();
            textBoxQuantity.Text = pr.quantity.ToString();
            textBoxDescription.Text = pr.description;

            comboboxUnits.SelectedValue = pr.idUnit;
            comboboxDeliveries.SelectedIndex = (int)pr.idDelivery - 1;
            comboboxManufacturers.SelectedIndex = (int)pr.idManufacturer - 1; 
            comboboxCategories.SelectedIndex = (int)pr.idCategory - 1;

            uri = new Uri(pr.photo, UriKind.RelativeOrAbsolute);

            image.Source = new BitmapImage(uri);

            delBut.IsEnabled = true;
        }

        public void comboboxLoad()
        {
            comboboxUnits.ItemsSource = bd.units.ToList();
            comboboxDeliveries.ItemsSource = bd.deliveries.ToList();
            comboboxManufacturers.ItemsSource = bd.manufacturers.ToList();
            comboboxCategories.ItemsSource = bd.categories.ToList();
        }

        private void addPhotoButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                OpenFileDialog openFileDialog = new OpenFileDialog();

                openFileDialog.Title = "Выберите фото";

                var r = openFileDialog.ShowDialog();

                uri = new Uri(openFileDialog.FileName, UriKind.RelativeOrAbsolute);

                image.Source = new BitmapImage(uri);

                delBut.IsEnabled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void delPhotoButton_Click(object sender, RoutedEventArgs e)
        {
            uri = new Uri("/images/picture.png", UriKind.RelativeOrAbsolute);

            image.Source = new BitmapImage(uri);

            delBut.IsEnabled = false;
        }

        private void saveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (pr != null)
                {
                    if (!string.IsNullOrEmpty(textBoxArticle.Text) && !string.IsNullOrEmpty(textBoxName.Text) &&
                        !string.IsNullOrEmpty(textBoxPrice.Text) && !string.IsNullOrEmpty(textBoxDiscount.Text) &&
                        !string.IsNullOrEmpty(textBoxQuantity.Text) && !string.IsNullOrEmpty(textBoxDescription.Text) &&
                        comboboxUnits != null && comboboxDeliveries != null && comboboxManufacturers != null && comboboxCategories != null)
                    {
                        var cmbUnit = comboboxUnits.SelectedItem as units;
                        var cmbDel = comboboxDeliveries.SelectedItem as deliveries;
                        var cmbMan = comboboxManufacturers.SelectedItem as manufacturers;
                        var cmbCat = comboboxCategories.SelectedItem as categories;

                        pr.article = textBoxArticle.Text;
                        pr.name = textBoxName.Text;
                        pr.idUnit = cmbUnit.id;
                        pr.price = Convert.ToInt32(textBoxPrice.Text);
                        pr.idDelivery = cmbDel.id;
                        pr.idManufacturer = cmbMan.id;
                        pr.idCategory = cmbCat.id;
                        pr.discount = Convert.ToInt32(textBoxDiscount.Text);
                        pr.quantity = Convert.ToInt32(textBoxQuantity.Text);
                        pr.description = textBoxDescription.Text;
                        pr.photo = uri.ToString();

                        bd.SaveChanges();
                        MessageBox.Show("Товар добавлен", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                        this.DialogResult = true;
                        Close();
                    } 
                }
                else if (!string.IsNullOrEmpty(textBoxArticle.Text) && !string.IsNullOrEmpty(textBoxName.Text) &&
                        !string.IsNullOrEmpty(textBoxPrice.Text) && !string.IsNullOrEmpty(textBoxDiscount.Text) &&
                        !string.IsNullOrEmpty(textBoxQuantity.Text) && !string.IsNullOrEmpty(textBoxDescription.Text) &&
                        comboboxUnits != null && comboboxDeliveries != null && comboboxManufacturers != null && comboboxCategories != null)
                {
                    var cmbUnit = comboboxUnits.SelectedItem as units;
                    var cmbDel = comboboxDeliveries.SelectedItem as deliveries;
                    var cmbMan = comboboxManufacturers.SelectedItem as manufacturers;
                    var cmbCat = comboboxCategories.SelectedItem as categories;

                    products product = new products()
                    {
                        id = bd.products.Count() + 1,
                        article = textBoxArticle.Text,
                        name = textBoxName.Text,
                        idUnit = cmbUnit.id,
                        price = Convert.ToInt32(textBoxPrice.Text),
                        idDelivery = cmbDel.id,
                        idManufacturer = cmbMan.id,
                        idCategory = cmbCat.id,
                        discount = Convert.ToInt32(textBoxDiscount.Text),
                        quantity = Convert.ToInt32(textBoxQuantity.Text),
                        description = textBoxDescription.Text,
                        photo = uri.ToString()
                    };

                    bd.products.Add(product);
                    bd.SaveChanges();
                    MessageBox.Show("Товар добавлен", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    this.DialogResult = true;
                    Close();
                }
            }
            catch (Exception ex) 
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
