# Sınırlı otomatik tavan silahı

Özellik `Assets/Scenes/SampleScene.unity` içine bağlandı. Unity editörü çalıştırılmadı.

## Dosyalar ve sorumluluklar

- `Assets/Scripts/Weapons/WeaponTargeting.cs`: EnemyMover'ın mevcut kayıt listesinden ilk uygun en yakın enemy'yi seçer; geçerli hedefi korur. Mesafe, açı, aktiflik, sağlık ve pool kullanım kimliğini doğrular. Ölüm aboneliğini kilit bırakılırken ve component kapanırken temizler. Seçili WeaponMount üzerinde menzil/açı Gizmos'u çizer.
- `Assets/Scripts/Weapons/TurretAim.cs`: Sadece ayrı pivotun yerel Y açısını derece/sn × deltaTime ile değiştirir. Enemy'nin gerçek Rigidbody hızı ve mermi hızıyla hesaplanan önleme noktasına döner. Hedef yokken sıfıra döner. Hizalanma ölçümü ateşi engellemez.
- `Assets/Scripts/Weapons/ProjectileIntercept.cs`: Sabit hızla giden mermi ile hareketli hedefin en erken buluşma noktasını hesaplayan durumsuz matematik yardımcısıdır. Mermi ömrü içinde çözüm bulunamazsa mevcut hedef konumu kullanılır. Inspector'a component olarak eklenmez; ek referans istemez.
- `Assets/Scripts/Weapons/AutoWeapon.cs`: Aynı WeaponData, FirePoint ve ProjectilePool referanslarını korur. LateUpdate içinde hedefleme → dönüş → atış sırasını yürütür. `1 / FireRate` zamanlayıcısı hedef veya hizalanmadan bağımsız çalışır: hedef yokken ve kule dönerken de ateş edilir. Playing dışında sayaç sıfırlanır. Sürenin kesirli kalanı korunur; uzun kareden sonra toplu atış yapılmaz. Mermi her zaman FirePoint'in gerçek konumundan ve o anki yönünde çıkar.
- `Assets/Scripts/Weapons/WeaponData.cs`: Sabit hedefleme/dönüş ayarlarının tek kaynağıdır. Güncel hedef, dönüş açısı ve sayaçlar component'lerde tutulur.
- `Assets/Scripts/Vehicles/Enemy/PooledEnemy.cs`: Can ve Rigidbody referanslarını önbellekte sunar. PrepareEnemy ve OnDisable sırasında kullanım kimliğini değiştirir; pasifleşen enemy mevcut listeden çıkarılır. Bu sayede aynı karede pool'a dönüp yeniden alınan nesne eski kilidi sürdüremez.
- `Assets/Scripts/Vehicles/Enemy/EnemyMover.cs`: Var olan tek listeyi PooledEnemy referanslarıyla tutar ve salt okunur erişim sunar. Kayıt sırasında ilk hareket hızı, mevcut çıkış sınırı ve çarpışma fiziği korunur. Yeni sahne tarayıcısı veya ikinci enemy kayıt sistemi yoktur.
- `Assets/Data/Weapons/BasicTopGunData.asset`: Hedefleme alanları açıkça kaydedilmiştir. Son kullanıcı ayarları olan hasar 30, FireRate 2.5, mermi hızı 100 ve ömür 5 bu düzeltmede değiştirilmedi.
- `Assets/Scenes/SampleScene.unity`: İki yeni component ve ayrı TurretPivot eklendi; mevcut namlu/FirePoint bağlantıları korundu.
- Yeni scriptler için `.meta` dosyaları eklendi. Mevcut `.meta` ve GUID'ler değiştirilmedi.

Projectile, ProjectilePool, PooledProjectile, VehicleHealth ve GameManager kodları değiştirilmedi. Mermi yalnızca Initialize sırasında kendi forward yönünden Rigidbody hızını alır. Sahnedeki ProjectilePool ayrı bir kök nesne olduğu için sonraki kule dönüşleri uçuş halindeki mermilere aktarılmaz. Mevcut hasar, sahibine çarpmama, ömür ve yeniden kullanım akışı korunur.

## Inspector kurulumu — SampleScene'de uygulanmış durum

```text
Car                                  [VehicleHealth ve mevcut component'ler]
└── WeaponMount                      [AutoWeapon, WeaponTargeting, TurretAim]
    └── TurretPivot                  [yalnızca Transform]
        ├── WeaponBody
        └── Barrel
            └── FirePoint

ProjectilePool                       [ayrı sahne kökü]
EnemyPool                            [mevcut EnemyCar prefab referansı]
```

