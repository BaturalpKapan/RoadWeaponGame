using UnityEngine;

// Aynı WeaponMount'a ikinci bir hedefleme component'i eklenmesini engeller.
[DisallowMultipleComponent]
public class WeaponTargeting : MonoBehaviour
{
    // AutoWeapon.Awake içindeki Initialize çağrısından gelen ortak ayarlar ve silah sahibi.
    private WeaponData data;
    private VehicleHealth owner;
    // Güncel kilit yalnızca bu silahta tutulur; paylaşılan WeaponData asset'ine yazılmaz.
    private PooledEnemy target;
    private VehicleHealth targetHealth;
    // Hedef seçildiği andaki pool kullanım kimliği; aynı GameObject yeniden doğarsa eşleşmez.
    private uint targetSpawnVersion;
    // Hedef yokken listeyi her kare taramamak için kullanılan geri sayım.
    private float searchCountdown;

    // Bu component sabit WeaponMount üzerindedir. Açı dönen namluya göre değil buraya göre ölçülür.
    public Transform WeaponBase => transform;

    // AutoWeapon.Awake çağırır. Eski kilidi temizleyip ayar ve sahip referanslarını saklar.
    public void Initialize(WeaponData weaponData, VehicleHealth weaponOwner)
    {
        ClearTarget();
        data = weaponData;
        owner = weaponOwner;
    }

    // Unity otomatik çağırmaz; AutoWeapon.LateUpdate her Playing karesinde çağırır.
    // Geçerli kilit varsa korunur; kilit yoksa süre dolduğunda mevcut listeden en yakın seçilir.
    public void Tick(float deltaTime)
    {
        if (!isActiveAndEnabled || data == null)
            return;

        searchCountdown -= deltaTime;
        // TryGetTargetPoint her kare çalışır; geçersiz kilit için tarama süresini beklemeyiz.
        // out _ konumu kullanmadığımızı belirtir. Geçerli hedef varsa daha yakınına geçmeden çıkılır.
        if (TryGetTargetPoint(out _) || searchCountdown > 0f)
            return;

        // Bu aramadan sonraki bekleme süresini başlat. Başta her gerçek mesafe sonsuzdan küçüktür.
        searchCountdown = data.TargetSearchInterval;
        PooledEnemy nearest = null;
        float nearestDistance = float.PositiveInfinity;
        // Sahneyi veya collider'ları taramak yerine EnemyMover'ın tek kayıt listesini kullan.
        var enemies = EnemyMover.RegisteredEnemies;
        for (int i = 0; i < enemies.Count; i++)
        {
            PooledEnemy candidate = enemies[i];
            // distance burada mesafenin karesidir; uygun adaylar arasında en küçüğünü saklarız.
            if (TryMeasure(candidate, out _, out float distance) && distance < nearestDistance)
            {
                nearest = candidate;
                nearestDistance = distance;
            }
        }

        if (nearest != null)
        {
            target = nearest;
            targetHealth = nearest.Health;
            // Kilidi bu pool kullanımına bağla; sonraki kullanım aynı hedef sayılmasın.
            targetSpawnVersion = nearest.SpawnVersion;
            // VehicleHealth öldüğünde ClearTarget çağrılır; ClearTarget aboneliği de kaldırır.
            targetHealth.OnDied += ClearTarget;
        }
    }

    // Tick ve TryGetTargetMotion kullanır. true ise out point güncel hedef konumudur.
    // Yalnızca referansı değil, kullanım kimliğini ve tüm hedefleme kurallarını yeniden kontrol eder.
    public bool TryGetTargetPoint(out Vector3 point)
    {
        point = default;
        if (!isActiveAndEnabled || data == null)
        {
            ClearTarget();
            return false;
        }

        // Pasifleşip aynı karede yeniden kullanılan enemy de kimlik farkından dolayı elenir.
        if (target != null && target.SpawnVersion == targetSpawnVersion &&
            TryMeasure(target, out point, out _))
            return true;

        // Unity'de yok edilmiş obje == null sayılabilir; C# referansı kaldıysa kilidi yine temizle.
        if (!ReferenceEquals(target, null))
            ClearTarget();
        return false;
    }

    // AutoWeapon bunu çağırır ve sonucu TurretAim'e taşır: konum + önleme için gerçek hız.
    public bool TryGetTargetMotion(out Vector3 point, out Vector3 velocity)
    {
        // Rigidbody bulunamazsa hedef hareketsiz kabul edilir; geçersiz hedef için false döneriz.
        velocity = Vector3.zero;
        if (!TryGetTargetPoint(out point))
            return false;

        // Sabit spawn hızını değil, çarpışmalar dahil güncel dünya hızını oku.
        if (target.Body != null)
            velocity = target.Body.linearVelocity;
        return true;
    }

