namespace Odev2_BetulYigit.Pages;

public partial class VkiHesaplamaPage : ContentPage
{
    public VkiHesaplamaPage()
    {
        InitializeComponent();
        HesaplaVki(); // Sayfa açıldığında varsayılan değerlerle ilk hesaplamayı yap
    }

    // Hem Kilo hem Boy slider'ı bu olaya bağlıdır; değer değiştikçe anlık çalışır
    private void VkiDegerDegisti(object sender, ValueChangedEventArgs e)
    {
        HesaplaVki();
    }

    private void HesaplaVki()
    {
        double kilo = Math.Round(sldKilo.Value, 1);
        double boyCm = Math.Round(sldBoy.Value, 0);

        // Etiketleri güncelle
        lblKilo.Text = $"{kilo:F1} kg";
        lblBoy.Text = $"{boyCm:F0} cm";

        // Sıfıra bölünme hatasına karşı güvenlik kontrolü
        if (boyCm <= 0) return;

        // cm -> metre dönüşümü ve VKİ formülü
        double boyMetre = boyCm / 100.0;
        double vki = kilo / (boyMetre * boyMetre);

        lblVkiDeger.Text = $"{vki:F2}";

        // Ödevdeki aralıklara göre durum ve renk belirleme
        string durum;
        Color durumRengi;

        if (vki < 16)
        {
            durum = "İleri Düzeyde Zayıf";
            durumRengi = Colors.OrangeRed;
        }
        else if (vki < 17)
        {
            durum = "Orta Düzeyde Zayıf";
            durumRengi = Colors.Orange;
        }
        else if (vki < 18.5)
        {
            durum = "Hafif Düzeyde Zayıf";
            durumRengi = Colors.Goldenrod;
        }
        else if (vki < 25)
        {
            durum = "Normal Kilolu";
            durumRengi = Colors.Green;
        }
        else if (vki < 30)
        {
            durum = "Hafif Şişman / Fazla Kilolu";
            durumRengi = Colors.DarkOrange;
        }
        else if (vki < 35)
        {
            durum = "1. Derecede Obez";
            durumRengi = Colors.OrangeRed;
        }
        else if (vki < 40)
        {
            durum = "2. Derecede Obez";
            durumRengi = Colors.Red;
        }
        else
        {
            durum = "3. Derecede Obez / Morbid Obez";
            durumRengi = Colors.DarkRed;
        }

        lblVkiDurum.Text = durum;
        lblVkiDurum.TextColor = durumRengi;
    }
}