namespace Odev2Proje;

public partial class BmiPage : ContentPage
{
    public BmiPage()
    {
        InitializeComponent();
        HesaplaVki();
    }

    private void OnSliderValueChanged(object sender, ValueChangedEventArgs e)
    {
        lblKilo.Text = $"{sliderKilo.Value:F1}";
        lblBoy.Text = $"{sliderBoy.Value:F1}";
        HesaplaVki();
    }

    private void HesaplaVki()
    {
        double kilo = sliderKilo.Value;
        double boyM = sliderBoy.Value / 100;

        if (boyM > 0)
        {
            double vki = kilo / (boyM * boyM);
            lblSonucVki.Text = $"VKÝ: {vki:F2}";

            string durum = "";
            Color durumRenk = Colors.White;

            if (vki < 18.5) { durum = "Zayýf"; durumRenk = Colors.LightBlue; }
            else if (vki < 25) { durum = "Normal Kilolu"; durumRenk = Colors.Green; }
            else if (vki < 30) { durum = "Fazla Kilolu"; durumRenk = Colors.Yellow; }
            else if (vki < 35) { durum = "1. Derece Obez"; durumRenk = Colors.Orange; }
            else { durum = "Morbid Obez"; durumRenk = Colors.Red; }

            lblDurum.Text = durum;
            lblDurum.TextColor = durumRenk;
        }
    }
}