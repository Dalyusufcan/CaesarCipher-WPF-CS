# CaesarCipher-CSharp-WPF (v1.1)

Bu proje, C# ve WPF (Windows Presentation Foundation) ile geliştirilmiş, modern ve kullanıcı dostu bir arayüze sahip **Sezar Şifreleme** aracıdır. v1.1 sürümüyle birlikte, algoritma sadece İngiliz alfabesindeki harfleri işleyecek şekilde optimize edilmiştir.

## 📸 Uygulama Ekran Görüntüsü

![Caesar Cipher v1.1 Arayüzü](images/app-preview.png)

## ✨ Özellikler

* **v1.1 - Gelişmiş Karakter Desteği:** Algoritma artık sadece `A-Z` ve `a-z` aralığındaki Latin harflerini işler. Türkçe karakterler (`ğ, ş, ç, ö, ü, ı`), sayılar ve özel semboller şifreleme sırasında korunur ve olduğu gibi bırakılır.
* **Modern UI/UX:** Yuvarlatılmış hatlara sahip, temiz ve anlaşılır WPF arayüzü.
* **Çift Yönlü İşlem:** Hem şifreleme (Encryption) hem de şifre çözme (Decryption) desteği.
* **Operasyon Geçmişi:** Yapılan tüm işlemlerin zaman damgasıyla birlikte takip edilebileceği "Encryption History" ve "Decryption History" listeleri.
* **Hata Yönetimi:** Geçersiz kaydırma (shift) anahtarı girişlerine karşı kullanıcı uyarı sistemi.

## 🛠️ Teknik Detaylar

* **Dil:** C# (.NET)
* **Arayüz:** WPF (XAML)
* **Algoritma:** Caesar Cipher (Mod 26)
* **Versiyon Kontrol:** Git / GitHub

## 🚀 Kurulum ve Çalıştırma

1.  Bu depoyu bilgisayarınıza klonlayın:
    ```bash
    git clone [https://github.com/dalyusufcan-sketch/CaesarCipher-CSharp-WPF.git](https://github.com/dalyusufcan-sketch/CaesarCipher-CSharp-WPF.git)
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
