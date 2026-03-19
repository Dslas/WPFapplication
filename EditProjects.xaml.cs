using Diplom.ApplicationData;
using System;
using System.Collections.Generic;
using System.Data.Entity.Validation;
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
    public partial class EditProjects : Window
    {
        private Projects _curentList = new Projects();

        public EditProjects(Projects selectedList)
        {
            InitializeComponent();
            if (selectedList != null)
            {
                _curentList = selectedList;
            }

            this.DataContext = _curentList;

            // Установка данных для ComboBox
            cmboxStatus.ItemsSource = UchetEntities.GetContext().Status.ToList();
            cmboxResponsible.ItemsSource = UchetEntities.GetContext().Responsible.ToList();
            cmboxResponsiblePosition.ItemsSource = UchetEntities.GetContext().ResponsiblePosition.ToList();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (cmboxStatus.SelectedItem is Status selectedStatus)
            {
                _curentList.ID_Status = selectedStatus.ID_Status;
            }

            if (cmboxResponsible.SelectedItem is Responsible selectedResponsible)
            {
                _curentList.ID_Responsible = selectedResponsible.ID_Responsible;
            }

            if (cmboxResponsiblePosition.SelectedItem is ResponsiblePosition selectedPosition)
            {
                _curentList.ID_ResponsiblePosition = selectedPosition.ID_ResponsiblePosition;
            }

            try
            {
                var context = UchetEntities.GetContext();

                if (_curentList.ID_Project == 0)
                {
                    context.Projects.Add(_curentList);
                }
                else
                {
                    context.Entry(_curentList).State = System.Data.Entity.EntityState.Modified;
                }


                context.SaveChanges();
                MessageBox.Show("Данные успешно сохранены");
                this.DialogResult = true; 
            }
            catch (DbEntityValidationException dbEx)
            {
                string errors = string.Join(Environment.NewLine, dbEx.EntityValidationErrors.SelectMany(v => v.ValidationErrors).Select(err => err.ErrorMessage));
                MessageBox.Show("Ошибка валидации: " + errors);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }
    }
}