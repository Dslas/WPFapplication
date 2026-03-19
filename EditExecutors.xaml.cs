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
    public partial class EditExecutors : Window
    {
        private Executors _curentList;

        public EditExecutors(Executors selectedList)
        {
            InitializeComponent();
            _curentList = selectedList ?? new Executors();
            DataContext = _curentList;

            cmboxExecutorCategory.ItemsSource = UchetEntities.GetContext().ExecutorCategory.ToList();
            cmboxExecutorStatus.ItemsSource = UchetEntities.GetContext().ExecutorStatus.ToList();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (cmboxExecutorCategory.SelectedItem is ExecutorCategory selectedExecutorCategory)
            {
                _curentList.ID_ExecutorCategory = selectedExecutorCategory.ID_ExecutorCategory;
            }

            if (cmboxExecutorStatus.SelectedItem is ExecutorStatus selectedExecutorStatus)
            {
                _curentList.ID_ExecutorStatus = selectedExecutorStatus.ID_ExecutorStatus;
            }

            try
            {
                var context = UchetEntities.GetContext();
                if (_curentList.ID_Executor == 0)
                {
                    context.Executors.Add(_curentList);
                }
                else
                {
                    context.Entry(_curentList).State = System.Data.Entity.EntityState.Modified;
                }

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
    }
}