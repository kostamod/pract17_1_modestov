using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;

using Microsoft.Win32;


namespace modestov_pract17__
{
    public partial class MainWindow : Window
    {
        
        private string task1Text = "";

        public MainWindow()
        {
            InitializeComponent();
        }

    
        private void BtnOpenFile1_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Текстовые файлы (*.txt)|*.txt|Все файлы (*.*)|*.*";

            if (openFileDialog.ShowDialog() == true)
            {
                task1Text = File.ReadAllText(openFileDialog.FileName);
                TxtFilePath1.Text = $"Выбран файл: {openFileDialog.FileName}";
            }
        }

        //1
        private void BtnTask1_Click(object sender, RoutedEventArgs e)
        {
            string text = task1Text; 
            string searchWord = InputText2.Text.Trim();

            if (string.IsNullOrEmpty(text))
            {
                TxtResult1.Text = "Сначала выберите файл с текстом!";
                return;
            }

            if (string.IsNullOrEmpty(searchWord))
            {
                TxtResult1.Text = "Введите слово для поиска!";
                return;
            }

            var words = text.Split(new char[] { ' ', '.', ',', '!', '?', '-', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
            int count = words.Count(w => w.Equals(searchWord, StringComparison.OrdinalIgnoreCase));

            TxtResult1.Text = $"Были найдены {count} вхождения (ий) поискового запроса \"{searchWord}\"";
        }

        //2
        private void BtnTask2_Click(object sender, RoutedEventArgs e)
        {
            
            string[] lines = InputText2_1.Text.Split(new string[] { "\r\n", "\n" }, StringSplitOptions.None);

            if (lines.Length == 0 || string.IsNullOrWhiteSpace(InputText2_1.Text))
            {
                TxtResult2.Text = "Массив строк пуст!";
                return;
            }

            //  А 
            var allChars = string.Join("", lines);
            var digits = allChars.Where(c => char.IsDigit(c)).ToArray();
            int digitsCount = digits.Length;
            string digitsFound = digitsCount > 0 ? string.Join(", ", digits) : "нет цифр";

            //  Б
            var beforeSlash = lines.TakeWhile(line => line.Trim() != "/").ToList();

            // В 
            var afterSlashRaw = lines.SkipWhile(line => line.Trim() != "/").Skip(1).ToList();

            var afterSlashInverted = afterSlashRaw.Select(line =>
                new string(line.Select(c => char.IsLower(c) ? char.ToUpper(c) : char.IsUpper(c) ? char.ToLower(c) : c).ToArray())
            ).ToList();

           
            string filePath = "result_task2.txt";
            try
            {
                File.WriteAllLines(filePath, afterSlashInverted);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось записать в файл: {ex.Message}");
            }

       
            StringWriter output = new StringWriter();
            output.WriteLine("=== А) Подсчет цифр ===");
            output.WriteLine($"Найдено цифр: {digitsCount}");
            output.WriteLine($"Сами цифры: {digitsFound}");
            output.WriteLine();

            output.WriteLine("=== Б) Элементы до символа '/' ===");
            if (beforeSlash.Count > 0)
                beforeSlash.ForEach(line => output.WriteLine(line));
            else
                output.WriteLine("[Пусто или '/' идет первым]");
            output.WriteLine();

            output.WriteLine("=== В) Элементы после '/' (Регистр инвертирован) ===");
            if (afterSlashInverted.Count > 0)
            {
                afterSlashInverted.ForEach(line => output.WriteLine(line));
                output.WriteLine($"\n*Эти элементы также успешно сохранены в файл: {Path.GetFullPath(filePath)}");
            }
            else
            {
                output.WriteLine("[Символ '/' не найден или после него ничего нет]");
            }

            TxtResult2.Text = output.ToString();
        }
    }
}