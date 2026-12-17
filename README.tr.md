**Diller:** [Русский](README.md) · [English](README.en.md) · [Español](README.es.md) · [Português (BR)](README.pt-BR.md) · [Français](README.fr.md) · [Deutsch](README.de.md) · [Italiano](README.it.md) · **Türkçe** · [简体中文](README.zh-CN.md) · [日本語](README.ja.md)

# Hvosty

Yarıda bırakılan işleri hatırlatan bir Windows arka plan uygulaması: indirilen ama hiç açılmayan dosyalar. İndirilenler klasörünü sessizce izler ve günde bir kez (varsayılan 18:00) gözden geçirme listesi gösterir. Her dosya için:

- **Aç** — dosyayı başlat ve listeden çıkar;
- **Çöpe** — geri dönüşüm kutusuna gönder (geri alınabilir, onaysız);
- **Yarın** — sonraki gözden geçirmeye ertele;
- **Yok say** — bu dosyayı bir daha hatırlatma.

İlke: gerçek bir bekleyeni kaçırmak, yanlış bir şey göstermekten iyidir.
Tüm veriler bu bilgisayarda kalır (`%LOCALAPPDATA%\Hvosty`), hiçbir şey dışarı gönderilmez.
Arayüz 10 dilde sunulur ve Windows dilini otomatik olarak izler.

## Bir bekleyen nasıl algılanır

- dosya 24 saatten uzun süre önce indirildi ve boyutu o zamandan beri değişmedi;
- indirildikten sonra hiç açılmadı ya da değiştirilmedi (NTFS LastAccess);
- bekleyen sayılmaz: yarım indirmeler (`.crdownload`, `.part`, `Unconfirmed *`), boş dosyalar,
  kısayollar, gizli ve sistem dosyaları, OneDrive bulut yer tutucuları;
- birim erişim zamanlarını güncellemiyorsa — uygulama tahmin etmez, hiçbir şey göstermez.

## Derleme

.NET 10 SDK gerekir.

```
dotnet test
dotnet publish src/Hvosty/Hvosty.csproj -c Release -o publish
```

Hazır dosya: `publish/Hvosty.exe` (tek dosya, kurulum yok) — ya da
[releases sayfasından](https://github.com/freet371/hvosty/releases) indirin (v0.2.0 ve üzeri).

## Çalıştırma

```
Hvosty.exe                    — arka planda çalışır, tepsi simgesi
Hvosty.exe --review           — gözden geçirmeyi hemen göster
Hvosty.exe --settings <yol>   — başka bir ayar dosyası kullan
```

Ayarlar: `%LOCALAPPDATA%\Hvosty\settings.json` (gözden geçirme saati, yaş eşikleri).
Otomatik başlatma, tepsi simgesi menüsündeki onay kutusudur.
Arayüz dili: varsayılan `"Language": "auto"` (Windows dilini izler);
şu şekilde ayarlanabilir: ru, en, es, pt-BR, fr, de, it, tr, zh-CN, ja.
Dil, tepsi simgesi menüsünden → **Dil** olarak değiştirilebilir (anında aktif, yeniden başlatma gerekmez).

## Test klasöründe E2E denetimi

```
powershell -ExecutionPolicy Bypass -File scripts/test-e2e.ps1
```

Betik, `--settings` ile hazır komutu, izole durum klasörünü
(`%LOCALAPPDATA%\Hvosty-test`) ve beklenen listeyi yazdırır.
