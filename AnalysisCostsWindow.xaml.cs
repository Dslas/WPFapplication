using Diplom.ApplicationData;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using LiveCharts;
using LiveCharts.Wpf;
using System.Globalization;
using System.ComponentModel;
using OfficeOpenXml;
using System.IO;
using iText.Kernel.Pdf;
using iText.Layout;
using iText.Layout.Element;
using System.Windows.Input;

namespace Diplom
{
    public class CostSummary
    {
        public int StageId { get; set; }
        public string StageName { get; set; }
        public decimal EquipmentCost { get; set; }
        public decimal LaborCost { get; set; }
        public decimal MaterialCost { get; set; }
        public decimal TotalCost { get; set; }
        public decimal Percentage { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
    }

    public class CostDetail
    {
        public string CostType { get; set; }
        public string Name { get; set; }
        public string Quantity { get; set; }
        public string Unit { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Total { get; set; }
        public string Supplier { get; set; }
        public DateTime Date { get; set; }
    }
    public partial class AnalysisCostsWindow : Window, INotifyPropertyChanged
    {
        private decimal _totalBudget;
        private decimal _actualCosts;

        public decimal TotalBudget
        {
            get => _totalBudget;
            set
            {
                _totalBudget = value;
                OnPropertyChanged("TotalBudget");
                tbTotalBudget.Text = value.ToString("N2");
                CalculateDeviation();
            }
        }

        public decimal ActualCosts
        {
            get => _actualCosts;
            set
            {
                _actualCosts = value;
                OnPropertyChanged("ActualCosts");
                tbActualCosts.Text = value.ToString("N2");
                CalculateDeviation();
            }
        }

        public string Deviation { get; set; }

