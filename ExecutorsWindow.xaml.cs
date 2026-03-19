using Diplom.ApplicationData;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Diplom
{
    public partial class ExecutorsWindow : Window
    {
        private List<Executors> _originalExecutorsList;

        public ExecutorsWindow()
        {
            InitializeComponent();
            _originalExecutorsList = UchetEntities.GetContext().Executors.ToList(); // Инициализация списка исполнителей

            // Заполнение ComboBox для категории
            var categories = UchetEntities.GetContext().ExecutorCategory.ToList();
            comboCategory.ItemsSource = categories;
            comboCategory.DisplayMemberPath = "Category";

            // Заполнение ComboBox для статусов
            var statuses = UchetEntities.GetContext().ExecutorStatus.ToList();
            comboStatus.ItemsSource = statuses;
            comboStatus.DisplayMemberPath = "Status";

            dgService.ItemsSource = _originalExecutorsList; // Установка источника данных для DataGrid
        }

        private void btnSelectService_Click(object sender, RoutedEventArgs e)
        {
            var selectedExecutor = (sender as Button).DataContext as Executors;
            EditExecutors editExecutors = new EditExecutors(selectedExecutor);

            if (editExecutors.ShowDialog() == true) // Проверяем результат диалога
            {
                // Обновляем данные в таблице после сохранения
                RefreshDataGrid();
            }
        }

        private void RefreshDataGrid()
        {
            _originalExecutorsList = UchetEntities.GetContext().Executors.ToList();
            dgService.ItemsSource = _originalExecutorsList; 
        }

        private void Window_Activated(object sender, EventArgs e)
        {
            dgService.ItemsSource = _originalExecutorsList; // Обновление списка при активации окна
        }

        private void btnSelectFilter_Click(object sender, RoutedEventArgs e)
        {
            // Возвращение к исходному состоянию
            comboCategory.SelectedItem = null;
            comboStatus.SelectedItem = null;
            dgService.ItemsSource = _originalExecutorsList; // Возврат к исходному списку
        }

        private void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            FilterExecutors(); // Фильтрация исполнителей
        }

        private void FilterExecutors()
        {
            var filteredList = _originalExecutorsList.AsQueryable(); 

   
            if (comboCategory.SelectedItem != null)
            {
                var selectedCategory = (ExecutorCategory)comboCategory.SelectedItem;
                filteredList = filteredList.Where(exec => exec.ExecutorCategory.ID_ExecutorCategory == selectedCategory.ID_ExecutorCategory);
            }

            if (comboStatus.SelectedItem != null)
            {
                var selectedStatus = (ExecutorStatus)comboStatus.SelectedItem;
                filteredList = filteredList.Where(exec => exec.ExecutorStatus.ID_ExecutorStatus == selectedStatus.ID_ExecutorStatus);
            }

            dgService.ItemsSource = filteredList.ToList(); 
        }

        private void dgService_SelectionChanged(object sender, SelectionChangedEventArgs e) { }

        private void DataGridAdmin_LoadingRow(object sender, DataGridRowEventArgs e) { }
    }
}