    // İlk hedef seçimi ve kilit kontrolü aynı kuralları burada paylaşır.
    // Başarılıysa hedef merkezini ve sabit tabana yatay mesafesinin karesini verir.
    private bool TryMeasure(PooledEnemy candidate, out Vector3 point, out float distanceSquared)
    {
        point = default;
        distanceSquared = 0f;
        if (candidate == null || !candidate.IsSpawned)
            return false;

        // Sağlık referansı PooledEnemy'de saklanır; her kontrolde GetComponent çağrılmaz.
        VehicleHealth health = candidate.Health;
        // Ölü/pasif araçları, silah sahibini, Player'ı ve sahibinin alt objelerini ele.
        if (health == null || health == owner || !health.isActiveAndEnabled ||
            !health.IsAlive || health.CurrentHealth <= 0f ||
            candidate.CompareTag("Player") ||
            (owner != null && candidate.transform.IsChildOf(owner.transform)))
            return false;

        // Collider köşeleri yerine VehicleHealth'in Transform konumu tek hedef noktasıdır.
        // InverseTransformDirection dünya yönünü tabanın eksenlerine çevirir; ölçek menzili büyütmez.
        point = health.transform.position;
        Vector3 direction = WeaponBase.InverseTransformDirection(point - WeaponBase.position);
        // Yükseklik farkını çıkar: bu prototipte yalnızca yerel XZ düzleminde nişan alınır.
        direction.y = 0f;
        // Karekök hesaplamadan mesafe karşılaştırılır; sağ tarafta da menzilin karesi kullanılır.
        distanceSquared = direction.sqrMagnitude;
        // Yerel +Z tabanın önüdür. Arkadaki/yan hizadaki veya menzil dışındaki hedefi reddet.
        if (direction.z <= 0f || distanceSquared > data.TargetingRange * data.TargetingRange)
            return false;

        // Atan2 sağ/sol sapmayı bulur; Rad2Deg radyanı dereceye çevirir.
        float yaw = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
        // Mutlak değer iki tarafı da kapsar. TurretAim de aynı MaxYawAngle değerini kullanır.
        return Mathf.Abs(yaw) <= data.MaxYawAngle;
    }

    // Ölüm olayından, geçersiz kilit kontrolünden veya component kapanırken çağrılır.
    public void ClearTarget()
    {
        // Unity nesnesi yok edilse de C# referansı kalabilir; o referanstaki olay aboneliğini kaldır.
        if (!ReferenceEquals(targetHealth, null))
            targetHealth.OnDied -= ClearTarget;
        // Eski hedefi unut. Geri sayımı sıfırlayarak sonraki Tick'te yeni seçime izin ver.
        target = null;
        targetHealth = null;
        targetSpawnVersion = 0;
        searchCountdown = 0f;
    }

    // Unity component/objeyi kapatınca ölüm olayını dinlemeyi bırak.
    private void OnDisable()
    {
        ClearTarget();
    }

    // Unity, obje seçiliyken çağırır; Scene görünümündeki çizimler oynanışı değiştirmez.
    private void OnDrawGizmosSelected()
    {
        // Oyun başlamadıysa Initialize çalışmamıştır; ayarları AutoWeapon'dan okuyabiliriz.
        WeaponData settings = data;
        if (settings == null && TryGetComponent(out AutoWeapon weapon))
            settings = weapon.data;
        if (settings == null)
            return;

        Gizmos.color = Color.yellow;
        Vector3 origin = WeaponBase.position;
        // Yerel sol sınırı tabanın dünya dönüşüyle çevir; Gizmos araçla birlikte yön değiştirir.
        Vector3 previous = origin + WeaponBase.rotation *
            (Quaternion.Euler(0f, -settings.MaxYawAngle, 0f) * Vector3.forward * settings.TargetingRange);
        Gizmos.DrawLine(origin, previous);
        // Sol sınırdan sağ sınıra 32 kısa çizgi çizerek menzil yayını oluştur.
        const int segments = 32;
        for (int i = 1; i <= segments; i++)
        {
            float angle = Mathf.Lerp(-settings.MaxYawAngle, settings.MaxYawAngle, i / (float)segments);
            Vector3 next = origin + WeaponBase.rotation *
                (Quaternion.Euler(0f, angle, 0f) * Vector3.forward * settings.TargetingRange);
            Gizmos.DrawLine(previous, next);
            previous = next;
        }
        Gizmos.DrawLine(origin, previous);
        // Kırmızı çizgi, menzil alanından farklı olarak şu an kilitli olan enemy'yi gösterir.
        if (target != null && target.Health != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(origin, target.Health.transform.position);
        }
    }
}
