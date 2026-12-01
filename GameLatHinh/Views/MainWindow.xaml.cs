using System.Windows;
using System.Windows.Controls;
using GameLatHinh.ViewModels;

namespace GameLatHinh
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            DataContext = new MainViewModel(MoGame, Close);
        }

        void MoGame(int thoiGian, int soLuongBai, int soCap)
        {
            GameWindow gameWindow = new GameWindow(thoiGian, soLuongBai, soCap);

            gameWindow.Show();

            Close();
        }

        private void Button_MouseEnter(object sender, System.Windows.Input.MouseEventArgs e)
        {
            Button button = (Button)sender;

            button.FontSize = 25;
        }

        private void Button_MouseLeave(object sender, System.Windows.Input.MouseEventArgs e)
        {
            Button button = (Button)sender;

            button.FontSize = 22;
        }
    }
}