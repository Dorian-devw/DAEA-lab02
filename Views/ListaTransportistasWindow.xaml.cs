using System.Windows;
using System.Windows.Input;

namespace daea_lab02_fso.Views
{
    public partial class ListaTransportistasWindow : Window
    {
        public ListaTransportistasWindow()
        {
            InitializeComponent();
        }

        private void TitleBar_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Left)
            {
                this.DragMove();
            }
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
