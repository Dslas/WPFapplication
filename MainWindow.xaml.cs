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

namespace Diplom
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        MainMenu mw = new MainMenu();
        string login = "admin";
        string password = "qwerty1234";
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            string q1 = Log.Text;
            string q2 = Pass.Password.ToString();

            if (login == q1 && password == q2)
            {
                mw.Show();
                Close();
            }
            else
            {
                MessageBox.Show("Вы ввели неправильный пароль. Пожалуйста, попробуйте еще раз.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }

        private void Window_Closed(object sender, EventArgs e)
        {

        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {

        }

        private void CB_Checked(object sender, RoutedEventArgs e)
        {

        }

        private void CB_Unchecked(object sender, RoutedEventArgs e)
        {

        }

        private void CB_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}

