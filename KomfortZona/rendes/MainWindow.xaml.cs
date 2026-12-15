using System.Windows;
using System.Windows.Controls;

namespace KomfortZona;

public partial class MainWindow : Window
{
    // 0: indulás, 1: első (sikertelen) próbálkozás,
    // 2-4: három sikeres tanulási lépés.
    private int lepes = 0;

    public MainWindow()
    {
        InitializeComponent();
    }

    private void KihivasGomb_Click(object sender, RoutedEventArgs e)
    {
        lepes++;
        MaradokGomb.IsEnabled = false;

        switch (lepes)
        {
            case 1:
                Uzenet.Text = "Hoppá! Ez most nem sikerült. Próbáljuk újra?";
                FeladatSzoveg.Text = "A hibázás a tanulás természetes része.";
                KihivasGomb.Content = "Újra megpróbálom";
                break;

            case 2:
                Canvas.SetLeft(Figura, 395);
                Uzenet.Text = "Sikerült! Kiléptél a komfortzónádból.";
                FeladatSzoveg.Text = "Az ismeretlenből most tapasztalat lett.";
                KihivasGomb.Content = "Tanulok még valamit";
                break;

            case 3:
                // A kör középpontja maradjon (350,185).
                KomfortKor.Width = 250;
                KomfortKor.Height = 250;
                Canvas.SetLeft(KomfortKor, 225);
                Canvas.SetTop(KomfortKor, 60);
                Uzenet.Text = "Amit megtanultál, az már ismerősebb!";
                FeladatSzoveg.Text = "A komfortzónád növekedett.";
                KihivasGomb.Content = "Jöhet az utolsó kihívás";
                break;

            case 4:
                Canvas.SetLeft(Figura, 460);
                Uzenet.Text = "Újabb lépés! Már többre vagy képes, mint az elején.";
                FeladatSzoveg.Text = "A fejlődés apró, vállalható lépésekből áll.";
                KihivasGomb.IsEnabled = false;
                MeglepetesGomb.Visibility = Visibility.Visible;
                break;
        }
    }

    private void MaradokGomb_Click(object sender, RoutedEventArgs e)
    {
        Uzenet.Text = "Itt biztonságos. De most nem tanultunk újat.";
        FeladatSzoveg.Text = "Bármikor dönthetsz úgy, hogy mégis megpróbálod.";
    }

    private void MeglepetesGomb_Click(object sender, RoutedEventArgs e)
    {
        MeglepetesPanel.Visibility = Visibility.Visible;
    }

    private void UjrakezdesGomb_Click(object sender, RoutedEventArgs e)
    {
        lepes = 0;
        Canvas.SetLeft(Figura, 328);
        KomfortKor.Width = 150;
        KomfortKor.Height = 150;
        Canvas.SetLeft(KomfortKor, 275);
        Canvas.SetTop(KomfortKor, 110);
        FeladatSzoveg.Text = "A figura biztonságban van. Vajon elindul?";
        Uzenet.Text = "A tanulás egy döntéssel kezdődik.";
        KihivasGomb.Content = "Vállalok egy kihívást";
        KihivasGomb.IsEnabled = true;
        MaradokGomb.IsEnabled = true;
        MeglepetesGomb.Visibility = Visibility.Collapsed;
        MeglepetesPanel.Visibility = Visibility.Collapsed;
    }
}
