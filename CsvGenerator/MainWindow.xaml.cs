using Microsoft.Win32;
using System;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace CsvGenerator
{
    public partial class MainWindow : Window
    {
        private string selectedFolder = "";

        public MainWindow()
        {
            InitializeComponent();
        }

        private void ModeChanged(object sender, RoutedEventArgs e)
        {
            // prevent crash during initialization
            if (panelNumbers == null || panelImages == null)
                return;

            if (rbNumbers.IsChecked == true)
            {
                panelNumbers.Visibility = Visibility.Visible;
                panelImages.Visibility = Visibility.Collapsed;
            }
            else
            {
                panelNumbers.Visibility = Visibility.Collapsed;
                panelImages.Visibility = Visibility.Visible;
            }
        }

        private string[] selectedImages;

        private void BtnSelectFolder_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Filter = "Images (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg",
                Multiselect = true
            };

            if (dialog.ShowDialog() == true)
            {
                selectedImages = dialog.FileNames;

                txtFolderPath.Text = $"{selectedImages.Length} images selected";
            }
        }

        private void BtnGenerate_Click(object sender, RoutedEventArgs e)
        {
            var saveDialog = new SaveFileDialog
            {
                Filter = "CSV file (*.csv)|*.csv"
            };

            if (saveDialog.ShowDialog() != true) return;

            try
            {
                if (rbNumbers.IsChecked == true)
                {
                    GenerateNumbersCSV(saveDialog.FileName);
                }
                else
                {
                    GenerateImagesCSV(saveDialog.FileName);
                }

                MessageBox.Show("CSV Created!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void GenerateNumbersCSV(string path)
        {
            if (!int.TryParse(txtStart.Text, out int start) ||
                !int.TryParse(txtEnd.Text, out int end))
            {
                throw new Exception("Invalid number range");
            }

            if (start > end)
                throw new Exception("Start must be <= End");

            string format = (cmbFormat.SelectedItem as ComboBoxItem)?.Content.ToString();

            using (StreamWriter sw = new StreamWriter(path))
            {
                sw.WriteLine("Number");

                for (int i = start; i <= end; i++)
                {
                    string number = format switch
                    {
                        "01" => i.ToString("D2"),
                        "001" => i.ToString("D3"),
                        "0001" => i.ToString("D4"),
                        _ => i.ToString()
                    };

                    sw.WriteLine(number);
                }
            }
        }

        private void GenerateImagesCSV(string path)
        {
            if (selectedImages == null || selectedImages.Length == 0)
                throw new Exception("No images selected");

            using (StreamWriter sw = new StreamWriter(path))
            {
                sw.WriteLine("@image");

                foreach (var img in selectedImages)
                {
                    sw.WriteLine(img);
                }
            }
        }

        private void BtnAbout_Click(object sender, RoutedEventArgs e)
        {
            AboutWindow about = new AboutWindow();
            about.Owner = this; // important
            about.ShowDialog(); // modal window
        }

    }
}