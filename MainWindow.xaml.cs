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

namespace Ariketa1_6
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void KeyDown1(object sender, KeyEventArgs e)
        {
            
            if (e.Key == Key.Enter)
            {
                        bi.Focus();
                }
            
        }
        private void KeyDown2(object sender, KeyEventArgs e)
        {

            if (e.Key == Key.Enter)
            {
                hiru.Focus();
            }

        }
        private void KeyDown3(object sender, KeyEventArgs e)
        {

            if (e.Key == Key.Enter)
            {
                bat.Focus();
            }

        }

        private void Limpia(object sender, RoutedEventArgs e)
        {
            bat.Text = "";
            bi.Text = "";
            hiru.Text = "";
        }
        private void Sal(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}