Sistem, bir optik mağazasının düzenli yedeklenmesi ve stok durumunun OneDrive aracılığı ile her yerden erişilebilmesi için geliştirilmiştir.

-Klasör Yedekleme:
Klasör yolu olarak belirtilen string değişkenine bakılır ve içindeki tüm klasörler ve dosyalar yedeklenir. Bu yedek her saat başında yapılır.
Sistem, saat başında başlatılmasa da ilk yedekleme için saat başı bekler; sonrasında her saat başında tekrar işlemler başlatılır.

-Excel Kontrolü:
Yedeğin alınabilmesi için Excel dosyalarının kapalı olması gerekir. Eğer Excel açıksa, örneğin Esenyurt mağazası için "Esenyurt’taki Excel açık
olduğundan yedek alınamadı." şeklinde log kaydedilir ve mail gönderilir. Farklı mağazalarda isimlendirme logları karşılaştırmayı kolaylaştırır.

-Hash Kontrolü:
Belirlenen klasördeki tüm dosyaların içeriği SHA256 algoritması ile taranır ve her dosyanın hash’i oluşturulur. Bu hash’ler birleştirilerek tek
bir klasör hash’i elde edilir. Önceki hash ile karşılaştırılır:
 - Değişiklik yoksa yedekleme atlanır.
 - Değişiklik varsa yedekleme gerçekleştirilir.
Bu yöntem gereksiz yedeklemeleri önler ve sistemin verimli çalışmasını sağlar.

-Klasör ve Dosya Oluşturma:
İlk çalıştırmada eksik olan klasör ve dosyalar oluşturulur, sistem kullanıma hazır hale gelir.

-Yedek Klasör İsimlendirmesi:
Oluşturulan yedek klasörleri yıl-ay-gün_saat-dakika-saniye formatında isimlendirilir. Bu sayede yedekler karışmaz ve en güncel yedek hızlıca
bulunabilir.

-Mail Sistemi:
SMTP aracılığıyla mail gönderimi yapılır. Servis başlatıldığında, durdurulduğunda veya Excel açık olduğunda yedek alınamadığında otomatik mail 
atılır.
