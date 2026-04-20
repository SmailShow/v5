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
    /// Логика взаимодействия для authWindow.xaml
    /// </summary>
    public partial class authWindow : Window
    {
        v5Entities bd = new v5Entities();
        public authWindow()
        {
            InitializeComponent();
        }

        private void authButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                users user = bd.users.FirstOrDefault(u => u.login == textBoxLog.Text && u.password == textBoxPass.Text);
                if (user != null)
                {
                    menuWindow menuWindow = new menuWindow(user);
                    menuWindow.Show();
                    Close();
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void guestButton_Click(object sender, RoutedEventArgs e)
        {
            menuWindow menuWindow = new menuWindow();
            menuWindow.Show();
            Close();
        }
    }
}
