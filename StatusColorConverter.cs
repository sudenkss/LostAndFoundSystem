using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media; 
using LostAndFoundApp.Models;

namespace LostAndFoundApp
{
    
    public class StatusColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is ItemStatus status)
            {
                switch (status)
                {
                    case ItemStatus.Lost:
                        return Brushes.Red;       
                    case ItemStatus.Found:
                        return Brushes.Orange;    
                    case ItemStatus.Delivered:
                        return Brushes.Green;     
                }
            }
            return Brushes.Gray;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