1. `Car/WeaponMount` objesini seç. AutoWeapon, WeaponTargeting ve TurretAim aynı sabit objede bulunmalı. WeaponMount araçla hareket eder; kendi dönüşü hedefe göre değiştirilmez. İleri yönü aracın ileri yönüyle aynı olmalı.
2. AutoWeapon üzerindeki **Data**: `BasicTopGunData`; **Fire Point**: `TurretPivot/Barrel/FirePoint`; **Projectile Pool**: kökteki `ProjectilePool`. Mevcut Projectile Prefab referansı da korunmuştur; üretimi pool yapar.
3. TurretAim üzerindeki **Turret Pivot**: WeaponMount'un doğrudan çocuğu `TurretPivot`. Sahnedeki yerel position/rotation `(0,0,0)`, scale `(1,1,1)`. Pivotun yerel X/Z konumu sıfır olmalıdır. Yükseklik gerekiyorsa Y değişebilir. Pivot araç gövdesini veya havuzu içermemeli.
4. WeaponTargeting için elle atanacak ek referans yoktur. Sabit taban kendi Transform'udur; Data ve sahibi AutoWeapon tarafından başlangıçta verilir.
5. Barrel ve FirePoint'in +Z yönü namlunun baktığı yöndür. Namluya pitch/roll eklemeyin. Mevcut görsellerin yerel konum/dönüş/ölçekleri korunmuştur. WeaponMount/Car için mevcut eşit XYZ ölçeği korunmalıdır; eşit olmayan ölçek dönen çocuk görselleri deforme edebilir.
6. Project penceresinde `BasicTopGunData` asset'ini seçerek aşağıdaki ortak ayarları değiştir. Hedefleme ve dönüş için ikinci açı ayarı yoktur.
7. EnemyPool mevcut `EnemyCar` prefab'ını kullanmaya devam eder; prefab üzerinde yeni component/referans ataması gerekmez. Hedefler mevcut EnemyPool/EnemySpawner akışından gelmelidir. Kullanılmayan, VehicleHealth/PooledEnemy taşımayan `Enemy.prefab` hedef değildir.

| Inspector alanı | Başlangıç | Anlamı |
|---|---:|---|
| Targeting Range | 80 | Sabit tabandan yatay dünya birimi cinsinden menzil |
| Max Yaw Angle | 30° | Her yöne maksimum sapma: toplam 60°; 0–90° arası ayarlanabilir |
| Target Search Interval | 0.1 sn | Hedef yokken yeniden arama aralığı |
| Turn Speed Degrees | 90°/sn | Hedefe ve ileri konuma dönüş hızı |
| Alignment Tolerance | 5° | Mevcut hizalanma ölçümü için korunur; sürekli ateşi etkilemez |

Menzil ve hedef seçim açısı **WeaponMount konumu → enemy VehicleHealth Transform konumu** üzerinden, tabanın yerel XZ düzleminde ölçülür. Transform ölçeği menzili çarpmaz. Collider köşeleri ayrı hedef noktaları olarak kullanılmaz. Önleme hesabı FirePoint konumundan yapılır; yüksekliğe nişan alınmaz. Kilit geçerliliği hedefin güncel konumuyla, kule yönü ise tahmini buluşma noktasıyla hesaplanır. İkisi de aynı maksimum dönüş açısına tabidir.

Önleme, düşmanın güncel hızıyla merminin uçuş süresini birlikte çözer. Örneğin enemy saniyede 25 birim ilerlerken merminin ulaşması yarım saniye sürüyorsa eski konuma atılan mermi yaklaşık 12.5 birim geride kalır. Kule artık düşmanın ilerleyeceği noktaya yönelir. Mermi araç hızını miras almadığı için hesapta atıcının hızı çıkarılmaz. Hesap her kare yenilenir; ateşlenen mermiye yönlendirme eklenmez. Hedefin atıştan sonra aniden hız/yön değiştirmesi, kulenin henüz dönüyor olması veya önleme noktasının ±30° dışında olması isabeti sınırlayabilir; açı sınırı korunur.

80 birim, sahnedeki 4 birim ölçekli player ve 6 birim ölçekli enemy'lere göre seçildi. Enemy hızı 25 birim/sn olduğundan sabit player için yaklaşık 3.2 saniyelik yaklaşma mesafesidir. Yan spawn noktaları merkezden 25 birim uzaktadır; 30° yarım açıyla yaklaşık 43.3 birim ileri mesafeye kadar yan hedefler koni içinde kalır. 90°/sn ile merkezden 30°'ye dönüş yaklaşık 0.33 saniyedir. Bu bir başlangıç ayarıdır, oynanış testinde menzil/hız ayarlanabilir.

## Gerçekleştirilen kontroller

Sürekli ateş/önleme düzeltmesinde tüm oyun scriptleri Unity'nin Roslyn derleyicisiyle yeniden derlendi; hata yok. `Tests/RunWeaponInterceptChecks.ps1`, gerçek ProjectileIntercept kodunu Unity editörünü açmadan çalıştırır. Sabit hedef, sağ/sol taraftan yaklaşma, yanal hareket, uzaklaşma, dönmüş dünya eksenleri, eşit hızlar, iki pozitif kökten en erken olanın seçimi, erişilemeyen hedef, mermi ömrü ve sıfır hız dahil **17 matematik kontrolü geçti**. Bunlar fizik veya PlayMode testi değildir. Inspector, sahne ve prefab bağlantısı değişikliği gerekmedi.

İlk kurulumda yapılan bağlantı kontrolleri:

