using System.Globalization;

namespace Odev2_BetulYigit.Pages;

public partial class KrediHesaplamaPage : ContentPage
{
    public KrediHesaplamaPage()
    {
        InitializeComponent();
        pckKrediTuru.SelectedIndex = 0; // Varsayılan olarak İhtiyaç Kredisi seçili gelsin
    }

    // Slider değiştikçe vade etiketini tam sayı olarak günceller
    private void SldVade_ValueChanged(object sender, ValueChangedEventArgs e)
    {
        int vade = (int)Math.Round(e.NewValue);
        lblVade.Text = $"{vade} Ay";
    }

    private async void BtnHesapla_Clicked(object sender, EventArgs e)
    {
        // 1. Validasyon: Kredi türü seçilmiş mi?
        if (pckKrediTuru.SelectedIndex == -1 || pckKrediTuru.SelectedItem == null)
        {
            await DisplayAlert("Uyarı", "Lütfen bir kredi türü seçiniz.", "Tamam");
            return;
        }

        // 2. Validasyon: Boş alan kontrolü
        if (string.IsNullOrWhiteSpace(entTutar.Text) || string.IsNullOrWhiteSpace(entFaiz.Text))
        {
            await DisplayAlert("Hata", "Kredi tutarı ve faiz oranı boş bırakılamaz.", "Tamam");
            return;
        }

        // Virgül veya nokta girişlerini sorunsuz okumak için kültür dönüşümü
        string tutarMetin = entTutar.Text.Replace(',', '.');
        string faizMetin = entFaiz.Text.Replace(',', '.');

        // 3. Validasyon: Sayısal değer ve pozitiflik kontrolü
        if (!double.TryParse(tutarMetin, NumberStyles.Any, CultureInfo.InvariantCulture, out double tutar) || tutar <= 0)
        {
            await DisplayAlert("Hata", "Lütfen geçerli ve sıfırdan büyük bir kredi tutarı giriniz.", "Tamam");
            return;
        }

        if (!double.TryParse(faizMetin, NumberStyles.Any, CultureInfo.InvariantCulture, out double oran) || oran <= 0)
        {
            await DisplayAlert("Hata", "Lütfen geçerli ve sıfırdan büyük bir faiz oranı giriniz.", "Tamam");
            return;
        }

        int vade = (int)Math.Round(sldVade.Value);

        // Kredi türüne göre KKDF ve BSMV vergi oranlarını belirle
        double kkdf = 0;
        double bsmv = 0;

        switch (pckKrediTuru.SelectedItem.ToString())
        {
            case "İhtiyaç Kredisi":
                kkdf = 0.15; // %15
                bsmv = 0.10; // %10
                break;
            case "Konut Kredisi":
                kkdf = 0.0;  // %0
                bsmv = 0.0;  // %0
                break;
            case "Taşıt Kredisi":
                kkdf = 0.15; // %15
                bsmv = 0.05; // %5
                break;
            case "Ticari Kredisi":
                kkdf = 0.0;  // %0
                bsmv = 0.05; // %5
                break;
        }

        // Brüt faiz ve taksit hesaplama formülü
        double brutFaiz = (oran + (oran * bsmv) + (oran * kkdf)) / 100.0;
        double ustCarpan = Math.Pow(1 + brutFaiz, vade);
        double aylikTaksit = ((ustCarpan * brutFaiz) / (ustCarpan - 1)) * tutar;
        double toplamOdeme = aylikTaksit * vade;
        double toplamFaiz = toplamOdeme - tutar;

        // Sonuçları ekranda göster
        lblAylikTaksit.Text = $"Aylık Taksit: {aylikTaksit:N2} ₺";
        lblToplamOdeme.Text = $"Toplam Ödeme: {toplamOdeme:N2} ₺";
        lblToplamFaiz.Text = $"Toplam Faiz: {toplamFaiz:N2} ₺";
        brdSonuc.IsVisible = true;
    }
}