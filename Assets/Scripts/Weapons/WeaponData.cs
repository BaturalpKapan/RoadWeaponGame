using UnityEngine;

[CreateAssetMenu(fileName = "WeaponData", menuName = "Scriptable Objects/WeaponData")]
public class WeaponData : ScriptableObject
{
    [SerializeField] public float damage = 100f;
    [SerializeField] public float fireRate =2f;
    [SerializeField] public float projectileSpeed = 80f;
    [SerializeField] public float projectileLifetime = 4f;

    // Paylaşılan sabit ayarlar: hedef, sayaç ve güncel dönüş açısı component'lerde tutulur.
    // Buradaki ilk değerler yeni asset içindir; mevcut asset'in Inspector'da kayıtlı değerleri kullanılır.
    [Header("Targeting and turret")]
    // WeaponTargeting'in sabit tabandan ölçtüğü yatay menzil; dünya birimi cinsindedir.
    [SerializeField, Min(0.1f)] private float targetingRange = 80f;
    // WeaponTargeting ve TurretAim bunu ortak kullanır: 30 değeri sağa/sola 30, toplam 60 derecedir.
    [Tooltip("Aracin ileri yonunden her iki yana izin verilen aci. Hedefleme ve donus ayni siniri kullanir.")]
    [SerializeField, Range(0f, 90f)] private float maxYawAngle = 30f;
    // Hedef yokken yeni aramalar arasındaki saniye. Mevcut kilidin kontrolü bu süreyi beklemez.
    [SerializeField, Min(0.01f)] private float targetSearchInterval = 0.1f;
    // TurretAim bunu deltaTime ile çarpar; hedefe ve ileri konuma dönüşte derece/saniye hızıdır.
    [SerializeField, Min(0.1f)] private float turnSpeedDegrees = 90f;
    // IsAligned ölçümü için korunur. Güncel AutoWeapon hizalanmayı beklemeden ateş eder.
    [SerializeField, Range(0.1f, 90f)] private float alignmentTolerance = 5f;

    public float Damage => damage;
    public float FireRate => fireRate;
    public float ProjectileSpeed => projectileSpeed;
    public float ProjectileLifetime => projectileLifetime;  
    // Dışarıya salt okunur değer verirken sınır uygula; ayar asset'ine çalışma durumu yazılmaz.
    // Min/Range Inspector girişini sınırlar; bu property'ler kodun okuduğu değerleri de sınırlar.
    public float TargetingRange => Mathf.Max(0.1f, targetingRange);
    public float MaxYawAngle => Mathf.Clamp(maxYawAngle, 0f, 90f);
    public float TargetSearchInterval => Mathf.Max(0.01f, targetSearchInterval);
    public float TurnSpeedDegrees => Mathf.Max(0.1f, turnSpeedDegrees);
    public float AlignmentTolerance => Mathf.Clamp(alignmentTolerance, 0.1f, 90f);

}
