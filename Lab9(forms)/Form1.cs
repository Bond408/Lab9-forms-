using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.VisualBasic;

namespace Lab9_forms_
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                txtFilePath.Text = dialog.FileName;
            }
        }

        // Создание бинарного файла с числами
        private void btnCreateFile_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.Filter = "Binary files (*.bin)|*.bin|All files (*.*)|*.*";
            saveDialog.Title = "Создать бинарный файл";

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                string path = saveDialog.FileName;

                string input = Microsoft.VisualBasic.Interaction.InputBox(
                    "Введите целые числа через пробел:", "Создание файла");

                string[] parts = input.Split(' ', (char)StringSplitOptions.RemoveEmptyEntries);

                using (BinaryWriter writer = new BinaryWriter(File.Open(path, FileMode.Create)))
                {
                    foreach (string part in parts)
                    {
                        if (int.TryParse(part, out int num))
                            writer.Write(num);
                        else
                            MessageBox.Show($"'{part}' пропущено (не число).");
                    }
                }

                MessageBox.Show($"Файл '{path}' создан.");
            }
        }

        // Показ содержимого бинарного файла
        private void btnShowContent_Click(object sender, EventArgs e)
        {
            string path = txtFilePath.Text;

            if (!File.Exists(path))
            {
                MessageBox.Show("Файл не найден!");
                return;
            }

            using (BinaryReader reader = new BinaryReader(File.Open(path, FileMode.Open)))
            {
                txtOutput.Clear();
                while (reader.BaseStream.Position < reader.BaseStream.Length)
                {
                    int n = reader.ReadInt32();
                    txtOutput.AppendText(n + " ");
                }
            }
        }

        // Копирование файла
        private void btnCopyFile_Click(object sender, EventArgs e)
        {
            string source = txtFilePath.Text;

            if (!File.Exists(source))
            {
                MessageBox.Show("Файл не найден!");
                return;
            }

            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.Title = "Скопировать файл как...";
            saveDialog.FileName = "copy_" + Path.GetFileName(source);

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                string destination = saveDialog.FileName;

                try
                {
                    File.Copy(source, destination, overwrite: true);
                    MessageBox.Show($"Файл успешно скопирован в '{destination}'.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при копировании: {ex.Message}");
                }
            }
        }

        // Получение информации о файле
        private void btnGetInfo_Click(object sender, EventArgs e)
        {
            string path = txtFilePath.Text;

            if (!File.Exists(path))
            {
                MessageBox.Show("Файл не найден!");
                return;
            }

            FileInfo fi = new FileInfo(path);

            string info = $"Информация о файле: {fi.Name}\r\n" +
                          $"Полный путь: {fi.FullName}\r\n" +
                          $"Время создания: {fi.CreationTime}\r\n" +
                          $"Время последнего доступа: {fi.LastAccessTime}\r\n" + $"Время последней записи: {fi.LastWriteTime}\r\n" +
                          $"Размер: {fi.Length} байт";

            txtOutput.Text = info;

            string savePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "file_info.txt");
            File.WriteAllText(savePath, info);
        }
    }
}