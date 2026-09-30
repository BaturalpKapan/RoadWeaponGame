using UnityEngine;

public class PooledEnemy : MonoBehaviour
{
    // Bu aracın üzerindeki can bileşeni; başka bir aracın canını değiştirmemek için kullanılır.
    private VehicleHealth vehicleHealth;
    // Bu aracı oluşturan havuz; araç geri dönerken bu havuza başvurur.
    private EnemyPool enemyPool;
    // true: Araç henüz kullanıma hazırlanmadı veya iade edildi; tekrar iade etme.
    // false: Araç kullanıma hazırlandı; havuza geri gönderilebilir.
    private bool inPool= true;

    // WeaponTargeting can/aktiflik kontrolünde bu saklanan referansı okur; tekrar component aramaz.
    public VehicleHealth Health => vehicleHealth;
    // EnemyMover konum için, WeaponTargeting gerçek hız için okur. Referansı yalnızca bu sınıf atar.
    public Rigidbody Body { get; private set; }
    // Havuzda bekleyen veya pasif enemy'nin hedef listesine alınmasını engelleyen ortak kontrol.
    public bool IsSpawned => !inPool && isActiveAndEnabled;
    // WeaponTargeting seçimde bu kimliği saklar. Kimlik değişirse aynı GameObject eski hedef sayılmaz.
    public uint SpawnVersion { get; private set; }

    // Unity bu bileşeni ilk kez başlatırken çağırır; aynı nesnedeki can bileşenini bulur.
    private void Awake()
    {
        vehicleHealth = GetComponent<VehicleHealth>();
        // Rigidbody'yi başta sakla; hedef kontrolü ve pool'a dönüşte yeniden arama gerekmesin.
        Body = GetComponent<Rigidbody>();
    }

    // EnemyPool, yeni aracı oluşturduğunda Initialize(this) çağırarak kendisini tanıtır.
    // ownerPool parametresini saklarız; böylece araç hangi havuza döneceğini bilir.
    // Araç pasifken Awake henüz çalışmamış olabileceği için can referansını burada da alır.
    public void Initialize(EnemyPool ownerPool)
    {
        enemyPool = ownerPool;
        vehicleHealth = GetComponent<VehicleHealth>();
        // Pasif prefab'da Awake henüz çalışmamış olabilir; pool kurulurken de referansı hazırla.
        Body = GetComponent<Rigidbody>();
    }

    // Araç etkinleştiğinde ölüm olayına abone olur.
    // Can bittiğinde VehicleHealth, OnDied olayını yayımlar ve ReturnToPool çağrılır.
    // += satırı aracı hemen iade etmez; yalnızca ölümde çağrılacak metodu kaydeder.
    public void OnEnable()
    {
        vehicleHealth.OnDied += ReturnToPool;
        // Instantiate'ın ilk OnEnable çağrısında henüz hazırlanmamış olabilir.
        // Yalnızca PrepareEnemy ile kullanıma alınan aracı hareket/hedefleme listesine kaydet.
        if (!inPool)
        {
            EnemyMover.Register(Body);
        }
    }

    // EnemyPool, aracı her alışta etkinleştirmeden önce bu metodu çağırır.
    // Canı doldurur ve aracı tekrar hayatta yapar.
    // inPool = false sayesinde bu yeni kullanımın sonunda araç tekrar iade edilebilir.
    public void PrepareEnemy()
    {
        // Yeni kullanım başladığı için eski kilidin kimliğini geçersiz kıl.
        // unchecked, uint sayacı taşarsa hata üretmeden başa dönmesine izin verir.
        unchecked { SpawnVersion++; }
        vehicleHealth.ResetHealth();
        inPool = false;
    }

    // Araç pasifleştiğinde ölüm olayı aboneliğini kaldırır.
    // Böylece tekrar etkinleşmelerde aynı metoda üst üste abone olunmaz.
    public void OnDisable(){
        // Aynı karede kapanıp yeniden açılsa bile önceki hedef kilidi sürdürülemesin.
        unchecked { SpawnVersion++; }
        // Hem normal pool iadesinde hem dışarıdan pasifleştirmede mevcut kaydı kaldır.
        EnemyMover.Unregister(Body);
        vehicleHealth.OnDied -= ReturnToPool;
    }

    // Hem ölüm olayı hem de dışarıdaki bir script bu public metotla iade isteyebilir.
    // !inPool, aracın henüz iade edilmediği anlamına gelir.
    // Önce true yaparak tekrar iade isteğini engeller, sonra aracı kendi havuzuna verir.
    // Havuz aracı pasifleştirir; bunun sonucunda OnDisable aboneliği kaldırır.
    // inPool zaten true ise hiçbir işlem yapmadan çıkar. Burada hızlar sıfırlanmaz.
    public void ReturnToPool(){
        if(!inPool){
            inPool = true;
            // Önceden saklanan Body ile listeden çıkar; ardından pool objeyi pasifleştirir.
            // OnDisable aynı kaydı tekrar kaldırmayı denese de Unregister güvenle işlem yapmadan biter.
            EnemyMover.Unregister(Body);
            enemyPool.ReturnPooledObject(gameObject);
        }else{
            return;
        }
        
    }
}