        public SeriesCollection CostValues { get; set; }
        public SeriesCollection PieValues { get; set; }
        public string[] StageLabels { get; set; }
        public Func<double, string> YFormatter { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public AnalysisCostsWindow()
        {
            InitializeComponent();
            DataContext = this;

            YFormatter = value => value.ToString("N0");

            LoadProjects();
            LoadStages();
            LoadInitialData();
        }

        private void LoadProjects()
        {
            try
            {
                var projects = UchetEntities.GetContext().Projects.ToList();
                cbProjects.ItemsSource = projects;
                cbProjects.DisplayMemberPath = "Name";
                cbProjects.SelectedValuePath = "ID_Project";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке проектов: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CalculateDeviation()
        {
            if (TotalBudget == 0)
            {
                Deviation = "N/A";
            }
            else
            {
                var deviation = ((ActualCosts - TotalBudget) / TotalBudget) * 100;
                Deviation = $"{deviation:N2}%";
                tbDeviation.Text = Deviation;

                if (deviation > 0)
                {
                    tbDeviation.Foreground = System.Windows.Media.Brushes.Red;
                }
                else if (deviation < 0)
                {
                    tbDeviation.Foreground = System.Windows.Media.Brushes.Green;
                }
                else
                {
                    tbDeviation.Foreground = System.Windows.Media.Brushes.Black;
                }
            }

            OnPropertyChanged("Deviation");
        }

        private void LoadStages()
        {
            try
            {
                var stages = UchetEntities.GetContext().Stages.ToList();
                cbStages.ItemsSource = stages;
                cbStages.DisplayMemberPath = "Description";
                cbStages.SelectedValuePath = "ID_Stage";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке этапов: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadInitialData()
        {
            if (cbProjects.SelectedValue == null) return;

            int projectId = (int)cbProjects.SelectedValue;

            // Загрузка данных о бюджете
            var projectCosts = UchetEntities.GetContext().Costs.Where(c => c.ID_Project == projectId).ToList();
            TotalBudget = projectCosts.Sum(c => c.TotalAmount) ?? 0;

            // Загрузка данных о фактических затратах
            ActualCosts = projectCosts.Sum(c => c.TotalAmount) ?? 0;

            // Обновление графиков и таблиц
            UpdateCharts(projectCosts);
            UpdateSummaryTable(projectCosts);
        }

        private void UpdateSummaryTable(List<Costs> costs)
        {
            var summary = new List<CostSummary>();
            var projectId = (int?)cbProjects.SelectedValue;
            if (!projectId.HasValue) return;

            var stages = UchetEntities.GetContext().Stages
                .Where(s => s.ID_Project == projectId)
                .ToList();

            foreach (var stage in stages)
            {
                decimal equipmentCost = CalculateEquipmentCost(stage.ID_Stage);
                decimal laborCost = CalculateLaborCost(stage.ID_Stage);
                decimal materialCost = CalculateMaterialCost(stage.ID_Stage);

                decimal totalCost = equipmentCost + laborCost + materialCost;

                summary.Add(new CostSummary
                {
                    StageId = stage.ID_Stage,
                    StageName = stage.Description,
                    EquipmentCost = equipmentCost,
                    LaborCost = laborCost,
                    MaterialCost = materialCost,
                    TotalCost = totalCost,
                    Percentage = TotalBudget > 0 ? (totalCost / TotalBudget) * 100 : 0,
                    StartDate = stage.Start_Date,
                    EndDate = stage.End_Date
                });
            }

            dgCostsSummary.ItemsSource = summary;
            dgCostsSummary.Items.Refresh();
        }

        private decimal CalculateEquipmentCost(int stageId)
        {
            var equipmentList = UchetEntities.GetContext().Stage_Equipment
                .Where(e => e.ID_Stage == stageId)
                .ToList();

            decimal total = 0;
            foreach (var e in equipmentList)
            {
                var price = UchetEntities.GetContext().PriceEquipment
                    .FirstOrDefault(p => p.ID_Equipment == e.ID_Equipment);
                decimal cost = 0;
                if (price != null && price.Cost_Equipment != null)
                {
                    decimal.TryParse(price.Cost_Equipment, out cost);
                }
                total += (e.Quantity ?? 0) * cost;
            }
            return total;
        }

        private decimal CalculateLaborCost(int stageId)
        {
            var workList = UchetEntities.GetContext().Stage_Work
                .Where(w => w.ID_Stage == stageId)
                .ToList();

            decimal total = 0;
            foreach (var w in workList)
            {
                var price = UchetEntities.GetContext().PriceWork
                    .FirstOrDefault(p => p.ID_Work == w.ID_Work);
                decimal cost = 0;
                if (price != null && price.Cost_Work != null)
                {
                    decimal.TryParse(price.Cost_Work, out cost);
                }
                total += (w.Hours ?? 0) * cost;
            }
            return total;
        }

        private decimal CalculateMaterialCost(int stageId)
        {
            var materialList = UchetEntities.GetContext().Stage_Material
                .Where(m => m.ID_Stage == stageId)
                .ToList();

            decimal total = 0;
            foreach (var m in materialList)
            {
                var price = UchetEntities.GetContext().PriceMaterial
                    .FirstOrDefault(pm => pm.ID_Material == m.ID_Material);
                decimal cost = 0;
                if (price != null && price.Cost_Material != null)
                {
                    decimal.TryParse(price.Cost_Material, out cost);
                }
                total += (m.Quantity ?? 0) * cost;
            }
            return total;
        }

        private void UpdateCharts(List<Costs> costs)
        {
            if (costs.Count == 0 || cbProjects.SelectedValue == null) return;

            int projectId = (int)cbProjects.SelectedValue;
            var stages = UchetEntities.GetContext().Stages
                .Where(s => s.ID_Project == projectId)
                .OrderBy(s => s.Start_Date)
                .ToList();

            StageLabels = stages.Select(s => s.Description).ToArray();

            var equipmentValues = new ChartValues<decimal>();
            var laborValues = new ChartValues<decimal>();
            var materialValues = new ChartValues<decimal>();

            foreach (var stage in stages)
            {
                equipmentValues.Add(CalculateEquipmentCost(stage.ID_Stage));
                laborValues.Add(CalculateLaborCost(stage.ID_Stage));
                materialValues.Add(CalculateMaterialCost(stage.ID_Stage));
            }

            CostValues = new SeriesCollection
    {
        new ColumnSeries
        {
            Title = "Оборудование",
            Values = equipmentValues,
            Fill = System.Windows.Media.Brushes.SteelBlue
        },
        new ColumnSeries
        {
            Title = "Работы",
            Values = laborValues,
            Fill = System.Windows.Media.Brushes.Orange
        },
        new ColumnSeries
        {
            Title = "Материалы",
            Values = materialValues,
            Fill = System.Windows.Media.Brushes.LightGreen
        }
    };

            PieValues = new SeriesCollection
    {
        new PieSeries
        {
            Title = "Оборудование",
            Values = new ChartValues<decimal> { equipmentValues.Sum() },
            DataLabels = true,
            LabelPoint = point => $"{point.Y:N0} руб. ({point.Participation:P1})"
        },
        new PieSeries
        {
            Title = "Работы",
            Values = new ChartValues<decimal> { laborValues.Sum() },
            DataLabels = true,
            LabelPoint = point => $"{point.Y:N0} руб. ({point.Participation:P1})"
        },
        new PieSeries
        {
            Title = "Материалы",
            Values = new ChartValues<decimal> { materialValues.Sum() },
            DataLabels = true,
            LabelPoint = point => $"{point.Y:N0} руб. ({point.Participation:P1})"
        }
    };

            OnPropertyChanged("CostValues");
            OnPropertyChanged("PieValues");
            OnPropertyChanged("StageLabels");
        }

        private void SelectAllProjects_Click(object sender, RoutedEventArgs e)
        {
            cbProjects.SelectedIndex = -1;
            LoadInitialData();
        }

        private void cbProjects_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cbProjects.SelectedValue != null)
            {
                LoadStagesForSelectedProject();
                LoadInitialData();
            }
        }

        private void LoadStagesForSelectedProject()
        {
            if (cbProjects.SelectedValue == null) return;

            int projectId = (int)cbProjects.SelectedValue;
            var stages = UchetEntities.GetContext().Stages
                .Where(s => s.ID_Project == projectId)
                .ToList();

            cbStages.ItemsSource = stages;
            cbStages.DisplayMemberPath = "Description";
            cbStages.SelectedValuePath = "ID_Stage";
        }

        private void cbStages_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cbStages.SelectedValue != null)
            {
                UpdateChartsForSelectedStage();
            }
        }

        private void UpdateChartsForSelectedStage()
        {
            if (cbStages.SelectedValue == null) return;

            int stageId = (int)cbStages.SelectedValue;
            var stage = UchetEntities.GetContext().Stages.FirstOrDefault(s => s.ID_Stage == stageId);
            if (stage == null) return;

            var equipmentCost = CalculateEquipmentCost(stageId);
            var laborCost = CalculateLaborCost(stageId);
            var materialCost = CalculateMaterialCost(stageId);

            PieValues = new SeriesCollection
            {
                new PieSeries
                {
                    Title = "Оборудование",
                    Values = new ChartValues<decimal> { equipmentCost },
                    DataLabels = true,
                    LabelPoint = point => $"{point.Y:N0} руб. ({point.Participation:P1})"
                },
                new PieSeries
                {
                    Title = "Работы",
                    Values = new ChartValues<decimal> { laborCost },
                    DataLabels = true,
                    LabelPoint = point => $"{point.Y:N0} руб. ({point.Participation:P1})"
                },
                new PieSeries
                {
                    Title = "Материалы",
                    Values = new ChartValues<decimal> { materialCost },
                    DataLabels = true,
                    LabelPoint = point => $"{point.Y:N0} руб. ({point.Participation:P1})"
                }
            };

            OnPropertyChanged("PieValues");
        }

        private void ApplyFilter_Click(object sender, RoutedEventArgs e)
        {
            if (dpStartDate.SelectedDate == null || dpEndDate.SelectedDate == null)
            {
                MessageBox.Show("Выберите обе даты для фильтрации");
                return;
            }

            DateTime startDate = dpStartDate.SelectedDate.Value;
            DateTime endDate = dpEndDate.SelectedDate.Value;

            if (startDate > endDate)
            {
                MessageBox.Show("Начальная дата не может быть больше конечной");
                return;
            }

            // Фильтрация данных по выбранному периоду
            var filteredCosts = UchetEntities.GetContext().Costs
                .Where(c => c.Payment_Date >= startDate && c.Payment_Date <= endDate)
                .ToList();

            UpdateSummaryTable(filteredCosts);
            UpdateCharts(filteredCosts);
        }

        private void ResetFilters_Click(object sender, RoutedEventArgs e)
        {
            dpStartDate.SelectedDate = null;
            dpEndDate.SelectedDate = null;
            LoadInitialData();
        }

        private void ExportToExcel_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var saveFileDialog = new Microsoft.Win32.SaveFileDialog
                {
                    Filter = "Excel files (*.xlsx)|*.xlsx",
                    FileName = $"Анализ_затрат_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx"
                };

                if (saveFileDialog.ShowDialog() == true)
                {
                    using (var package = new ExcelPackage())
                    {
                        // Лист с суммарной информацией
                        var summarySheet = package.Workbook.Worksheets.Add("Сводная информация");
                        ExportDataGridToExcel(dgCostsSummary, summarySheet);

                        // Лист с детализацией
                        var detailsSheet = package.Workbook.Worksheets.Add("Детализация");
                        ExportDataGridToExcel(dgCostDetails, detailsSheet);

                        // Сохраняем файл
                        package.SaveAs(new FileInfo(saveFileDialog.FileName));
                    }

                    MessageBox.Show("Данные успешно экспортированы в Excel", "Экспорт завершен",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при экспорте в Excel: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ExportDataGridToExcel(DataGrid dataGrid, ExcelWorksheet worksheet)
        {
            // Заголовки столбцов
            for (int i = 0; i < dataGrid.Columns.Count; i++)
            {
                worksheet.Cells[1, i + 1].Value = dataGrid.Columns[i].Header;
            }

            // Данные
            for (int i = 0; i < dataGrid.Items.Count; i++)
            {
                for (int j = 0; j < dataGrid.Columns.Count; j++)
                {
                    var cellValue = dataGrid.Columns[j].GetCellContent(dataGrid.Items[i]);
                    if (cellValue is TextBlock textBlock)
                    {
                        worksheet.Cells[i + 2, j + 1].Value = textBlock.Text;
                    }
                }
            }
        }

        private void ExportToPDF_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var saveFileDialog = new Microsoft.Win32.SaveFileDialog
                {
                    Filter = "PDF files (*.pdf)|*.pdf",
                    FileName = $"Анализ_затрат_{DateTime.Now:yyyyMMdd_HHmmss}.pdf"
                };

                if (saveFileDialog.ShowDialog() == true)
                {
                    using (var writer = new PdfWriter(saveFileDialog.FileName))
                    using (var pdf = new PdfDocument(writer))
                    using (var document = new Document(pdf))
                    {
                        // Заголовок документа
                        document.Add(new Paragraph("Анализ затрат")
                            .SetTextAlignment(iText.Layout.Properties.TextAlignment.CENTER)
                            .SetFontSize(20));

                        // Добавляем сводную таблицу
                        document.Add(new Paragraph("Сводная информация:")
                            .SetFontSize(14));
                        ExportDataGridToPDF(dgCostsSummary, document);

                        // Добавляем детализацию
                        document.Add(new Paragraph("Детализация:")
                            .SetFontSize(14));
                        ExportDataGridToPDF(dgCostDetails, document);
                    }

                    MessageBox.Show("Данные успешно экспортированы в PDF", "Экспорт завершен",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при экспорте в PDF: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ExportDataGridToPDF(DataGrid dataGrid, Document document)
        {
            var table = new Table(dataGrid.Columns.Count);

            // Заголовки столбцов
            foreach (var column in dataGrid.Columns)
            {
                table.AddHeaderCell(new Cell().Add(new Paragraph(column.Header.ToString())));
            }

            // Данные
            for (int i = 0; i < dataGrid.Items.Count; i++)
            {
                for (int j = 0; j < dataGrid.Columns.Count; j++)
                {
                    var cellValue = dataGrid.Columns[j].GetCellContent(dataGrid.Items[i]);
                    if (cellValue is TextBlock textBlock)
                    {
                        table.AddCell(new Cell().Add(new Paragraph(textBlock.Text)));
                    }
                }
            }

            document.Add(table);
        }

        private void dgCostsSummary_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgCostsSummary.SelectedItem is CostSummary selectedSummary)
            {
                var details = new List<CostDetail>();

                // Обработка оборудования
                var equipmentList = UchetEntities.GetContext().Stage_Equipment
                    .Where(el => el.ID_Stage == selectedSummary.StageId)
                    .ToList();

                foreach (var el in equipmentList)
                {
                    decimal unitPrice = 0;
                    if (el.PriceEquipment?.Cost_Equipment != null)
                    {
                        decimal.TryParse(el.PriceEquipment.Cost_Equipment, out unitPrice);
                    }

                    details.Add(new CostDetail
                    {
                        CostType = "Оборудование",
                        Name = el.PriceEquipment?.Name_Equipment ?? "Неизвестное оборудование",
                        Quantity = el.Quantity.ToString(),
                        Unit = "шт.",
                        UnitPrice = unitPrice,
                        Total = (el.Quantity ?? 0) * unitPrice,
                        Supplier = "Не указан",
                        Date = DateTime.Now
                    });
                }

                // Обработка работ
                var worksList = UchetEntities.GetContext().Stage_Work
                    .Where(wl => wl.ID_Stage == selectedSummary.StageId)
                    .ToList();

                foreach (var wl in worksList)
                {
                    decimal unitPrice = 0;
                    if (wl.PriceWork?.Cost_Work != null)
                    {
                        decimal.TryParse(wl.PriceWork.Cost_Work, out unitPrice);
                    }

                    details.Add(new CostDetail
                    {
                        CostType = "Работы",
                        Name = wl.PriceWork?.Name_Work ?? "Неизвестная работа",
                        Quantity = (wl.Hours ?? 0).ToString(),
                        Unit = "час",
                        UnitPrice = unitPrice,
                        Total = (wl.Hours ?? 0) * unitPrice,
                        Supplier = "Не указан",
                        Date = DateTime.Now
                    });
                }

                // Обработка материалов
                var materialsList = UchetEntities.GetContext().Stage_Material
                    .Where(sm => sm.ID_Stage == selectedSummary.StageId)
                    .ToList();

                foreach (var sm in materialsList)
                {
                    decimal unitPrice = 0;
                    if (sm.PriceMaterial?.Cost_Material != null)
                    {
                        decimal.TryParse(sm.PriceMaterial.Cost_Material, out unitPrice);
                    }

                    details.Add(new CostDetail
                    {
                        CostType = "Материалы",
                        Name = sm.PriceMaterial?.Name_Material ?? "Неизвестный материал",
                        Quantity = sm.Quantity.ToString(),
                        Unit = "кг",
                        UnitPrice = unitPrice,
                        Total = (sm.Quantity ?? 0) * unitPrice,
                        Supplier = "Не указан",
                        Date = DateTime.Now
                    });
                }

                dgCostDetails.ItemsSource = details;
            }
        }

        private void CostChart_OnDataHover(object sender, ChartPoint chartPoint)
        {
            // Можно добавить всплывающую подсказку с детальной информацией
            var asPieSeries = chartPoint.SeriesView as PieSeries;
            if (asPieSeries != null)
            {
                MessageBox.Show($"{asPieSeries.Title}: {chartPoint.Y:N2} руб.");
            }
        }

        private void PieChart_OnDataClick(object sender, ChartPoint chartPoint)
        {
            // Обработка клика по сектору круговой диаграммы
            var asPieSeries = chartPoint.SeriesView as PieSeries;
            if (asPieSeries != null)
            {
                MessageBox.Show($"Вы выбрали: {asPieSeries.Title}\nСумма: {chartPoint.Y:N2} руб.");
            }
        }
    }
}
