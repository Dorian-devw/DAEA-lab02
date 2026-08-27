using System.Windows;
using System.Windows.Input;

namespace daea_lab02_fso.Views
{
    public partial class RegistrarConductorWindow : Window
    {
        public RegistrarConductorWindow()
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

        private void BtnVerLista_Click(object sender, RoutedEventArgs e)
        {
            var win = new ListaConductoresWindow();
            win.Owner = this;
            win.ShowDialog();
        }
    }
}

