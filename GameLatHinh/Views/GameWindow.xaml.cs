using GameLatHinh.ViewModels;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace GameLatHinh
{
    public partial class GameWindow : Window
    {
        MediaPlayer nhacNen = new MediaPlayer();
        List<MediaPlayer> danhSachAmThanh = new List<MediaPlayer>();
        bool nhacNenDaMo = false;
        bool nhacNenDaSanSang = false;
        bool choPhepPhatNhacNen = false;

        GameViewModel gameVM;

        public GameWindow(int thoiGian, int soLuongBai, int soCap)
        {
            InitializeComponent();

            gameVM = new GameViewModel(thoiGian, soLuongBai, soCap);

            DataContext = gameVM;

            gameVM.YeuCauPhatAmThanh += PhatAmThanh;
            gameVM.BatDauNhacNen += BatDauNhacNen;
            gameVM.DungNhacNen += DungNhacNen;
            gameVM.YeuCauVeMenu += VeMenu;

            gameVM.KhoiDongNhacNen();
        }

        void TheBaiButton_Loaded(object sender, RoutedEventArgs e)
        {
            Button button = (Button)sender;

            if (button.Tag != null)
                return;

            button.Tag = true;

            TheBaiViewModel bai = (TheBaiViewModel)button.DataContext;

            bai.YeuCauLatHinh += () => HieuUngLat(button);
            bai.YeuCauUpHinh += () => HieuUngUp(button);
            bai.YeuCauHieuUngDung += () => HieuUngDung(button);
        }

        async void HieuUngLat(Button button)
        {
            ScaleTransform scale = new ScaleTransform(1, 1);

            button.RenderTransform = scale;
            button.RenderTransformOrigin = new Point(0.5, 0.5);

            DoubleAnimation thuNho = new DoubleAnimation
            {
                To = 0,
                Duration = TimeSpan.FromMilliseconds(150)
            };

            scale.BeginAnimation(ScaleTransform.ScaleXProperty, thuNho);

            await System.Threading.Tasks.Task.Delay(150);

            

            DoubleAnimation phongTo = new DoubleAnimation
            {
                To = 1,
                Duration = TimeSpan.FromMilliseconds(150)
            };

            scale.BeginAnimation(ScaleTransform.ScaleXProperty, phongTo);
        }

        async void HieuUngUp(Button button)
        {
            ScaleTransform scale = new ScaleTransform(1, 1);

            button.RenderTransform = scale;
            button.RenderTransformOrigin = new Point(0.5, 0.5);

            DoubleAnimation thuNho = new DoubleAnimation
            {
                To = 0,
                Duration = TimeSpan.FromMilliseconds(150)
            };

            scale.BeginAnimation(ScaleTransform.ScaleXProperty, thuNho);

            await System.Threading.Tasks.Task.Delay(150);

            DoubleAnimation phongTo = new DoubleAnimation
            {
                To = 1,
                Duration = TimeSpan.FromMilliseconds(150)
            };

            scale.BeginAnimation(ScaleTransform.ScaleXProperty, phongTo);
        }

        async void HieuUngDung(Button button)
        {
            ScaleTransform scale = new ScaleTransform(1, 1);

            button.RenderTransform = scale;
            button.RenderTransformOrigin = new Point(0.5, 0.5);

            DoubleAnimation phongTo = new DoubleAnimation
            {
                To = 1.15,
                Duration = TimeSpan.FromMilliseconds(150),
                AutoReverse = true
            };

            scale.BeginAnimation(ScaleTransform.ScaleXProperty, phongTo);
            scale.BeginAnimation(ScaleTransform.ScaleYProperty, phongTo);

            await System.Threading.Tasks.Task.Delay(300);
        }

        void VeMenu()
        {
            MainWindow mainWindow = new MainWindow();

            mainWindow.Show();

            Close();
        }

        void PhatAmThanh(string duongDan)
        {
            MediaPlayer amThanh = new MediaPlayer();

            danhSachAmThanh.Add(amThanh);

            amThanh.Open(new Uri(duongDan, UriKind.Relative));

            amThanh.MediaEnded += (sender, e) =>
            {
                amThanh.Close();
                danhSachAmThanh.Remove(amThanh);
            };

            amThanh.Play();
        }

        void BatDauNhacNen()
        {
            choPhepPhatNhacNen = true;

            if (!nhacNenDaMo)
            {
                nhacNenDaMo = true;

                nhacNen.MediaOpened += NhacNen_MediaOpened;
                nhacNen.MediaEnded += NhacNen_MediaEnded;

                nhacNen.Open(new Uri("Sounds/BGM.wav", UriKind.Relative));

                return;
            }

            if (nhacNenDaSanSang)
            {
                nhacNen.Position = TimeSpan.Zero;
                nhacNen.Play();
            }
        }

        void NhacNen_MediaOpened(object sender, EventArgs e)
        {
            nhacNenDaSanSang = true;

            nhacNen.Volume = 0.2;

            if (choPhepPhatNhacNen)
                nhacNen.Play();
        }

        void DungNhacNen()
        {
            choPhepPhatNhacNen = false;

            if (nhacNenDaSanSang)
            {
                nhacNen.Stop();
                nhacNen.Position = TimeSpan.Zero;
            }
        }

        void NhacNen_MediaEnded(object sender, EventArgs e)
        {
            if (choPhepPhatNhacNen)
            {
                nhacNen.Position = TimeSpan.Zero;
                nhacNen.Play();
            }
        }

        void Button_MouseEnter(object sender, MouseEventArgs e)
        {
            Button button = (Button)sender;

            button.RenderTransform = new ScaleTransform(1.05, 1.05);
            button.RenderTransformOrigin = new Point(0.5, 0.5);
        }

        void Button_MouseLeave(object sender, MouseEventArgs e)
        {
            Button button = (Button)sender;

            button.RenderTransform = new ScaleTransform(1, 1);
            button.RenderTransformOrigin = new Point(0.5, 0.5);
        }

        protected override void OnClosed(EventArgs e)
        {
            choPhepPhatNhacNen = false;

            nhacNen.Stop();
            nhacNen.Close();

            foreach (MediaPlayer amThanh in danhSachAmThanh)
                amThanh.Close();

            base.OnClosed(e);
        }
    }
}