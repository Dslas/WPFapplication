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
    public partial class EditCosts : Window
    {
        private Costs _curentList = new Costs();

        public EditCosts(Costs selectedList)
        {
            InitializeComponent();
            if (selectedList != null)
            {
                _curentList = selectedList;
            }
            DataContext = _curentList;

            cmboxProject.ItemsSource = UchetEntities.GetContext().Projects.ToList();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            // Обработка выбранного проекта
            if (cmboxProject.SelectedItem is Projects selectedProject)
            {
                _curentList.ID_Project = selectedProject.ID_Project;
            }

            try
            {
                // Форматирование дат в российский формат
                _curentList.End_Date = FormatDate(endDatePicker.SelectedDate);
                _curentList.Planned_Date = FormatDate(plannedDatePicker.SelectedDate);
                _curentList.Last_Update = FormatDate(lastUpdatePicker.SelectedDate);
                _curentList.Payment_Date = FormatDate(paymentDatePicker.SelectedDate);

                var context = UchetEntities.GetContext();

                // Добавление или обновление записи
                if (_curentList.ID_Cost == 0)
                {
                    context.Costs.Add(_curentList);
                }
                else
                {
                    context.Entry(_curentList).State = System.Data.Entity.EntityState.Modified;
                }

                // Сохранение изменений в базе данных
                context.SaveChanges();
                MessageBox.Show("Данные успешно сохранены");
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

        // Метод для форматирования даты
        private DateTime? FormatDate(DateTime? date)
        {
            if (date.HasValue)
            {
                return new DateTime(date.Value.Year, date.Value.Month, date.Value.Day);
            }
            return null;
        }
    }
}
