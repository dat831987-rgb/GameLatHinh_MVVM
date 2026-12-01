
using GameLatHinh.Commands;
using GameLatHinh.Models;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;

namespace GameLatHinh.ViewModels
{
    public class GameViewModel : BaseViewModel
    {
        ObservableCollection<TheBaiViewModel> danhSachBai = new ObservableCollection<TheBaiViewModel>();

        TheBaiViewModel bai1;
        TheBaiViewModel bai2;

        bool dangXuLy = false;

        int diem = 0;
        int luot = 0;
        int soCapTimThay = 0;
        int thoiGian;
        int thoiGianBanDau;
        int soLuongBai;
        int soCap;

        DispatcherTimer timer;

        bool amThanhBat = true;

        Visibility manHinhGameVisibility = Visibility.Visible;
        Visibility manHinhKetThucVisibility = Visibility.Collapsed;

        string ketQua;
        string ketQuaChiTiet;

        public ObservableCollection<TheBaiViewModel> DanhSachBai
        {
            get { return danhSachBai; }
        }

        public int Diem
        {
            get { return diem; }
            set
            {
                diem = value;
                OnPropertyChanged();
            }
        }

        public int Luot
        {
            get { return luot; }
            set
            {
                luot = value;
                OnPropertyChanged();
            }
        }

        public int ThoiGian
        {
            get { return thoiGian; }
            set
            {
                thoiGian = value;
                OnPropertyChanged();
            }
        }

        public int SoHang
        {
            get { return soLuongBai == 16 ? 4 : 6; }
        }

        public int SoCot
        {
            get { return soLuongBai == 16 ? 4 : 6; }
        }

        public Visibility ManHinhGameVisibility
        {
            get { return manHinhGameVisibility; }
            set
            {
                manHinhGameVisibility = value;
                OnPropertyChanged();
            }
        }

        public Visibility ManHinhKetThucVisibility
        {
            get { return manHinhKetThucVisibility; }
            set
            {
                manHinhKetThucVisibility = value;
                OnPropertyChanged();
            }
        }

        public string KetQua
        {
            get { return ketQua; }
            set
            {
                ketQua = value;
                OnPropertyChanged();
            }
        }

        public string KetQuaChiTiet
        {
            get { return ketQuaChiTiet; }
            set
            {
                ketQuaChiTiet = value;
                OnPropertyChanged();
            }
        }

        public int DiemKetQua
        {
            get { return Diem; }
        }

        public int LuotKetQua
        {
            get { return Luot; }
        }

        public string BieuTuongAmThanh
        {
            get { return amThanhBat ? "🔊" : "🔇"; }
        }

        public ICommand ChoiLaiCommand { get; set; }
        public ICommand VeMenuCommand { get; set; }
        public ICommand AmThanhCommand { get; set; }

        public event Action<string> YeuCauPhatAmThanh;
        public event Action BatDauNhacNen;
        public event Action DungNhacNen;
        public event Action YeuCauVeMenu;

        public GameViewModel(int thoiGian, int soLuongBai, int soCap)
        {
            thoiGianBanDau = thoiGian;
            this.soLuongBai = soLuongBai;
            this.soCap = soCap;

            ChoiLaiCommand = new RelayCommand(p => BatDauGame());
            VeMenuCommand = new RelayCommand(p => YeuCauVeMenu?.Invoke());
            AmThanhCommand = new RelayCommand(p => DoiAmThanh());

            BatDauGame();
        }

        void TaoDanhSachBai()
        {
            string[] hinh =
            {
                "/Images/Bird.png", "/Images/Bird.png",
                "/Images/Turtle.png", "/Images/Turtle.png",
                "/Images/Chicken.png", "/Images/Chicken.png",
                "/Images/Cow.png", "/Images/Cow.png",
                "/Images/Dog.png", "/Images/Dog.png",
                "/Images/Elephant.png", "/Images/Elephant.png",
                "/Images/Monkey.png", "/Images/Monkey.png",
                "/Images/Ball.png", "/Images/Ball.png",
                "/Images/Pig.png", "/Images/Pig.png",
                "/Images/Bear.png", "/Images/Bear.png",
                "/Images/Bee.png", "/Images/Bee.png",
                "/Images/Doll.png", "/Images/Doll.png",
                "/Images/Grape.png", "/Images/Grape.png",
                "/Images/Lizard.png", "/Images/Lizard.png",
                "/Images/Motor.png", "/Images/Motor.png",
                "/Images/Pineapple.png", "/Images/Pineapple.png",
                "/Images/Sun.png", "/Images/Sun.png",
                "/Images/Table.png", "/Images/Table.png"
            };

            danhSachBai.Clear();

            for (int i = 0; i < soLuongBai; i++)
            {
                TheBai bai = new TheBai();

                bai.Hinh = hinh[i];
                bai.DaLat = false;
                bai.DaTimThay = false;

                danhSachBai.Add(new TheBaiViewModel(
                    bai,
                    "/Images/Question.png",
                    LatThe
                ));
            }

            XaoTronBai();
        }

