using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace EncryptorByMasha
{
    public partial class Morze : Window
    {
        private static readonly Dictionary<char, string> MorzeCode = new Dictionary<char, string>()
        {
            // Русские буквы
            {'А', ".-"},     {'Б', "-..."},   {'В', ".--"},    {'Г', "--."},
            {'Д', "-.."},    {'Е', "."},      {'Ж', "...-"},   {'З', "--.."},
            {'И', ".."},     {'Й', ".---"},   {'К', "-.-"},    {'Л', ".-.."},
            {'М', "--"},     {'Н', "-."},     {'О', "---"},    {'П', ".--."},
            {'Р', ".-."},    {'С', "..."},    {'Т', "-"},      {'У', "..-"},
            {'Ф', "..-."},   {'Х', "...."},   {'Ц', "-.-."},   {'Ч', "---."},
            {'Ш', "----"},   {'Щ', "--.-"},   {'Ъ', "--.--"},  {'Ы', "-.--"},
            {'Ь', "-..-"},   {'Э', "..-.."},  {'Ю', "..--"},   {'Я', ".-.-"},

            // Английские буквы
            {'A', ".-"},     {'B', "-..."},   {'C', "-.-."},   {'D', "-.."},
            {'E', "."},      {'F', "..-."},   {'G', "--."},    {'H', "...."},
            {'I', ".."},     {'J', ".---"},   {'K', "-.-"},    {'L', ".-.."},
            {'M', "--"},     {'N', "-."},     {'O', "---"},    {'P', ".--."},
            {'Q', "--.-"},   {'R', ".-."},    {'S', "..."},    {'T', "-"},
            {'U', "..-"},    {'V', "...-"},   {'W', ".--"},    {'X', "-..-"},
            {'Y', "-.--"},   {'Z', "--.."},

            // Цифры и символы
            {'0', "-----"},  {'1', ".----"},  {'2', "..---"},  {'3', "...--"},
            {'4', "....-"},  {'5', "....."},  {'6', "-...."},  {'7', "--..."},
            {'8', "---.."},  {'9', "----."},
            {'.', "......"}, {',', ".-.-.-"}, {':', "---..."}, {';', "-.-.-."},
            {'(', "-.--.-"}, {')', "-.--.-"}, {'"', ".-..-."}, {'\'', ".----."},
            {'-', "-....-"}, {'/', "-..-."},  {'?', "..--.."}, {'!', "--..--"},
            {'@', ".--.-."}, {'=', "-...-"},  {'+', ".-.-."},  {' ', "/"}
        };

        private static readonly Dictionary<string, char> MorzeToRu = new Dictionary<string, char>();
        private static readonly Dictionary<string, char> MorzeToEn = new Dictionary<string, char>();
        private static readonly Dictionary<string, char> MorzeToCommon = new Dictionary<string, char>();

        private static readonly Dictionary<char, string> Transliteration = new Dictionary<char, string>()
        {
            {'А',"A"}, {'Б',"B"}, {'В',"V"}, {'Г',"G"}, {'Д',"D"}, {'Е',"E"}, {'Ё',"E"},
            {'Ж',"ZH"}, {'З',"Z"}, {'И',"I"}, {'Й',"Y"}, {'К',"K"}, {'Л',"L"}, {'М',"M"},
            {'Н',"N"}, {'О',"O"}, {'П',"P"}, {'Р',"R"}, {'С',"S"}, {'Т',"T"}, {'У',"U"},
            {'Ф',"F"}, {'Х',"KH"}, {'Ц',"TS"}, {'Ч',"CH"}, {'Ш',"SH"}, {'Щ',"SCH"},
            {'Ъ',""}, {'Ы',"Y"}, {'Ь',""}, {'Э',"E"}, {'Ю',"YU"}, {'Я',"YA"}
        };

        static Morze()
        {
            foreach (var pair in MorzeCode)
            {
                if (pair.Key >= 'А' && pair.Key <= 'Я')
                {
                    if (!MorzeToRu.ContainsKey(pair.Value))
                        MorzeToRu.Add(pair.Value, pair.Key);
                }
                else if (pair.Key >= 'A' && pair.Key <= 'Z')
                {
                    if (!MorzeToEn.ContainsKey(pair.Value))
                        MorzeToEn.Add(pair.Value, pair.Key);
                }
                else
                {
                    if (!MorzeToCommon.ContainsKey(pair.Value))
                        MorzeToCommon.Add(pair.Value, pair.Key);
                }
            }
        }

        public Morze()
        {
            InitializeComponent();
        }

        private void EncryptButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string text = InputTextBox.Text.ToUpper();
                text = text.Replace('Ё', 'Е');

                StringBuilder sb = new StringBuilder();
                foreach (char c in text)
                {
                    if (MorzeCode.ContainsKey(c))
                    {
                        sb.Append(MorzeCode[c] + " ");
                    }
                    else if (c == ' ')
                    {
                        sb.Append("/ ");
                    }
                    else
                    {
                        sb.Append("..--.. ");
                    }
                }
                ResultTextBox.Text = sb.ToString().Trim();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при шифровании: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private string ToTranslit(string text)
        {
            StringBuilder sb = new StringBuilder();
            foreach (char c in text)
            {
                if (Transliteration.ContainsKey(c))
                    sb.Append(Transliteration[c]);
                else
                    sb.Append(c);
            }
            return sb.ToString();
        }

        private void DecryptButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string input = InputTextBox.Text.Trim();
                string[] parts = input.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                StringBuilder sb = new StringBuilder();

                bool hasRussian = false;
                bool hasEnglish = false;

                foreach (string part in parts)
                {
                    if (part == "/")
                    {
                        sb.Append(' ');
                    }
                    else if (MorzeToCommon.ContainsKey(part))
                    {
                        sb.Append(MorzeToCommon[part]);
                    }
                    else if (MorzeToEn.ContainsKey(part))
                    {
                        hasEnglish = true;
                        sb.Append(MorzeToEn[part]);
                    }
                    else if (MorzeToRu.ContainsKey(part))
                    {
                        hasRussian = true;
                        sb.Append(MorzeToRu[part]);
                    }
                    else
                    {
                        sb.Append('?');
                    }
                }

                string result = sb.ToString();

                // Если есть русские буквы и нет английских, транслитерируем
                if (hasRussian && !hasEnglish)
                {
                    result = ToTranslit(result);
                }

                ResultTextBox.Text = result;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при дешифровании: {ex.Message}", "Ошибка",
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
            this.Close();
        }

        private void HelpButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Азбука Морзе - способ кодирования букв алфавита, цифр и знаков препинания с помощью точек и тире.\n\n" +
                          "• Точка обозначается как '.'\n" +
                          "• Тире обозначается как '-'\n" +
                          "• Пробел между словами обозначается как '/'\n\n" +
                          "Введите текст и нажмите 'Зашифровать' для преобразования в код Морзе, или введите код Морзе и нажмите 'Расшифровать' для обратного преобразования.",
                          "Справка - Азбука Морзе",
                          MessageBoxButton.OK,
                          MessageBoxImage.Information);
        }

        // Вспомогательные методы для определения языка букв
        private bool IsRussianLetter(char c)
        {
            return (c >= 'А' && c <= 'Я') || c == 'Ё';
        }

        private bool IsEnglishLetter(char c)
        {
            return (c >= 'A' && c <= 'Z');
        }
    }
}