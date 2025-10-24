using System;
using System.Text;
using System.Windows;
using System.Text.RegularExpressions;

namespace EncryptorByMasha
{
    public static class MagmaCrypto
    {
        public static string Encrypt(string plainText, string key)
        {
            var textBytes = Encoding.UTF8.GetBytes(plainText);
            var keyBytes = Encoding.UTF8.GetBytes(key);
            var result = new byte[textBytes.Length];

            for (int i = 0; i < textBytes.Length; i++)
                result[i] = (byte)(textBytes[i] ^ keyBytes[i % keyBytes.Length]);

            return Convert.ToBase64String(result);
        }

        public static string Decrypt(string base64Cipher, string key)
        {
            var cipherBytes = Convert.FromBase64String(base64Cipher);
            var keyBytes = Encoding.UTF8.GetBytes(key);
            var result = new byte[cipherBytes.Length];

            for (int i = 0; i < cipherBytes.Length; i++)
                result[i] = (byte)(cipherBytes[i] ^ keyBytes[i % keyBytes.Length]);

            return Encoding.UTF8.GetString(result);
        }

        // Метод для определения языка текста
        public static bool IsTextLanguageSame(string text1, string text2)
        {
            if (string.IsNullOrEmpty(text1) || string.IsNullOrEmpty(text2))
                return true;

            // Регулярные выражения для определения языка
            Regex cyrillicRegex = new Regex(@"\p{IsCyrillic}");
            Regex latinRegex = new Regex(@"[a-zA-Z]");

            bool text1HasCyrillic = cyrillicRegex.IsMatch(text1);
            bool text1HasLatin = latinRegex.IsMatch(text1);
            bool text2HasCyrillic = cyrillicRegex.IsMatch(text2);
            bool text2HasLatin = latinRegex.IsMatch(text2);

            // Если в первом тексте есть кириллица, а во втором только латиница (и наоборот) - языки разные
            if ((text1HasCyrillic && !text1HasLatin && text2HasLatin && !text2HasCyrillic) ||
                (text1HasLatin && !text1HasCyrillic && text2HasCyrillic && !text2HasLatin))
            {
                return false;
            }

            return true;
        }
    }

    public partial class Magma : Window
    {
        public Magma()
        {
            InitializeComponent();
        }

        private void EncryptButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Проверка совпадения языка текста и ключа при шифровании
                if (!MagmaCrypto.IsTextLanguageSame(InputTextBox.Text, KeyTextBox.Text))
                {
                    MessageBox.Show("Язык текста и ключа не совпадает!\n\n" +
                        "Текст содержит кириллицу, а ключ - латиницу (или наоборот).\n" +
                        "Рекомендуется использовать одинаковый алфавит для текста и ключа.",
                        "Предупреждение - разные языки",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                }

                ResultTextBox.Text = MagmaCrypto.Encrypt(InputTextBox.Text, KeyTextBox.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при шифровании: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DecryptButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                ResultTextBox.Text = MagmaCrypto.Decrypt(InputTextBox.Text, KeyTextBox.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при расшифровании: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }

        private void CopyButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(ResultTextBox.Text))
                {
                    Clipboard.SetText(ResultTextBox.Text);
                    MessageBox.Show("Текст скопирован в буфер обмена!", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при копировании: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void HelpButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("XOR-гаммирование - простой метод шифрования с использованием операции XOR.\n\n" +
                "Основные характеристики:\n" +
                "• Тип: потоковый шифр\n" +
                "• Использует операцию XOR для шифрования\n" +
                "• Ключ повторяется до длины текста\n" +
                "• Прост в реализации, но требует осторожного использования\n\n" +
                "Как использовать:\n" +
                "1. Введите текст для шифрования/расшифрования\n" +
                "2. Введите ключ (любой текст)\n" +
                "3. Нажмите 'Зашифровать' или 'Расшифровать'\n\n" +
                "Важно:\n" +
                "• Для корректной работы рекомендуется использовать одинаковый алфавит для текста и ключа\n" +
                "• Результат шифрования отображается в формате Base64",
                "Справка - XOR-гаммирование",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }
}