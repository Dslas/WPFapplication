using Diplom.ApplicationData;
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

namespace Diplom
{
    /// <summary>
    /// Логика взаимодействия для MainMenu.xaml
    /// </summary>
    public partial class MainMenu : Window
    {
        public MainMenu()
        {
            InitializeComponent();
        }
        private void Spi_Click(object sender, RoutedEventArgs e)
        {
            ProjectsWindow projectsWindow = new ProjectsWindow();
            projectsWindow.Show();             
        }

        private void Stages_Click(object sender, RoutedEventArgs e)
        {
            StagesWindow stagesWindow = new StagesWindow();
            stagesWindow.ShowDialog();
        }

        private void Window_Activated(object sender, EventArgs e)
        {

        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            var PaymentForDelete = UchetEntities.GetContext().Projects.ToList();
            try
            {
                UchetEntities.GetContext().Projects.RemoveRange(PaymentForDelete);
                UchetEntities.GetContext().SaveChanges();
                UchetEntities.GetContext().SaveChanges();


            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message.ToString());
            }
            Application.Current.Shutdown();
            Close();
            Close();
            Close();
        }

        private void Costs_Click(object sender, RoutedEventArgs e)
        {
            CostsWindow costsWindow = new CostsWindow();
            costsWindow.ShowDialog();
        }

        private void Executors_Click(object sender, RoutedEventArgs e)
        {
            ExecutorsWindow executorsWindow = new ExecutorsWindow();
            executorsWindow.ShowDialog();
        }
    }
}
