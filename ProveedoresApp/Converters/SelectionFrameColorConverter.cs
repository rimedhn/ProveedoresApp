using System;
using System.Globalization;
using Microsoft.Maui.Controls;
using ProveedoresApp.Models;

namespace ProveedoresApp.Converters
{
    public class SelectionFrameColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var proveedor = value as Proveedor;
            var collectionView = parameter as CollectionView;
            if (proveedor == null || collectionView == null)
                return Colors.Transparent;

            var seleccionado = collectionView.SelectedItem as Proveedor;
            return seleccionado != null && seleccionado.Id == proveedor.Id
                ? Color.FromArgb("#E0E0E0") // Gris claro solo para el seleccionado
                : Colors.Transparent;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
