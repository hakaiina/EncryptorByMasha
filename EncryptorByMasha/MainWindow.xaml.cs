using System;
using System.Collections.Generic;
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

namespace EncryptorByMasha
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void MorzeButton_Click(object sender, RoutedEventArgs e)
        {
            Morze morzeWindow = new Morze();
            morzeWindow.Show();
            this.Close();
        }
        private void VigenereButton_Click(object sender, RoutedEventArgs e)
        {
            Vigenere vigenereWindow = new Vigenere();
            vigenereWindow.Show();
            this.Close();
        }
        private void AESButton_Click(object sender, RoutedEventArgs e)
        {
            AES AESWindow = new AES();
            AESWindow.Show();
            this.Close();
        }

        private void MagmaButton_Click(object sender, RoutedEventArgs e)
        {
            Magma magmaWindow = new Magma();
            magmaWindow.Show();
            this.Close();
        }
        private void HelpButton_Click(object sender, RoutedEventArgs e)
        {
            HelpWindow helpWindow = new HelpWindow();
            helpWindow.Show();
        }
    }

}
