# CaesarCipher-CSharp-WPF (v1.2)

Bu proje, C# ve WPF (Windows Presentation Foundation) mimarisi ile geliştirilmiş, modern ve kullanıcı dostu bir arayüze sahip **Sezar Şifreleme** aracıdır. v1.2 sürümüyle birlikte, algoritma harf kaydırma limitleri için optimize edilmiş ve operasyon geçmişi paneli geliştirilmiştir.

## 📸 Uygulama Ekran Görüntüsü

![Caesar Cipher v1.2 Arayüzü](images/app-preview.png)
![Caesar Cipher v1.2 Arayüzü](images/app-preview-2.png)
![Caesar Cipher v1.2 Arayüzü](images/app-preview-3.png)


## ✨ Özellikler

* **v1.1 - Gelişmiş Karakter Desteği:** Algoritma artık sadece `A-Z` ve `a-z` aralığındaki Latin harflerini işler. Türkçe karakterler (`ğ, ş, ç, ö, ü, ı`), sayılar ve özel semboller şifreleme sırasında korunur ve olduğu gibi bırakılır.
* **Modern UI/UX:** Yuvarlatılmış hatlara sahip, temiz ve anlaşılır WPF arayüzü.
* **Çift Yönlü İşlem:** Hem şifreleme (Encryption) hem de şifre çözme (Decryption) desteği.
* **Gelişmiş Operasyon Geçmişi (v1.2):** Yapılan tüm işlemlerin zaman damgası ve kullanılan anahtar değeriyle birlikte `[Zaman] [Shift] Giriş -> Çıkış` formatında takip edilebileceği minimalist log paneli.
* **Anahtar Normalizasyonu (Hata Toleransı):** Kullanıcı sınırların dışında veya negatif bir sayı girdiğinde, uygulama çökmek veya hata fırlatmak yerine `Math.Abs(shift) % 26` formülünü çalıştırır. Negatif değerlerin eksi işareti göz ardı edilerek doğrudan mutlak değeri üzerinden alfabeye göre yön tayini yapılır (Örneğin: `-98` girdisi otomatik olarak `20` anahtarına normalize edilir). Sayısal olmayan girişlerde ise kullanıcıyı uyarı penceresiyle bilgilendirir.

* 
## 🛠️ Teknik Detaylar

* **Dil:** C# (.NET)
* **Arayüz:** WPF (XAML)
* **Algoritma:** Caesar Cipher (Mod 26)
* **Versiyon Kontrol:** Git / GitHub

## 🚀 Kurulum ve Çalıştırma

1.  Bu depoyu bilgisayarınıza klonlayın:
    ```bash
    git clone [https://github.com/dalyusufcan-sketch/CaesarCipher-WPF-CS.git](https://github.com/dalyusufcan-sketch/CaesarCipher-WPF-CS.git)
    ```
2.  Visual Studio'yu açın ve `.slnx` (veya `.csproj`) dosyasını yükleyin.
3.  Projeyi `Build` edin ve çalıştırın.

## 📖 Kullanım

1.  **Shift Key:** 1 ile 25 arasında bir sayısal değer girin.
2.  **Input:** Şifrelemek veya çözmek istediğiniz metni sol taraftaki kutuya yazın.
3.  **Encrypt / Decrypt:** İlgili butona basarak işlemi gerçekleştirin.
4.  **History:** Yapılan işlemler otomatik olarak alt paneldeki tarihçeye kaydedilecektir.

## 📄 Lisans

Bu proje **MIT Lisansı** altında lisanslanmıştır. Daha fazla bilgi için `LICENSE` dosyasına göz atabilirsiniz.

---
**Geliştirici:** [Yusuf Can DAL](https://github.com/dalyusufcan-sketch)
