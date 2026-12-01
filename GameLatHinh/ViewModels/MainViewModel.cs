using GameLatHinh.Commands;
using System;
using System.Windows;
using System.Windows.Input;

namespace GameLatHinh.ViewModels
{
    public class MainViewModel : BaseViewModel
    {
        private Visibility menuVisibility = Visibility.Visible;
        private Visibility doKhoVisibility = Visibility.Collapsed;
        private Visibility huongDanVisibility = Visibility.Collapsed;

        private readonly Action<int, int, int> moGame;
        private readonly Action thoat;

        public Visibility MenuVisibility
        {
            get { return menuVisibility; }
            set
            {
                menuVisibility = value;
                OnPropertyChanged();
            }
        }

        public Visibility DoKhoVisibility
        {
            get { return doKhoVisibility; }
            set
            {
                doKhoVisibility = value;
                OnPropertyChanged();
            }
        }

        public Visibility HuongDanVisibility
        {
            get { return huongDanVisibility; }
            set
            {
                huongDanVisibility = value;
                OnPropertyChanged();
            }
        }

        public ICommand ChoiNgayCommand { get; set; }
        public ICommand HuongDanCommand { get; set; }
        public ICommand QuayLaiHuongDanCommand { get; set; }
        public ICommand ThoatCommand { get; set; }
        public ICommand ChonDeCommand { get; set; }
        public ICommand ChonVuaCommand { get; set; }
        public ICommand ChonKhoCommand { get; set; }
        public ICommand QuayLaiCommand { get; set; }

        public MainViewModel(Action<int, int, int> moGame, Action thoat)
        {
            this.moGame = moGame;
            this.thoat = thoat;

            ChoiNgayCommand = new RelayCommand(p => ChoiNgay());
            HuongDanCommand = new RelayCommand(p => HuongDan());
            QuayLaiHuongDanCommand = new RelayCommand(p => QuayLaiHuongDan());
            ThoatCommand = new RelayCommand(p => thoat());
            ChonDeCommand = new RelayCommand(p => moGame(90, 16, 8));
            ChonVuaCommand = new RelayCommand(p => moGame(60, 16, 8));
            ChonKhoCommand = new RelayCommand(p => moGame(150, 36, 18));
            QuayLaiCommand = new RelayCommand(p => QuayLai());
        }

        void ChoiNgay()
        {
            MenuVisibility = Visibility.Collapsed;
            DoKhoVisibility = Visibility.Visible;
        }

        void HuongDan()
        {
            MenuVisibility = Visibility.Collapsed;
            HuongDanVisibility = Visibility.Visible;
        }

        void QuayLaiHuongDan()
        {
            HuongDanVisibility = Visibility.Collapsed;
            MenuVisibility = Visibility.Visible;
        }

        void QuayLai()
        {
            DoKhoVisibility = Visibility.Collapsed;
            MenuVisibility = Visibility.Visible;
        }
    }
}