- Unity 6000.3.10f1 kurulumunun Roslyn derleyicisi, netstandard ve UnityEngine referanslarıyla **Assets/Scripts altındaki tüm C# dosyaları** derlendi. Derleme hatası yok. Serialized alanların dışarıdan atanması ve mevcut kullanılmayan alanlar için uyarılar bulunur.
- Sahnenin bütün yerel fileID bağlantıları ve Transform parent/child tutarlılığı kontrol edildi.
- Mevcut 115 YAML nesnesi korundu. Bunlardan yalnızca WeaponMount component listesi/çocuk listesi ve Barrel/WeaponBody parent bağlantıları değişti; dört yeni YAML nesnesi eklendi.
- Barrel/WeaponBody yerel görsel transformları, FirePoint, AutoWeapon'ın eski referansları ve ProjectilePool'un bağımsız kök konumu doğrulandı.
- Mevcut 279 `.meta` dosyasının hash'i değişmedi; yeni iki script GUID'i benzersiz ve sahnedeki component'lere bağlı.
- Mevcut silah asset'indeki önceki değerlerin aynen korunduğu kontrol edildi.

Unity asset importu, PlayMode/EditMode testleri, fizik simülasyonu ve cihaz performans ölçümü **çalıştırılmadı**. Bağımsız C# derlemesi bu testlerin yerine geçmez. Geçici doğrulama çıktıları ve düzenleme öncesi dosyalar `Temp/WeaponTargetingValidation` altındadır; Unity Temp klasörünü temizleyebilir.

## Unity içinde doğrulama

SampleScene'i aç; derleme/import tamamlandığında Console'u kontrol et. WeaponMount seçiliyken Scene görünümünde Gizmos açık olsun. Tekrarlanabilir hedef konumları için Play Mode'da spawner'ı durdurabilir, havuzdan zaten çıkmış enemy Rigidbody hızlarını sıfırlayıp araçları taşıyabilirsin. Konumları dünya +Z yerine WeaponMount'un ileri/sağ eksenlerine göre düşün.

1. Hiç hedef yokken ve önde/sağda/ solda hedef varken dene: silah dönüyor olsa bile mevcut FireRate 2.5 için yaklaşık her 0.4 saniyede ateş etmeli. Hedef kazanma/kaybetme ve hizalanma atış saatini sıfırlamamalı.
2. Kilit yokken önde 20 ve 40 birimde iki enemy: 20 birimdeki seçilir. 40 birimdeki sonradan 10 birime taşınırsa mevcut kilit korunur.
3. Kilitli enemy'yi öldür, pool'a döndür, pasifleştir veya Destroy et: kilit bırakılır; varsa uygun en yakın hedef yeniden seçilir. Başka hedef yoksa kule aynı hızla sıfıra döner. Ateş bu sırada devam eder.
4. Aynı enemy'yi aynı karede pool'a geri verip tekrar al; daha yakın başka bir enemy bırak. Yeniden seçim en yakına yapılmalı, eski nesne kimliği kilidi taşımamalı. Pasif/ölü enemy ve Player seçilmemeli. Aynı enemy'ye ek collider koymak seçimi çoğaltmamalı.
5. Hedefi 80 birim dışına ve ±30° dışına çıkar; arama aralığını test için 2 saniyeye yükselt. Kilit geçersizleştiği karede eski hedefe nişan bırakılmalı; namlu ileri dönmeye başlamalı. Ateş kesilmemeli. Arkadaki hedef seçilmemeli.
6. Player'ı taşı ve Y etrafında 90° döndür. Gizmos ve seçim alanı araçla dönmeli; TurretPivot yerel Y açısı ±30° içinde kalmalı. Araç gövdesinin hedefe çevrilmediğini kontrol et.
7. Hedef yokken uzun süre beklet; sonra hedef getir. Atış ritmi aynı kalmalı; birikmiş mermi yağmuru olmamalı. Inspector'da Max Yaw Angle'ı 15° yap; hem Gizmos/arama hem dönüş ±15° olmalı.
8. Kule dönerken GameManager.PauseGame ve GameOver çağrılarını dene: ateş ve kule dönüşü durmalı. ResumeGame sonrası Playing durumunda devam etmeli. 30/60/120 FPS'de aynı dönüş süresini karşılaştır.
9. Ateşten sonra hedefi değiştir: önceden çıkan merminin hızı/yönü değişmemeli. Mermi pool'a döndüğünde tekrar kullanımda konum, yön, hasar, sahip ve ömür doğru sıfırlanmalı.
10. Birkaç ölüm/yeniden kullanım turunda Console hatası veya artan olay çağrısı olmamalı. Mobil Profiler ile hedef aramasının 0.1 sn aralığını ve tahsis davranışını ölç.
11. Sağ ve soldaki enemy'leri 25 birim/sn hızla yaklaştır; kule onların mevcut merkezine değil ilerleyecekleri noktaya bakmalı. Hedefi durdurduğunda önleme kaybolmalı. Rigidbody hızını farklı yöne çevirince önleme de güncellenmeli. Tam açı sınırındaki hedeflerde önleme açısının sınırı aşamayacağını dikkate al.
