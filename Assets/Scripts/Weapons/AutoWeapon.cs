using UnityEngine;

// AutoWeapon eklendiğinde hedef seçimi ve dönüş component'leri de aynı objede bulunmalı.
[RequireComponent(typeof(WeaponTargeting), typeof(TurretAim))]
public class AutoWeapon : MonoBehaviour
{
    [SerializeField] private WeaponData Data;
    [SerializeField] private Transform firePoint;
    // Eski Inspector/prefab bağlantısı korunur; bu alan atışta kullanılmaz, mermiyi pool verir.
    [SerializeField] private Projectile projectilePrefab;
    [SerializeField] private ProjectilePool projectilePool;

    // Başlangıçta bir kez bulunur; her kare veya her atışta component araması yapılmaz.
    private WeaponTargeting targeting;
    private TurretAim turretAim;
    private VehicleHealth owner;
    // timeBetween iki atış arasındaki süre, time ise biriken oyun süresidir.
    private float timeBetween;
    private float time;

    // Projectile.Initialize, hasar/hız/ömür ayarlarını bu property üzerinden okur.
    public WeaponData data => Data;

    // Unity başlangıçta çağırır. Diğer iki component'i bulur ve kullanacakları bilgileri verir.
    private void Awake()
    {
        targeting = GetComponent<WeaponTargeting>();
        turretAim = GetComponent<TurretAim>();
        // Silah WeaponMount'ta, sahibinin can component'i üstteki Car objesindedir.
        owner = GetComponentInParent<VehicleHealth>();
        // TurretAim.Initialize hem referansları saklar hem pivot/FirePoint hiyerarşisini doğrular.
        if (Data == null || owner == null || projectilePool == null ||
            !turretAim.Initialize(Data, targeting.WeaponBase, firePoint))
        {
            Debug.LogError("AutoWeapon: WeaponData, owner, pool, FirePoint ve WeaponMount altindaki TurretPivot baglantilarini kontrol edin.", this);
            // Eksik bağlantıyla her kare hata üretmek yerine bu component'in çalışmasını durdur.
            enabled = false;
            return;
        }
        // Hedefleme aynı ayar asset'ini kullanır; sahibini bilerek Player'ı hedeflerden eler.
        targeting.Initialize(Data, owner);
    }

    // GameManager henüz yoksa da güvenle false döner; Pause/GameOver sırasında çalışılmaz.
    private bool IsPlaying => GameManager.Instance != null &&
        GameManager.Instance.CurrentState == GameState.Playing;

    // Unity her kare Update çağrılarından sonra çalıştırır.
    // Sıra: hedefi güncelle -> konum/hızını al -> kuleyi döndür -> atış sayacını ilerlet.
    private void LateUpdate()
    {
        if (!IsPlaying || owner == null || !owner.IsAlive || Data == null)
        {
            // Duraklama veya ölüm süresi atış hakkına dönüşmesin; dönüşe de ulaşmadan çıkılır.
            time = 0f;
            return;
        }

        // Tick her kare kilidi doğrular; yeni hedef taramasını yalnızca gerektiğinde yapar.
        targeting.Tick(Time.deltaTime);
        // out parametreleri, bool sonucun yanında hedefin konumunu ve gerçek hızını da verir.
        bool hasTarget = targeting.TryGetTargetMotion(out Vector3 targetPoint, out Vector3 targetVelocity);
        // Hedef yoksa null gönderilir; TurretAim bunu ileri konuma dönme isteği olarak yorumlar.
        turretAim.RotateToward(hasTarget ? targetPoint : (Vector3?)null, targetVelocity, Time.deltaTime);

        // Hedef ve hizalanma ateşi kesmez. Sıfır/negatif FireRate ise atışı kapatır.
        if (Data.FireRate <= 0f)
        {
            time = 0f;
            return;
        }

        // Örnek: saniyede 2.5 atış için aralık 1 / 2.5 = 0.4 saniyedir.
        timeBetween = 1f / Data.FireRate;
        time += Time.deltaTime;
        if (time >= timeBetween)
        {
            // Süre 0.416, aralık 0.4 ise 0.016 saniyeyi sonraki atışa bırakır.
            // Bir kare çok uzasa bile tek Fire çağrılır; kaçırılan atışlar topluca üretilmez.
            time %= timeBetween;
            Fire();
        }
    }

    // LateUpdate, atış süresi dolduğunda çağırır. Hedefe değil namlunun o anki yönüne ateş eder.
    private void Fire()
    {
        // Havuzdan mermi almadan hemen önce oyun durumunu yeniden kontrol et.
        if (!IsPlaying)
            return;

        // Pool mermiyi bu konum/dönüşte etkinleştirir ve önceki Rigidbody hızlarını sıfırlar.
        GameObject projectileObject = projectilePool.GetPooledObject(firePoint.position, firePoint.rotation);
        PooledProjectile pooledProjectile = projectileObject.GetComponent<PooledProjectile>();
        // Olayı dinlemeye başla; += burada metodu çalıştırmaz, çağrılacak metodu kaydeder.
        pooledProjectile.OnInitialize += HandleProjectileInitialize;
        try
        {
            // PrepareProjectile olayı hemen tetikler; HandleProjectileInitialize mermiyi ayarlar.
            pooledProjectile.PrepareProjectile();
        }
        finally
        {
            // Hazırlık hata verse de aboneliği kaldır; sonraki pool kullanımına taşınmasın.
            pooledProjectile.OnInitialize -= HandleProjectileInitialize;
        }
    }

    // PooledProjectile.OnInitialize tarafından çağrılır; mermiye silah ayarlarını ve sahibini verir.
    private void HandleProjectileInitialize(Projectile projectile)
    {
        projectile.Initialize(this, owner);
    }

    // Unity, component/obje kapatılınca çağırır. Sayaç ve hedefin ölüm aboneliği temizlenir.
    private void OnDisable()
    {
        time = 0f;
        if (targeting != null)
            targeting.ClearTarget();
    }
}
