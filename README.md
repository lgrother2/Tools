# Monitör Parlaklık

Windows için monitör parlaklığını ayarlama aracı. Arayüz Türkçe ve İngilizce dillerini destekler; seçilen dil tercihi sonraki açılışlar için kaydedilir.

## Özellikler

- Bağlı fiziksel monitörleri algılar ve adlarını listeler.
- Parlaklığı kaydırıcı veya hızlı seviye düğmeleriyle anında ayarlar.
- Ekranı karartma ve parlaklığı geri yükleme düğmesi içerir.
- DDC/CI destekli monitörlerde Windows Monitor Configuration API'sini kullanır.

Harici monitörlerde parlaklık kontrolü için monitör menüsünden DDC/CI özelliğini açmanız gerekebilir. Parlaklık kontrolü sunmayan ekranlarda ayarlama yapılamaz.

## Çalıştırma

`dist/Monitor-Parlaklik.exe` dosyasını açın. Kaynak kodu `BrightnessApp.cs` dosyasındadır.

## Dil

Uygulama sistem dilini ilk açılışta algılar. Sağ üstteki **EN/TR** düğmesiyle dili değiştirebilirsiniz; tercih Windows kullanıcı ayarlarında saklanır.