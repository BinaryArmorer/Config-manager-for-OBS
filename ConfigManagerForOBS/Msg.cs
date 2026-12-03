using System.Windows;
using ConfigManagerForOBS.Resources;

namespace ConfigManagerForOBS
{
    public static class Msg
    {
        public static void Info(string message) =>
            MessageBox.Show(message, Strings.MsgTitleInfo,
                MessageBoxButton.OK, MessageBoxImage.Information);

        public static void Error(string message) =>
            MessageBox.Show(message, Strings.MsgTitleError,
                MessageBoxButton.OK, MessageBoxImage.Error);

        public static void Warning(string message) =>
            MessageBox.Show(message, Strings.MsgTitleWarning,
                MessageBoxButton.OK, MessageBoxImage.Warning);
    }
}