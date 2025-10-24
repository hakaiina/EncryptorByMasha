using EncryptorByMasha;
using System;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace EncryptorByMasha
{
    public partial class Vigenere : Window
    {
        private const string RussianAlphabet = "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯ";
        private const string EnglishAlphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";

        private static readonly Random random = new Random();

        private readonly Regex russianRegex = new Regex(@"^[\p{IsCyrillic}\s\.,!?\-\""':;\(\)]*$");
        private readonly Regex englishRegex = new Regex(@"^[A-Za-z\s\.,!?\-\""':;\(\)]*$");

        public Vigenere()
        {
            InitializeComponent();
        }

        private void EncryptButton_Click(object sender, RoutedEventArgs e)
        {
            string text = InputTextBox.Text;
            string key = KeyTextBox.Text;

            if (string.IsNullOrWhiteSpace(key))
            {
                MessageBox.Show("Введите ключ!");
                return;
            }

            string alphabet = DetectAlphabet(text, key);
            if (alphabet == null)
            {
                MessageBox.Show("Текст и ключ должны быть на одном языке (русский или английский)!");
                return;
            }

            ResultTextBox.Text = VizhinerEncrypt(text, key, alphabet);
        }

        private void DecryptButton_Click(object sender, RoutedEventArgs e)
        {
            string text = InputTextBox.Text;
            string key = KeyTextBox.Text;

            if (string.IsNullOrWhiteSpace(key))
            {
                MessageBox.Show("Введите ключ!");
                return;
            }

            string alphabet = DetectAlphabet(text, key);
            if (alphabet == null)
            {
                MessageBox.Show("Текст и ключ должны быть на одном языке (русский или английский)!");
                return;
            }

            ResultTextBox.Text = VizhinerDecrypt(text, key, alphabet);
        }

        private string DetectAlphabet(string text, string key)
        {
            if (IsRussianText(text) && IsRussianText(key))
                return RussianAlphabet;
            if (IsEnglishText(text) && IsEnglishText(key))
                return EnglishAlphabet;
            return null;
        }

        private bool IsRussianText(string text) => russianRegex.IsMatch(text);
        private bool IsEnglishText(string text) => englishRegex.IsMatch(text);

        private string VizhinerEncrypt(string text, string key, string alphabet)
        {
            var sb = new StringBuilder();
            int keyIndex = 0;

            foreach (char c in text)
            {
                if (IsLetter(c, alphabet))
                {
                    bool isLower = char.IsLower(c);
                    char upperC = char.ToUpper(c);

                    int textPos = alphabet.IndexOf(upperC);
                    int keyPos = alphabet.IndexOf(char.ToUpper(key[keyIndex % key.Length]));

                    int newPos = (textPos + keyPos) % alphabet.Length;
                    char newChar = alphabet[newPos];

                    sb.Append(isLower ? char.ToLower(newChar) : newChar);
                    keyIndex++;
                }
                else
                {
                    sb.Append(c);
                }
            }

            return sb.ToString();
        }

        private string VizhinerDecrypt(string text, string key, string alphabet)
        {
            var sb = new StringBuilder();
            int keyIndex = 0;

            foreach (char c in text)
            {
                if (IsLetter(c, alphabet))
                {
                    bool isLower = char.IsLower(c);
                    char upperC = char.ToUpper(c);

                    int textPos = alphabet.IndexOf(upperC);
                    int keyPos = alphabet.IndexOf(char.ToUpper(key[keyIndex % key.Length]));

                    int newPos = (textPos - keyPos + alphabet.Length) % alphabet.Length;
                    char newChar = alphabet[newPos];

                    sb.Append(isLower ? char.ToLower(newChar) : newChar);
                    keyIndex++;
                }
                else
                {
                    sb.Append(c);
                }
            }

            return sb.ToString();
        }

        private bool IsLetter(char c, string alphabet)
        {
            return alphabet.Contains(char.ToUpper(c));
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

        private void GenerateKeyButton_Click(object sender, RoutedEventArgs e)
        {
            string text = InputTextBox.Text;
            if (string.IsNullOrWhiteSpace(text))
            {
                MessageBox.Show("Сначала введите текст!");
                return;
            }

            string lang = null;
            if (IsRussianText(text) && !IsEnglishText(text))
                lang = "RU";
            else if (IsEnglishText(text) && !IsRussianText(text))
                lang = "EN";

            if (lang == null)
            {
                MessageBox.Show("Текст должен содержать только русские или только английские буквы!");
                return;
            }

            string key = GenerateKeyButton_Click(text, lang);
            KeyTextBox.Text = key;
        }

        private string GenerateKeyButton_Click(string text, string lang)
        {
            string alphabet = lang == "RU"
                ? "АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯабвгдеёжзийклмнопрстуфхцчшщъыьэюя"
                : "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";

            var sb = new StringBuilder();

            foreach (char c in text)
            {
                if (char.IsLetter(c))
                {
                    sb.Append(alphabet[random.Next(alphabet.Length)]);
                }
                else
                {
                    sb.Append(c);
                }
            }

            return sb.ToString();
        }
        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }

        private void HelpButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Шифр Виженера - классический полиалфавитный шифр подстановки.\n\n" +
                "Основные характеристики:\n" +
                "• Тип: полиалфавитный шифр подстановки\n" +
                "• Использует ключевое слово для шифрования\n" +
                "• Устойчив к частотному анализу (в отличие от моноалфавитных шифров)\n" +
                "• Прост в понимании и реализации\n\n" +
                "Как использовать:\n" +
                "1. Введите текст для шифрования/расшифрования (только буквы)\n" +
                "2. Введите ключевое слово (только буквы)\n" +
                "3. Нажмите 'Зашифровать' или 'Расшифровать'\n" +
                "4. Регистр букв сохраняется при шифровании\n\n" +
                "Принцип работы:\n" +
                "• Каждая буква текста сдвигается на позицию соответствующей буквы ключа\n" +
                "• Ключ повторяется до длины текста\n" +
                "• A=0, B=1, ..., Z=25 (для английского алфавита)",
                "Справка - Шифр Виженера",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }
}