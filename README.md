Projenin en temel hedefi, Açık/Kapalı Prensibi'ne (Açık/Kapalı Prensibi - OCP) tam uyum sağlanır. Sistem, yeni kayıtlar gibi yeni kayıtlar açık , ancak bu değişiklik yapmak için mevcut kodun değiştirilmesine açık olmalıdır. Bu, Plug-in mimarisi ile sağlanmıştır.
Mimarinin Çalışma Mantığı:
Sözleşme ( IPricingRuleArayüzü): UstaPlatform.Abstractions projesinde yer alan IPricingRulesistemi, sistemlerin eklenecek tüm fiyatlarından uygulanması gereken standart bir liste kayıtlıdır. Her Hesaplaparametrenin bir yöntemiyle çalışmak.
Bağımsız Kural Modülleri ( .dll): HaftasonuEkUcretiKurali gibi onun bir rejiminin kuralı, ana projeden tamamen bağımsız olan UstaPlatform.PricingRulesgibi ayrı projelerde geliştirilir. Bu projeler ortaya çıktığında ortaya çıkan bir .dlldosya ortaya çıkar.
Dinamik Yükleyici ( PricingEngine): UstaPlatform.Infrastructure katmanlarındaki PricingEnginesınıfı, bu mimarinin beynidir. Çalışma prensipleri şu şekildedir:
Uygulama başladığında, PricingEnginebelirtilen Pluginsklasörü tarar.
C#'ın Reflection kütüphanesini kullanarak klasördeki tüm .dllişlemleri belleğe yükler.
Onun yükünün yüklendiği .dlltemel sınıfları tek inceler ve IPricingRuleiçeriklerini uygulayan sınıfları bulur.
Oluşturulan her kural sınıfından bir nesne oluşturur ( Activator.CreateInstance) ve kendi içinde yürütülecek kurallar listeleri içerir.
Sonuç: Fiyat programlaması kuralları, PricingEnginebu listedeki tüm kuralları çalıştırır. Bu sayede sistemin yeni bir fiyat rejimini değiştirmek için tek yapılması gereken, yeni kuralların içerdiği .dllbölümlerin Pluginsayrılması sağlanır. Ana uygulama kodu ( UstaPlatform.Appve UstaPlatform.Infrastructure) bu yeni kuralın devamlılığının farkında bile olmaz ve yeniden derlenmesine gerek kalmaz. Bu yapı, en temel yapıya sahip olan ve genişletilebilirliği tam olarak karşılar.
