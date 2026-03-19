using Diplom.ApplicationData;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Data;

namespace Diplom.Converters
{
    public class EquipmentListConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is ICollection<Stage_Equipment> items && items.Any())
            {
                return string.Join(Environment.NewLine + "---------------------" + Environment.NewLine,
                    items.Select(x => $"{x.PriceEquipment.Name_Equipment} ({x.Quantity})"));
            }
            return string.Empty;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class WorkListConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is ICollection<Stage_Work> items && items.Any())
            {
                return string.Join(Environment.NewLine + "---------------------" + Environment.NewLine,
                    items.Select(x => $"{x.PriceWork.Name_Work} ({x.Hours} ч.)"));
            }
            return string.Empty;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    public class MaterialListConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is ICollection<Stage_Material> items && items.Any())
            {
                return string.Join(Environment.NewLine + "---------------------" + Environment.NewLine,
                    items.Select(x => $"{x.PriceMaterial.Name_Material} ({x.Quantity} {x.PriceMaterial.Unit})"));
            }
            return string.Empty;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}