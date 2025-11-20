namespace Odev2Proje;

public partial class CreditPage : ContentPage
{
    public CreditPage()
    {
        InitializeComponent();
    }

    private void OnHesaplaClicked(object sender, EventArgs e)
    {
        if (pickerKrediTuru.SelectedIndex == -1 || string.IsNullOrEmpty(entryTutar.Text) || string.IsNullOrEmpty(entryFaiz.Text))
        {
            DisplayAlert("Hata", "Lütfen tüm alanlarý doldurunuz.", "Tamam");
            return;
        }

        try
        {
            double anapara = Convert.ToDouble(entryTutar.Text);
            double faizOrani = Convert.ToDouble(entryFaiz.Text) / 100;
            int vade = (int)sliderVade.Value;
            string krediTuru = pickerKrediTuru.SelectedItem.ToString();

            double kkdf = 0;
            double bsmv = 0;

            if (krediTuru == "Ýhtiyaç Kredisi") { kkdf = 0.15; bsmv = 0.10; }
            else if (krediTuru == "Taþýt Kredisi") { kkdf = 0.15; bsmv = 0.05; }
            else if (krediTuru == "Ticari Kredi") { kkdf = 0; bsmv = 0.05; }

            double brutFaiz = faizOrani * (1 + kkdf + bsmv);
            double taksit = anapara * (brutFaiz * Math.Pow(1 + brutFaiz, vade)) / (Math.Pow(1 + brutFaiz, vade) - 1);

            lblAylikTaksit.Text = $"Aylýk Taksit: {taksit:C2}";
            lblToplamOdeme.Text = $"Toplam Ödeme: {(taksit * vade):C2}";
            lblToplamFaiz.Text = $"Toplam Faiz: {(taksit * vade - anapara):C2}";
        }
        catch (Exception)
        {
            DisplayAlert("Hata", "Lütfen geçerli sayýlar giriniz.", "Tamam");
        }
    }
}