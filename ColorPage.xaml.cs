namespace Odev2Proje;

public partial class ColorPage : ContentPage
{
    public ColorPage()
    {
        InitializeComponent();
    }

    private void OnColorChanged(object sender, ValueChangedEventArgs e)
    {
        UpdateColor();
    }

    private void UpdateColor()
    {
        int r = (int)sliderRed.Value;
        int g = (int)sliderGreen.Value;
        int b = (int)sliderBlue.Value;

        Color color = Color.FromRgb(r, g, b);
        this.BackgroundColor = color;
        lblHex.Text = color.ToHex();
    }

    private async void OnCopyClicked(object sender, EventArgs e)
    {
        await Clipboard.SetTextAsync(lblHex.Text);
        await DisplayAlert("Kopyalandý", $"{lblHex.Text} panoya alýndý.", "Tamam");
    }

    private void OnRandomClicked(object sender, EventArgs e)
    {
        Random rnd = new Random();
        sliderRed.Value = rnd.Next(0, 256);
        sliderGreen.Value = rnd.Next(0, 256);
        sliderBlue.Value = rnd.Next(0, 256);
    }
}