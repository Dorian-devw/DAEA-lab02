using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Animation;

namespace daea_lab02_fso.Views
{
    public partial class MenuWindow : Window
    {
        private bool _isSubmenuExpanded = false;

        public MenuWindow()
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

        private void BtnMinimize_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void BtnExit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Category_MouseEnter(object sender, MouseEventArgs e)
        {
            if (sender is Button btn && btn.Tag is string category)
            {
                // Hide all subpanels initially
                PanelOperaciones.Visibility = Visibility.Collapsed;
                PanelMantenimientos.Visibility = Visibility.Collapsed;
                PanelReportes.Visibility = Visibility.Collapsed;

                bool hasSubmenu = false;

                switch (category)
                {
                    case "Operaciones":
                        PanelOperaciones.Visibility = Visibility.Visible;
                        hasSubmenu = true;
                        break;
                    case "Mantenimientos":
                        PanelMantenimientos.Visibility = Visibility.Visible;
                        hasSubmenu = true;
                        break;
                    case "Reportes":
                        PanelReportes.Visibility = Visibility.Visible;
                        hasSubmenu = true;
                        break;
                }

                if (hasSubmenu)
                {
                    ExpandSubmenu();
                }
                else
                {
                    CollapseSubmenu();
                }
            }
        }

        private void MenuNavigationArea_MouseLeave(object sender, MouseEventArgs e)
        {
            CollapseSubmenu();
        }

        private void ExpandSubmenu()
        {
            if (_isSubmenuExpanded && SubmenuContainer.Width == 200) return;

            DoubleAnimation anim = new DoubleAnimation
            {
                From = SubmenuContainer.Width,
                To = 220,
                Duration = TimeSpan.FromMilliseconds(220),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };

            SubmenuContainer.BeginAnimation(FrameworkElement.WidthProperty, anim);
            _isSubmenuExpanded = true;
        }

        private void CollapseSubmenu()
        {
            if (!_isSubmenuExpanded && SubmenuContainer.Width == 0) return;

            DoubleAnimation anim = new DoubleAnimation
            {
                From = SubmenuContainer.Width,
                To = 0,
                Duration = TimeSpan.FromMilliseconds(180),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn }
            };

            SubmenuContainer.BeginAnimation(FrameworkElement.WidthProperty, anim);
            _isSubmenuExpanded = false;
        }

        private void VerIngresos_Click(object sender, RoutedEventArgs e)
        {
            var win = new RegistroIngresosWindow();
            win.Owner = this;
            win.ShowDialog();
        }

        private void VerSalidas_Click(object sender, RoutedEventArgs e)
        {
            var win = new RegistroSalidasWindow();
            win.Owner = this;
            win.ShowDialog();
        }

        private void VerConductores_Click(object sender, RoutedEventArgs e)
        {
            var win = new RegistrarConductorWindow();
            win.Owner = this;
            win.ShowDialog();
        }

        private void VerTransportistas_Click(object sender, RoutedEventArgs e)
        {
            var win = new ListaTransportistasWindow();
            win.Owner = this;
            win.ShowDialog();
        }

        private void VerCamiones_Click(object sender, RoutedEventArgs e)
        {
            var win = new ListaCamionesWindow();
            win.Owner = this;
            win.ShowDialog();
        }

        private void VerProductos_Click(object sender, RoutedEventArgs e)
        {
            var win = new ListaProductosWindow();
            win.Owner = this;
            win.ShowDialog();
        }

        private void VerReporteIngresos_Click(object sender, RoutedEventArgs e)
        {
            var win = new ReporteIngresosWindow();
            win.Owner = this;
            win.ShowDialog();
        }

        private void VerReporteCargas_Click(object sender, RoutedEventArgs e)
        {
            var win = new ReporteCargasWindow();
            win.Owner = this;
            win.ShowDialog();
        }

        private void VerAjustes_Click(object sender, RoutedEventArgs e)
        {
            var win = new AjustesWindow();
            win.Owner = this;
            win.ShowDialog();
        }

        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            Application.Current.Shutdown();
        }
    }
}

