using GameLatHinh.Models;
using GameLatHinh.Commands;
using System;
using System.Windows.Input;

namespace GameLatHinh.ViewModels
{
    public class TheBaiViewModel : BaseViewModel
    {
        private TheBai theBai;
        private string hinhMatSau;
        private bool daLat;
        private bool daTimThay;

        public string Hinh
        {
            get { return theBai.Hinh; }
        }

        public bool DaLat
        {
            get { return daLat; }
            set
            {
                daLat = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(HinhHienThi));
            }
        }

        public bool DaTimThay
        {
            get { return daTimThay; }
            set
            {
                daTimThay = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(HinhHienThi));
            }
        }

        public string HinhHienThi
        {
            get
            {
                if (DaLat || DaTimThay)
                    return Hinh;

                return hinhMatSau;
            }
        }

        public ICommand LatTheCommand { get; set; }

        public event Action YeuCauLatHinh;
        public event Action YeuCauUpHinh;
        public event Action YeuCauHieuUngDung;

        public TheBaiViewModel(TheBai theBai, string hinhMatSau, Action<TheBaiViewModel> latThe)
        {
            this.theBai = theBai;
            this.hinhMatSau = hinhMatSau;

            LatTheCommand = new RelayCommand(p => latThe(this));
        }

        public void LatHinh()
        {
            YeuCauLatHinh?.Invoke();
        }

        public void UpHinh()
        {
            YeuCauUpHinh?.Invoke();
        }

        public void HieuUngDung()
        {
            YeuCauHieuUngDung?.Invoke();
        }
    }
}