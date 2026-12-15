using atirt.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace atirt.ViewModels
{
    public class MainViewModel : ViewModelBase
    {
        // Kezdőértékek (az újrakezdés is ezekre állít vissza)
        private const double KezdoFiguraX = 328;
        private const double KezdoKorMeret = 150;
        private const double KezdoKorBal = 275;
        private const double KezdoKorFent = 110;

        // 0: indulás, 1: első (sikertelen) próbálkozás,
        // 2-4: három sikeres tanulási lépés.
        private int _lepes;
        private string _feladatSzoveg;
        private string _uzenet;
        private string _kihivasSzoveg;
        private double _figuraX;
        private double _komfortKorMeret;
        private double _komfortKorBal;
        private double _komfortKorFent;
        private bool _meglepetesGombLathato;
        private bool _meglepetesPanelLathato;

        public MainViewModel()
        {
            KihivasCommand = new RelayCommand(_ => Kihivas(), _ => Lepes < 4);
            MaradokCommand = new RelayCommand(_ => Maradok(), _ => Lepes == 0);
            MeglepetesCommand = new RelayCommand(_ => MeglepetesPanelLathato = true);
            UjrakezdesCommand = new RelayCommand(_ => Ujrakezdes());

            Ujrakezdes();
        }

        #region Commandok

        public RelayCommand KihivasCommand { get; }
        public RelayCommand MaradokCommand { get; }
        public RelayCommand MeglepetesCommand { get; }
        public RelayCommand UjrakezdesCommand { get; }

        #endregion

        #region Propertyk

        public int Lepes
        {
            get => _lepes;
            private set
            {
                if (SetProperty(ref _lepes, value))
                {
                    KihivasCommand.RaiseCanExecuteChanged();
                    MaradokCommand.RaiseCanExecuteChanged();
                }
            }
        }

        public string FeladatSzoveg
        {
            get => _feladatSzoveg;
            private set => SetProperty(ref _feladatSzoveg, value);
        }

        public string Uzenet
        {
            get => _uzenet;
            private set => SetProperty(ref _uzenet, value);
        }

        public string KihivasSzoveg
        {
            get => _kihivasSzoveg;
            private set => SetProperty(ref _kihivasSzoveg, value);
        }

        public double FiguraX
        {
            get => _figuraX;
            private set => SetProperty(ref _figuraX, value);
        }

        public double KomfortKorMeret
        {
            get => _komfortKorMeret;
            private set => SetProperty(ref _komfortKorMeret, value);
        }

        public double KomfortKorBal
        {
            get => _komfortKorBal;
            private set => SetProperty(ref _komfortKorBal, value);
        }

        public double KomfortKorFent
        {
            get => _komfortKorFent;
            private set => SetProperty(ref _komfortKorFent, value);
        }

        public bool MeglepetesGombLathato
        {
            get => _meglepetesGombLathato;
            private set => SetProperty(ref _meglepetesGombLathato, value);
        }

        public bool MeglepetesPanelLathato
        {
            get => _meglepetesPanelLathato;
            private set => SetProperty(ref _meglepetesPanelLathato, value);
        }

        #endregion

        #region Logika

        private void Kihivas()
        {
            Lepes++;

            switch (Lepes)
            {
                case 1:
                    Uzenet = "Hoppá! Ez most nem sikerült. Próbáljuk újra?";
                    FeladatSzoveg = "A hibázás a tanulás természetes része.";
                    KihivasSzoveg = "Újra megpróbálom";
                    break;

                case 2:
                    FiguraX = 395;
                    Uzenet = "Sikerült! Kiléptél a komfortzónádból.";
                    FeladatSzoveg = "Az ismeretlenből most tapasztalat lett.";
                    KihivasSzoveg = "Tanulok még valamit";
                    break;

                case 3:
                    // A kör középpontja maradjon (350,185).
                    KomfortKorMeret = 250;
                    KomfortKorBal = 225;
                    KomfortKorFent = 60;
                    Uzenet = "Amit megtanultál, az már ismerősebb!";
                    FeladatSzoveg = "A komfortzónád növekedett.";
                    KihivasSzoveg = "Jöhet az utolsó kihívás";
                    break;

                case 4:
                    FiguraX = 460;
                    Uzenet = "Újabb lépés! Már többre vagy képes, mint az elején.";
                    FeladatSzoveg = "A fejlődés apró, vállalható lépésekből áll.";
                    MeglepetesGombLathato = true;
                    break; // a KihivasCommand a Lepes < 4 feltétel miatt letiltódik
            }
        }

        private void Maradok()
        {
            Uzenet = "Itt biztonságos. De most nem tanultunk újat.";
            FeladatSzoveg = "Bármikor dönthetsz úgy, hogy mégis megpróbálod.";
        }

        private void Ujrakezdes()
        {
            Lepes = 0;
            FiguraX = KezdoFiguraX;
            KomfortKorMeret = KezdoKorMeret;
            KomfortKorBal = KezdoKorBal;
            KomfortKorFent = KezdoKorFent;
            FeladatSzoveg = "A figura biztonságban van. Vajon elindul?";
            Uzenet = "A tanulás egy döntéssel kezdődik.";
            KihivasSzoveg = "Vállalok egy kihívást";
            MeglepetesGombLathato = false;
            MeglepetesPanelLathato = false;
        }

        #endregion
    }
}
