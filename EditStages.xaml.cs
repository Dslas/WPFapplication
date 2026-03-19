using Diplom.ApplicationData;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Diplom
{
    public partial class EditStages : Window
    {
        private Stages _currentStage;
        private UchetEntities _context = UchetEntities.GetContext();

        public EditStages(Stages selectedStage = null)
        {
            InitializeComponent();

            _currentStage = selectedStage ?? new Stages();
            _currentStage.Stage_Equipment = _currentStage.Stage_Equipment ?? new HashSet<Stage_Equipment>();
            _currentStage.Stage_Work = _currentStage.Stage_Work ?? new HashSet<Stage_Work>();
            _currentStage.Stage_Material = _currentStage.Stage_Material ?? new HashSet<Stage_Material>();

            DataContext = _currentStage;

            // Загрузка справочников
            cmboxProject.ItemsSource = _context.Projects.ToList();
            cmboxResponsible.ItemsSource = _context.Responsible.ToList();
            cmboxResponsiblePosition.ItemsSource = _context.ResponsiblePosition.ToList();
            cmboxStatus.ItemsSource = _context.Status.ToList();

            cmboxEquipment.ItemsSource = _context.PriceEquipment.ToList();
            cmboxWork.ItemsSource = _context.PriceWork.ToList();
            cmboxMaterial.ItemsSource = _context.PriceMaterial.ToList();
        }

        private void AddEquipment_Click(object sender, RoutedEventArgs e)
        {
            if (cmboxEquipment.SelectedItem is PriceEquipment equipment &&
                int.TryParse(txtEquipmentQuantity.Text, out int quantity))
            {
                _currentStage.Stage_Equipment.Add(new Stage_Equipment
                {
                    PriceEquipment = equipment,
                    Quantity = quantity
                });
                dgEquipment.Items.Refresh();
            }
        }

        private void RemoveEquipment_Click(object sender, RoutedEventArgs e)
        {
            if (dgEquipment.SelectedItem is Stage_Equipment item)
            {
                _currentStage.Stage_Equipment.Remove(item);
                dgEquipment.Items.Refresh();
            }
        }

        private void AddWork_Click(object sender, RoutedEventArgs e)
        {
            if (cmboxWork.SelectedItem is PriceWork work &&
                int.TryParse(txtWorkHours.Text, out int hours))
            {
                _currentStage.Stage_Work.Add(new Stage_Work
                {
                    PriceWork = work,
                    Hours = hours
                });
                dgWork.Items.Refresh();
            }
        }

        private void RemoveWork_Click(object sender, RoutedEventArgs e)
        {
            if (dgWork.SelectedItem is Stage_Work item)
            {
                _currentStage.Stage_Work.Remove(item);
                dgWork.Items.Refresh();
            }
        }

        private void AddMaterial_Click(object sender, RoutedEventArgs e)
        {
            if (cmboxMaterial.SelectedItem is PriceMaterial material &&
                int.TryParse(txtMaterialQuantity.Text, out int quantity))
            {
                _currentStage.Stage_Material.Add(new Stage_Material
                {
                    PriceMaterial = material,
                    Quantity = quantity
                });
                dgMaterial.Items.Refresh();
            }
        }

        private void RemoveMaterial_Click(object sender, RoutedEventArgs e)
        {
            if (dgMaterial.SelectedItem is Stage_Material item)
            {
                _currentStage.Stage_Material.Remove(item);
                dgMaterial.Items.Refresh();
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Привязка основных данных
                if (cmboxProject.SelectedItem is Projects project)
                    _currentStage.ID_Project = project.ID_Project;

                if (cmboxResponsible.SelectedItem is Responsible responsible)
                    _currentStage.ID_Responsible = responsible.ID_Responsible;

                if (cmboxResponsiblePosition.SelectedItem is ResponsiblePosition position)
                    _currentStage.ID_ResponsiblePosition = position.ID_ResponsiblePosition;

                if (cmboxStatus.SelectedItem is Status status)
                    _currentStage.ID_Status = status.ID_Status;

                // Сохранение
                if (_currentStage.ID_Stage == 0)
                {
                    _context.Stages.Add(_currentStage);
                }
                else
                {
                    _context.Entry(_currentStage).State = EntityState.Modified;
                }

                _context.SaveChanges();
                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}");
            }
        }
    }
}