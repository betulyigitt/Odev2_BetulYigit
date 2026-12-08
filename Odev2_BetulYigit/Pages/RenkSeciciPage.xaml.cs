namespace Odev2_BetulYigit.Pages;

public partial class RenkSeciciPage : ContentPage
{
    private readonly Random _random = new Random();

    public RenkSeciciPage()
    {
        InitializeComponent();
        RengiGuncelle();
    }

    private void RenkDegisti(object sender, ValueChangedEventArgs e)
    {
        RengiGuncelle();
    }

    private void RengiGuncelle()
    {
        int r = (int)Math.Round(sldRed.Value);
        int g = (int)Math.Round(sldGreen.Value);
        int b = (int)Math.Round(sldBlue.Value);

        // Slider yanındaki sayısal değerleri güncelle
        lblRed.Text = r.ToString();
        lblGreen.Text = g.ToString();
        lblBlue.Text = b.ToString();

        // #RRGGBB formatında hex kodunu oluştur
        string hexKod = $"#{r:X2}{g:X2}{b:X2}";
        lblHexKod.Text = hexKod;

        // Sayfa arka planını dinamik olarak değiştir
        this.BackgroundColor = Color.FromRgb(r, g, b);
    }

    // Panoya kopyalama işlemi
    private async void BtnKopyala_Clicked(object sender, EventArgs e)
    {
        string renkKodu = lblHexKod.Text;
        await Clipboard.SetTextAsync(renkKodu);
        await DisplayAlert("Kopyalandı", $"{renkKodu}", "OK");
    }

    // Slider'lara 0-255 arası rastgele değer atama
    private void BtnRastgele_Clicked(object sender, EventArgs e)
    {
        sldRed.Value = _random.Next(0, 256);
        sldGreen.Value = _random.Next(0, 256);
        sldBlue.Value = _random.Next(0, 256);
    }
}