        void XaoTronBai()
        {
            Random random = new Random();

            for (int i = danhSachBai.Count - 1; i > 0; i--)
            {
                int j = random.Next(i + 1);

                TheBaiViewModel temp = danhSachBai[i];

                danhSachBai[i] = danhSachBai[j];
                danhSachBai[j] = temp;
            }
        }

        async void LatThe(TheBaiViewModel bai)
        {
            if (dangXuLy || bai.DaLat || bai.DaTimThay)
                return;

            dangXuLy = true;

            bai.LatHinh();

            bai.DaLat = true;

            YeuCauPhatAmThanh?.Invoke("Sounds/CardFlip.wav");

            await Task.Delay(300);

            if (bai1 == null)
            {
                bai1 = bai;
                dangXuLy = false;
                return;
            }

            bai2 = bai;

            Luot++;

            await Task.Delay(1000);

            if (bai1.Hinh == bai2.Hinh)
            {
                bai1.DaTimThay = true;
                bai2.DaTimThay = true;

                bai1.HieuUngDung();
                bai2.HieuUngDung();

                YeuCauPhatAmThanh?.Invoke("Sounds/Correct.wav");

                Diem += 10;

                soCapTimThay++;

                if (soCapTimThay == soCap)
                {
                    HienThiKetQua(true);
                }
            }
            else
            {
                YeuCauPhatAmThanh?.Invoke("Sounds/Wrong.wav");

                bai1.UpHinh();
                bai2.UpHinh();

                await Task.Delay(300);

                bai1.DaLat = false;
                bai2.DaLat = false;
            }

            bai1 = null;
            bai2 = null;

            dangXuLy = false;
        }

        void BatDauGame()
        {
            if (timer != null)
                timer.Stop();

            ManHinhGameVisibility = Visibility.Visible;
            ManHinhKetThucVisibility = Visibility.Collapsed;

            Diem = 0;
            Luot = 0;
            soCapTimThay = 0;

            bai1 = null;
            bai2 = null;

            dangXuLy = false;

            ThoiGian = thoiGianBanDau;

            TaoDanhSachBai();

            OnPropertyChanged(nameof(DiemKetQua));
            OnPropertyChanged(nameof(LuotKetQua));
            OnPropertyChanged(nameof(SoHang));
            OnPropertyChanged(nameof(SoCot));

            timer = new DispatcherTimer();

            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;
            timer.Start();

            if (amThanhBat)
                BatDauNhacNen?.Invoke();
        }

        void Timer_Tick(object sender, EventArgs e)
        {
            ThoiGian--;

            if (ThoiGian <= 0)
                HienThiKetQua(false);
        }

        void HienThiKetQua(bool thang)
        {
            timer.Stop();

            dangXuLy = true;

            if (thang)
            {
                YeuCauPhatAmThanh?.Invoke("Sounds/Win.wav");

                KetQua = "CHÚC MỪNG!";
                KetQuaChiTiet = "Bạn đã tìm được tất cả các cặp hình!";
            }
            else
            {
                YeuCauPhatAmThanh?.Invoke("Sounds/Lose.wav");

                KetQua = "GAME OVER";
                KetQuaChiTiet = "Bạn đã hết thời gian!";
            }

            ManHinhGameVisibility = Visibility.Collapsed;
            ManHinhKetThucVisibility = Visibility.Visible;

            OnPropertyChanged(nameof(DiemKetQua));
            OnPropertyChanged(nameof(LuotKetQua));
        }

        void DoiAmThanh()
        {
            amThanhBat = !amThanhBat;

            OnPropertyChanged(nameof(BieuTuongAmThanh));

            if (amThanhBat)
                BatDauNhacNen?.Invoke();
            else
                DungNhacNen?.Invoke();
        }

        public void KhoiDongNhacNen()
        {
            if (amThanhBat)
                BatDauNhacNen?.Invoke();
        }
    }
}
