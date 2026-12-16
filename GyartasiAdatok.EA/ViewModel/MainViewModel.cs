using GyartasiAdatok.EA.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GyartasiAdatok.EA.ViewModel
{
    internal class MainViewModel : ViewModelBase
    {
        private string _kivalasztottRajzszam;
        private decimal _osszKoltseg;
        private string _hibaUzenet = string.Empty;

        public ObservableCollection<GyartasiTetel> Tetelek { get; } = new ObservableCollection<GyartasiTetel>();
        public ObservableCollection<string> Rajzszamok { get; } = new ObservableCollection<string>();

        public string KivalasztottRajzszam
        {
            get => _kivalasztottRajzszam;
            set
            {
                if (_kivalasztottRajzszam == value) return;
                _kivalasztottRajzszam = value;
                OnPropertyChanged(nameof(KivalasztottRajzszam));
                OsszKoltsegFrissites();
            }
        }

        public decimal OsszKoltseg
        {
            get => _osszKoltseg;
            set
            {
                if (_osszKoltseg == value) return;
                _osszKoltseg = value;
                OnPropertyChanged(nameof(OsszKoltseg));
            }
        }

        public string HibaUzenet
        {
            get => _hibaUzenet;
            set
            {
                if (_hibaUzenet == value) return;
                _hibaUzenet = value;
                OnPropertyChanged(nameof(HibaUzenet));
            }
        }

        public MainViewModel()
        {
            AdatokBetoltese(Path.Combine(AppContext.BaseDirectory, "gyartas.txt"));
        }

        private void AdatokBetoltese(string utvonal)
        {
            try
            {
                var sorok = File.ReadAllLines(utvonal, Encoding.UTF8);

                // Az első sor fejléc, kihagyjuk.
                foreach (var sor in sorok.Skip(1))
                {
                    var m = sor.Split(';');
                    Tetelek.Add(new GyartasiTetel
                    {
                        Rajzszam = m[0].Trim(),
                        Tetelszam = m[1].Trim(),
                        Darabszam = int.Parse(m[2].Trim(), CultureInfo.InvariantCulture),
                        Koltseg = decimal.Parse(m[3].Trim(), CultureInfo.InvariantCulture),
                        GyartasiIdo = double.Parse(m[4].Trim(), CultureInfo.InvariantCulture),
                        Megnevezes = m[5].Trim()
                    });
                }

                foreach (var rz in Tetelek.Select(t => t.Rajzszam).Distinct().OrderBy(r => r))
                    Rajzszamok.Add(rz);

                KivalasztottRajzszam = Rajzszamok.FirstOrDefault();
            }
            catch (Exception ex)
            {
                HibaUzenet = $"Hiba az adatok beolvasásakor: {ex.Message}";
            }
        }

        private void OsszKoltsegFrissites()
        {
            OsszKoltseg = Tetelek
                .Where(t => t.Rajzszam == KivalasztottRajzszam)
                .Sum(t => t.Koltseg);
        }
    }
}
