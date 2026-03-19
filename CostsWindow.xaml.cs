using Diplom.ApplicationData;
using System;
using System.Collections.Generic;
using System.ComponentModel;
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
    /// Логика взаимодействия для CostsWindow.xaml
    /// </summary>
    public partial class CostsWindow : Window
    {
        private Costs _curentList = new Costs();

        public CostsWindow()
        {
            InitializeComponent();
            dgService.ItemsSource = UchetEntities.GetContext().Costs.ToList();
        }
        private void btnSelectService_Click(object sender, RoutedEventArgs e)
        {
            EditCosts editCosts = new EditCosts((sender as Button).DataContext as Costs);
            editCosts.ShowDialog();
        }
        private void Window_Activated(object sender, EventArgs e)
        {
            dgService.ItemsSource = UchetEntities.GetContext().Costs.ToList();
        }
        private void btnSelectFilter_Click(object sender, RoutedEventArgs e)
        {
            AnalysisCostsWindow AnalysisCosts = new AnalysisCostsWindow();
            AnalysisCosts.ShowDialog();
        }

        private void dgService_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void btnSelectVoz_Click(object sender, RoutedEventArgs e)
        {
            ICollectionView view = CollectionViewSource.GetDefaultView(dgService.ItemsSource);
            view.SortDescriptions.Clear();
            view.SortDescriptions.Add(new SortDescription("Платежи.Сумма_платежа", ListSortDirection.Ascending));
            dgService.ItemsSource = null;
            dgService.ItemsSource = view;
        }

        private void DataGridAdmin_LoadingRow(object sender, DataGridRowEventArgs e)
        {

        }

        private void dgService_Loaded(object sender, RoutedEventArgs e)
        {
            dgService.LoadingRow += DataGridAdmin_LoadingRow;
        }
    }
}
