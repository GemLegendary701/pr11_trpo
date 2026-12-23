using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.IO;
using Microsoft.Win32;
using pr11.Patterns;

namespace pr11
{
    public partial class MainWindow : Window
    {
        private FileOperationFacade _facade = new FileOperationFacade();

        public MainWindow()
        {
            InitializeComponent();
            txtLogPath.Text = "Журнал: " + _facade.LogPath;
        }
        private void btnChooseFile_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            dialog.Title = "Выберите исходный файл";

            if (dialog.ShowDialog() == true)
            {
                txtSourceFile.Text = dialog.FileName;
            }
        }

        private void btnChooseFolder_Click(object sender, RoutedEventArgs e)
        {
            OpenFolderDialog dialog = new OpenFolderDialog();
            dialog.Title = "Выберите папку назначения";

            if (dialog.ShowDialog() == true)
            {
                txtTargetFolder.Text = dialog.FolderName;
            }
        }

        private void btnExecute_Click(object sender, RoutedEventArgs e)
        {
            string sourceFile = txtSourceFile.Text;
            string targetFolder = txtTargetFolder.Text;
            string newName = txtNewName.Text.Trim();
            bool useLog = chkUseLog.IsChecked == true;

            if (string.IsNullOrWhiteSpace(sourceFile))
            {
                MessageBox.Show("Выберите исходный файл.");
                return;
            }

            if (string.IsNullOrWhiteSpace(targetFolder))
            {
                MessageBox.Show("Выберите папку назначения.");
                return;
            }

            if (string.IsNullOrWhiteSpace(newName))
            {
                MessageBox.Show("Укажите имя копии.");
                return;
            }
            string badChars = "\\/:*?\"<>|";
            foreach (char c in badChars)
            {
                if (newName.Contains(c))
                {
                    MessageBox.Show("Имя копии содержит запрещённые символы: \\ / : * ? \" < > |");
                    return;
                }
            }

            string targetPath = System.IO.Path.Combine(targetFolder, newName);
            if (File.Exists(targetPath))
            {
                MessageBoxResult answer = MessageBox.Show(
                    "Файл \"" + targetPath + "\" уже существует. Перезаписать?", "Подтверждение", MessageBoxButton.YesNo);

                if (answer != MessageBoxResult.Yes)
                {
                    lstInfo.Items.Add("Операция отменена пользователем.");
                    return;
                }
            }
            OperationResult result = _facade.MovePreparedCopy(sourceFile, targetFolder, newName, useLog);

            if (result.Success)
            {
                lstInfo.Items.Add("Успешно: " + result.Message);
                lstInfo.Items.Add("Журнал: " + (result.LogWritten ? "запись добавлена" : "не ведётся"));
            }
            else
            {
                lstInfo.Items.Add("Ошибка: " + result.Message);
            }
        }
        private void btnShowLog_Click(object sender, RoutedEventArgs e)
        {
            lstLog.Items.Clear();

            if (!File.Exists(_facade.LogPath))
            {
                txtLogStatus.Text = "Журнал ещё не создан.";
                return;
            }

            try
            {
                string[] lines = File.ReadAllLines(_facade.LogPath);
                foreach (string line in lines)
                {
                    lstLog.Items.Add(line);
                }
                txtLogStatus.Text = "Записей: " + lines.Length;
            }
            catch (IOException ex)
            {
                MessageBox.Show("Не удалось прочитать журнал: " + ex.Message);
            }
        }
        private void btnClearLog_Click(object sender, RoutedEventArgs e)
        {
            if (!File.Exists(_facade.LogPath))
            {
                MessageBox.Show("Журнал ещё не создан - очищать нечего.");
                return;
            }

            MessageBoxResult answer = MessageBox.Show("Очистить журнал операций?", "Подтверждение", MessageBoxButton.YesNo);

            if (answer != MessageBoxResult.Yes)
                return;
            try
            {
                File.WriteAllText(_facade.LogPath, string.Empty);
                lstLog.Items.Clear();
                txtLogStatus.Text = "Журнал очищен.";
            }
            catch (IOException ex)
            {
                MessageBox.Show("Не удалось очистить журнал: " + ex.Message);
            }
        }
    }
}