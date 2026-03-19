using Diplom.ApplicationData;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace Diplom
{
    public partial class ProjectsWindow : Window
    {
        private List<Projects> _originalProjectsList;

        public ProjectsWindow()
        {
            InitializeComponent();
            _originalProjectsList = UchetEntities.GetContext().Projects.ToList();
            dgService.ItemsSource = _originalProjectsList;

            // Заполнение ComboBox для должности и статуса
            var positions = UchetEntities.GetContext().ResponsiblePosition.ToList();
            comboPosition.ItemsSource = positions;
            comboPosition.DisplayMemberPath = "Position"; // Замените на реальное свойство для отображения

            var statuses = UchetEntities.GetContext().Status.ToList();
            comboStatus.ItemsSource = statuses;
            comboStatus.DisplayMemberPath = "StatusCost"; // Замените на реальное свойство для отображения
        }

        private void btnSelectService_Click(object sender, RoutedEventArgs e)
        {
            EditProjects editProjects = new EditProjects((sender as Button).DataContext as Projects);
            editProjects.ShowDialog();
        }

        private void Window_Activated(object sender, EventArgs e)
        {
            dgService.ItemsSource = _originalProjectsList; // Обновление списка при активации окна
        }

        private void btnSelectFilter_Click(object sender, RoutedEventArgs e)
        {
            // Отмена фильтра при нажатии на кнопку
            comboPosition.SelectedItem = null;
            comboStatus.SelectedItem = null;
            dgService.ItemsSource = _originalProjectsList;
        }

        private void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            FilterProjects();
        }

        private void FilterProjects()
        {
            var filteredList = _originalProjectsList.AsQueryable();

            // Фильтрация по должности
            if (comboPosition.SelectedItem != null)
            {
                var selectedPosition = (ResponsiblePosition)comboPosition.SelectedItem;
                filteredList = filteredList.Where(p => p.ResponsiblePosition.ID_ResponsiblePosition == selectedPosition.ID_ResponsiblePosition);
            }

            // Фильтрация по статусу
            if (comboStatus.SelectedItem != null)
            {
                var selectedStatus = (Status)comboStatus.SelectedItem;
                filteredList = filteredList.Where(p => p.Status.ID_Status == selectedStatus.ID_Status);
            }

            dgService.ItemsSource = filteredList.ToList(); 
        }

        private void dgService_SelectionChanged(object sender, SelectionChangedEventArgs e) { }

        private void DataGridAdmin_LoadingRow(object sender, DataGridRowEventArgs e) { }

        private void dgService_Loaded(object sender, RoutedEventArgs e)
        {
            dgService.LoadingRow += DataGridAdmin_LoadingRow;
        }
    }
}
