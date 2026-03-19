using Diplom.ApplicationData;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.Entity; // Добавьте это пространство имен
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Diplom
{
    public partial class StagesWindow : Window
    {
        private List<Stages> _originalStagesList;

        public StagesWindow()
        {
            InitializeComponent();
            LoadStages();

            comboPosition.ItemsSource = UchetEntities.GetContext().ResponsiblePosition.ToList();
            comboPosition.DisplayMemberPath = "Position";

            comboStatus.ItemsSource = UchetEntities.GetContext().Status.ToList();
            comboStatus.DisplayMemberPath = "StatusCost";

            // Заполняем ComboBox проектами как объектами
            comboStageName.ItemsSource = UchetEntities.GetContext().Projects.ToList();
            comboStageName.DisplayMemberPath = "Name"; // Указываем, что для отображения нужно использовать поле Name
        }

        private void LoadStages()
        {
            var context = UchetEntities.GetContext();
            _originalStagesList = context.Stages
                .Include(s => s.Projects)
                .Include(s => s.Responsible)
                .Include(s => s.ResponsiblePosition)
                .Include(s => s.Status)
                .Include(s => s.Stage_Equipment.Select(se => se.PriceEquipment)) // исправлено для правильной навигации
                .Include(s => s.Stage_Work.Select(sw => sw.PriceWork)) // исправлено для правильной навигации
                .Include(s => s.Stage_Material.Select(sm => sm.PriceMaterial)) // исправлено для правильной навигации
                .ToList();

            dgService.ItemsSource = _originalStagesList;
        }

        private void btnSelectService_Click(object sender, RoutedEventArgs e)
        {
            var stage = (sender as Button).DataContext as Stages;
            var editWindow = new EditStages(stage);
            if (editWindow.ShowDialog() == true)
            {
                LoadStages(); // Обновляем список после редактирования
            }
        }

        private void Window_Activated(object sender, EventArgs e)
        {
            LoadStages(); // Обновление списка при активации окна
        }

        private void btnSelectFilter_Click(object sender, RoutedEventArgs e)
        {
            ResetFilters();
        }

        private void ResetFilters()
        {
            comboPosition.SelectedItem = null;
            comboStatus.SelectedItem = null;
            dateStart.SelectedDate = null;
            dateEnd.SelectedDate = null;
            comboStageName.SelectedItem = null;
            dgService.ItemsSource = _originalStagesList;
        }

        private void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void DatePicker_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            var filteredList = _originalStagesList.AsQueryable();

            // Обрабатываем выбранный проект как объект
            if (comboStageName.SelectedItem is Projects selectedProject)
            {
                filteredList = filteredList.Where(s => s.ID_Project == selectedProject.ID_Project); // Используем правильное имя свойства
            }

            if (comboPosition.SelectedItem is ResponsiblePosition selectedPosition)
            {
                filteredList = filteredList.Where(s => s.ResponsiblePosition.ID_ResponsiblePosition == selectedPosition.ID_ResponsiblePosition);
            }

            if (comboStatus.SelectedItem is Status selectedStatus)
            {
                filteredList = filteredList.Where(s => s.Status.ID_Status == selectedStatus.ID_Status);
            }

            if (dateStart.SelectedDate.HasValue)
            {
                var startDate = dateStart.SelectedDate.Value;
                filteredList = filteredList.Where(s => s.Start_Date >= startDate);
            }

            if (dateEnd.SelectedDate.HasValue)
            {
                var endDate = dateEnd.SelectedDate.Value;
                filteredList = filteredList.Where(s => s.End_Date <= endDate);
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
