using System;
using System.Windows;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace EncryptorByMasha
{
    public partial class AES : Window
    {
        public AES()
        {
            InitializeComponent();
        }

        public static string EncryptAES(string plainText, string key)
        {
            using (var aes = Aes.Create())
            {
                aes.Key = GetAesKey(key);
                aes.GenerateIV();
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                using (var encryptor = aes.CreateEncryptor())
                {
                    byte[] inputBytes = Encoding.UTF8.GetBytes(plainText);
                    byte[] encryptedBytes = encryptor.TransformFinalBlock(inputBytes, 0, inputBytes.Length);

                    byte[] result = new byte[aes.IV.Length + encryptedBytes.Length];
                    Buffer.BlockCopy(aes.IV, 0, result, 0, aes.IV.Length);
                    Buffer.BlockCopy(encryptedBytes, 0, result, aes.IV.Length, encryptedBytes.Length);
                    return Convert.ToBase64String(result);
                }
            }
        }

        public static string DecryptAES(string cipherBase64, string key)
        {
            byte[] fullCipher = Convert.FromBase64String(cipherBase64);

            using (var aes = Aes.Create())
            {
                aes.Key = GetAesKey(key);
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                byte[] iv = new byte[16];
                byte[] cipherBytes = new byte[fullCipher.Length - 16];
                Buffer.BlockCopy(fullCipher, 0, iv, 0, iv.Length);
                Buffer.BlockCopy(fullCipher, 16, cipherBytes, 0, cipherBytes.Length);
                aes.IV = iv;

                using (var decryptor = aes.CreateDecryptor())
                {
                    byte[] decryptedBytes = decryptor.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length);
                    return Encoding.UTF8.GetString(decryptedBytes);
                }
            }
        }

        private static byte[] GetAesKey(string key)
        {
            using (var sha = SHA256.Create())
            {
                return sha.ComputeHash(Encoding.UTF8.GetBytes(RemoveWhiteSpaces(key)));
            }
        }

        private static string RemoveWhiteSpaces(string input)
        {
            var sb = new StringBuilder();
            foreach (var ch in input)
                if (!char.IsWhiteSpace(ch)) sb.Append(ch);
            return sb.ToString();
        }

        private static bool IsTextLanguageSame(string text1, string text2)
        {
            if (string.IsNullOrEmpty(text1) || string.IsNullOrEmpty(text2))
                return true;

            Regex cyrillicRegex = new Regex(@"\p{IsCyrillic}");
            Regex latinRegex = new Regex(@"[a-zA-Z]");

            bool text1HasCyrillic = cyrillicRegex.IsMatch(text1);
            bool text1HasLatin = latinRegex.IsMatch(text1);
            bool text2HasCyrillic = cyrillicRegex.IsMatch(text2);
            bool text2HasLatin = latinRegex.IsMatch(text2);

            if ((text1HasCyrillic && !text1HasLatin && text2HasLatin && !text2HasCyrillic) ||
                (text1HasLatin && !text1HasCyrillic && text2HasCyrillic && !text2HasLatin))
            {
                return false;
            }

            return true;
        }

        private void EncryptButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!IsTextLanguageSame(InputTextBox.Text, KeyTextBox.Text))
                {
                    MessageBox.Show("Язык текста и ключа не совпадает!\n\n" +
                        "Текст содержит кириллицу, а ключ - латиницу (или наоборот).\n" +
                        "Рекомендуется использовать одинаковый алфавит для текста и ключа.",
                        "Предупреждение - разные языки",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                }

                ResultTextBox.Text = EncryptAES(InputTextBox.Text, KeyTextBox.Text);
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
                ResultTextBox.Text = DecryptAES(InputTextBox.Text, KeyTextBox.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при расшифровании: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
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

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }

        private void HelpButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("AES (Advanced Encryption Standard) - современный симметричный алгоритм блочного шифрования.\n\n" +
                "Основные характеристики:\n" +
                "• Размер блока: 128 бит (16 байт)\n" +
                "• Размеры ключа: 128, 192 или 256 бит\n" +
                "• Количество раундов: 10, 12 или 14\n" +
                "• Тип: симметричное шифрование (один ключ для шифрования и расшифрования)\n\n" +
                "Как использовать:\n" +
                "1. Введите текст для шифрования/расшифрования\n" +
                "2. Введите ключ (автоматически генерируется или введите свой)\n" +
                "3. Нажмите 'Зашифровать' или 'Расшифровать'\n" +
                "4. Сохраните ключ - он понадобится для расшифрования!\n\n" +
                "Результат шифрования отображается в формате Base64.",
                "Справка - AES",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }
}