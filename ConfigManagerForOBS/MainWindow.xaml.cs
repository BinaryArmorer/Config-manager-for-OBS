using System;
using System.IO;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Automation.Peers;
using ConfigManagerForOBS.Resources;

namespace ConfigManagerForOBS
{
    public partial class MainWindow : Window
    {
        private string OBSpath = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "obs-studio");

        public MainWindow()
        {
            InitializeComponent();

            if (Directory.Exists("configs") == false)
            {
                Directory.CreateDirectory("configs");
            }

            if (Directory.Exists(OBSpath) == false)
            {
                Directory.CreateDirectory(OBSpath);
            }

            var watcher = new FileSystemWatcher("configs");
            watcher.NotifyFilter = NotifyFilters.DirectoryName;
            watcher.EnableRaisingEvents = true;

            watcher.Created += (s, e) => Dispatcher.Invoke(UpdateListBox);
            watcher.Deleted += (s, e) => Dispatcher.Invoke(UpdateListBox);
            watcher.Renamed += (s, e) => Dispatcher.Invoke(UpdateListBox);

            UpdateListBox();

            
        }

        private void UpdateListBox()
        {
            listBoxConfigs.Items.Clear();

            foreach (string folder in Directory.GetDirectories("configs"))
            {
                listBoxConfigs.Items.Add(System.IO.Path.GetFileName(folder));
            }
        }

        private void CopyDirectory(string source, string destination)
        {
            Directory.CreateDirectory(destination);

            foreach (string file in Directory.GetFiles(source))
            {
                File.Copy(file, System.IO.Path.Combine(destination, System.IO.Path.GetFileName(file)), true);
            }
               
            foreach (string dir in Directory.GetDirectories(source))
            {
                CopyDirectory(dir, System.IO.Path.Combine(destination, System.IO.Path.GetFileName(dir)));
            }
        }

        private bool CheckValidConfigName()
        {
            string configName = textBoxConfigName.Text;
            int counterInvalidName = 0;

            if (string.IsNullOrWhiteSpace(configName)) // Проверяем, что строка не пустая и не состоит только из пробелов
            {
                //MessageBox.Show("Введите название конфига!");
                Msg.Warning(Strings.MsgConfigNameEmpty);
                counterInvalidName++;
            }
            else if (configName.IndexOfAny(System.IO.Path.GetInvalidFileNameChars()) >= 0) // Возвращает индекс запрещённого символа (от 0 и выше), либо -1, если таких символов нет
            {
                //MessageBox.Show("Название содержит недопустимые символы!");
                Msg.Warning(Strings.MsgConfigNameInvalidChars);
                counterInvalidName++;
            }
            else if (configName.Length > 100)
            {
                //MessageBox.Show("Название не может быть длиннее 100 символов!");
                Msg.Warning(Strings.MsgConfigNameTooLong);
                counterInvalidName++;
            }

            if (counterInvalidName == 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private void btCreateConfig_Click(object sender, RoutedEventArgs e)
        {
            if (CheckValidConfigName() == true)
            {
                foreach (string conf in listBoxConfigs.Items)
                {
                    if (textBoxConfigName.Text == conf)
                    {
                        //MessageBox.Show("Конфиг уже существует!");
                        Msg.Warning(Strings.MsgConfigAlreadyExists);
                        return;
                    }
                }

                try
                {
                    CopyDirectory(OBSpath, System.IO.Path.Combine("configs", textBoxConfigName.Text));
                    //MessageBox.Show("Конфиг успешно создан!");
                    Msg.Info(Strings.MsgConfigCreated);
                }
                catch (Exception ex)
                {
                    //MessageBox.Show("Ошибка при создании конфига:\n" + ex.Message);
                    Msg.Error(Strings.MsgConfigCreateError);
                }
            }
        }

        private void btCloneConfig_Click(object sender, RoutedEventArgs e)
        {
            if (CheckValidConfigName() == true)
            {
                if (listBoxConfigs.SelectedItem == null)
                {
                    //MessageBox.Show("Выберите конфиг для клонирования!");
                    Msg.Warning(Strings.MsgSelectConfigToClone);
                    return;
                }

                foreach (string conf in listBoxConfigs.Items)
                {
                    if (textBoxConfigName.Text == conf)
                    {
                        //MessageBox.Show("Конфиг уже существует!");
                        Msg.Warning(Strings.MsgConfigAlreadyExists);
                        return;
                    }
                }

                try
                {
                    CopyDirectory(System.IO.Path.Combine("configs", listBoxConfigs.SelectedItem.ToString()), System.IO.Path.Combine("configs", textBoxConfigName.Text));
                    //MessageBox.Show("Конфиг успешно клонирован!");
                    Msg.Info(Strings.MsgConfigCloned);
                }
                catch (Exception ex)
                {
                    //MessageBox.Show("Ошибка при клонировании конфига:\n" + ex.Message);
                    Msg.Error(Strings.MsgConfigCloneError);
                }
            }
        }

        private void btDeleteConfig_Click(object sender, RoutedEventArgs e)
        {
            if (listBoxConfigs.SelectedItem == null)
            {
                //MessageBox.Show("Выберите конфиг для удаления!");
                Msg.Warning(Strings.MsgSelectConfigToDelete);
                return;
            }

            try
            {
                if (Directory.Exists(System.IO.Path.Combine("configs", listBoxConfigs.SelectedItem.ToString())))
                {
                    Directory.Delete(System.IO.Path.Combine("configs", listBoxConfigs.SelectedItem.ToString()), true);
                    //MessageBox.Show("Конфиг успешно удален!");
                    Msg.Info(Strings.MsgConfigDeleted);
                }
            }
            catch (Exception ex)
            {
                //MessageBox.Show("Ошибка при удалении конфига:\n" + ex.Message);
                Msg.Error(Strings.MsgConfigDeleteError);
            }
        }

        private void btApplyConfig_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (listBoxConfigs.SelectedItem == null) 
                {
                    //MessageBox.Show("Выберите конфиг чтобы применить его!");
                    Msg.Warning(Strings.MsgSelectConfigToApply);
                    return;
                }

                if (Directory.Exists(OBSpath))
                {
                    Directory.Delete(OBSpath, true);
                }

                CopyDirectory(System.IO.Path.Combine("configs", listBoxConfigs.SelectedItem.ToString()), OBSpath);
                //MessageBox.Show("Конфиг успешно применен!");
                Msg.Info(Strings.MsgConfigApplied);
            }
            catch (Exception ex)
            {
                //MessageBox.Show("Ошибка при применении конфига:\n" + ex.Message);
                Msg.Error(Strings.MsgConfigApplyError);
            }

        }

        private void listBoxConfigs_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (listBoxConfigs.SelectedItem != null)
            {
                textBoxConfigName.Text = listBoxConfigs.SelectedItem.ToString();
            }
        }

        private void btClearTextBoxConfigName_Click(object sender, RoutedEventArgs e)
        {
            textBoxConfigName.Text = "";
        }

        private void btOpenConfigsFolder_Click(object sender, RoutedEventArgs e)
        {
            return;
        }
        private void btOpenOBSconfig_Click(object sender, RoutedEventArgs e)
        {
            return;
        }
        private void btSpecifyOBSconfigFolder_Click(object sender, RoutedEventArgs e)
        {
            return;
        }
        private void btSpecifySaveFolderForConfigs_Click(object sender, RoutedEventArgs e)
        {
            return;
        }

    }
}
