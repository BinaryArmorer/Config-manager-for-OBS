using ConfigManagerForOBS.Resources;
using System;
using System.Windows;

namespace ConfigManagerForOBS
{
    public static class Msg
    {
        public static void Info(string message, Exception ex = null) => MessageBox.Show(message + "\n" + ex, Strings.MsgTitleInfo, MessageBoxButton.OK, MessageBoxImage.Information);
        public static void Error(string message, Exception ex = null) => MessageBox.Show(message + "\n" + ex, Strings.MsgTitleError, MessageBoxButton.OK, MessageBoxImage.Error);
        public static void Warning(string message, Exception ex = null) => MessageBox.Show(message + "\n" + ex, Strings.MsgTitleWarning, MessageBoxButton.OK, MessageBoxImage.Warning);
    }
}