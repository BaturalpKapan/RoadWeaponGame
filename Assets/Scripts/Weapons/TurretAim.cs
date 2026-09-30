using UnityEngine;

// Aynı objede iki dönüş component'inin pivotu birbiriyle yarışarak döndürmesini engeller.
[DisallowMultipleComponent]
public class TurretAim : MonoBehaviour
{
    // Inspector'da atanan tek dönüş objesi; araç gövdesi bu pivotun altında bulunmamalı.
    [Tooltip("WeaponMount'un dogrudan cocugu olan, yalnizca silah gorsellerini tasiyan pivot.")]
    [SerializeField] private Transform turretPivot;

    // AutoWeapon başlangıçta ortak ayarları, sabit tabanı ve mermi çıkış noktasını verir.
    private WeaponData data;
    private Transform weaponBase;
    private Transform firePoint;
    // Bu silahın o anki yerel sağ/sol açısıdır; WeaponData asset'ine yazılmaz.
    private float currentYaw;

    // AutoWeapon.Awake çağırır. Bağlantılar yanlışsa false dönerek AutoWeapon'ın kapanmasını sağlar.
    public bool Initialize(WeaponData weaponData, Transform fixedBase, Transform muzzle)
    {
        data = weaponData;
        weaponBase = fixedBase;
        firePoint = muzzle;
        // Pivot sabit tabanın doğrudan çocuğu, namlu da pivotun altında olmalı.
        // X/Z kayması hedefleme merkeziyle dönüş merkezini ayıracağından kabul edilmez; Y serbesttir.
        if (data == null || turretPivot == null || weaponBase == null || firePoint == null ||
            turretPivot.parent != weaponBase || !firePoint.IsChildOf(turretPivot) ||
            Mathf.Abs(turretPivot.localPosition.x) > 0.001f ||
            Mathf.Abs(turretPivot.localPosition.z) > 0.001f)
            return false;

        // DeltaAngle örneğin 350° değerini -10° yapar; Clamp başlangıç açısını sınır içinde tutar.
        currentYaw = Mathf.Clamp(Mathf.DeltaAngle(0f, turretPivot.localEulerAngles.y),
            -data.MaxYawAngle, data.MaxYawAngle);
        return true;
    }

    // AutoWeapon.LateUpdate hedefi doğruladıktan sonra çağırır; oyun durumu orada denetlenir.
    // Vector3? boş (null) olabilir: null hedef yok demektir ve kule ileri konuma döner.
    public void RotateToward(Vector3? targetPoint, Vector3 targetVelocity, float deltaTime)
    {
        if (!isActiveAndEnabled || turretPivot == null || data == null)
            return;

        // Hedef verilmezse bu değer sıfır kalır; aynı dönüş hızıyla tabanın ileri yönüne gidilir.
        float desiredYaw = 0f;
        if (targetPoint.HasValue)
        {
            // ProjectOnPlane, tabanın yukarı eksenindeki bileşeni çıkarır.
            // Hedef konumu namlu yüksekliğine yansıtılır; düşey hız da önleme hesabından çıkarılır.
            Vector3 horizontalTarget = firePoint.position +
                Vector3.ProjectOnPlane(targetPoint.Value - firePoint.position, weaponBase.up);
            Vector3 horizontalVelocity = Vector3.ProjectOnPlane(targetVelocity, weaponBase.up);
            // Mermi uçarken enemy ilerleyeceği için gelecekteki buluşma noktasını iste.
            // Çözüm bulunamazsa yardımcı metot aimPoint'e mevcut yatay hedef konumunu verir.
            ProjectileIntercept.TryGetPoint(firePoint.position, horizontalTarget, horizontalVelocity,
                data.ProjectileSpeed, data.ProjectileLifetime, out Vector3 aimPoint);

            // Dünya nişan noktasını sabit tabanın eksenlerine çevir; +Z ileri, +X sağdır.
            Vector3 direction = weaponBase.InverseTransformDirection(aimPoint - weaponBase.position);
            // Yalnızca yatay açıyı derece cinsinden çıkar; yukarı/aşağı eğim hesaplanmaz.
            desiredYaw = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
        }

        // Önleme noktası sınırın dışına taşsa bile WeaponTargeting ile aynı açı sınırını koru.
        desiredYaw = Mathf.Clamp(desiredYaw, -data.MaxYawAngle, data.MaxYawAngle);
        // Hız × kare süresi bu karede dönülebilecek derecedir. MoveTowards hedef açıyı aşmaz.
        currentYaw = Mathf.MoveTowards(currentYaw, desiredYaw, data.TurnSpeedDegrees * deltaTime);
        // Inspector'da sınır çalışma sırasında küçültülürse mevcut açı da yeni sınıra uysun.
        currentYaw = Mathf.Clamp(currentYaw, -data.MaxYawAngle, data.MaxYawAngle);
        // Sadece pivotun yerel Y açısını yaz; gövdeye dokunma. Çocuk namlu ve FirePoint birlikte döner.
        turretPivot.localRotation = Quaternion.Euler(0f, currentYaw, 0f);
    }

    // Verilen noktaya yatay hizayı ölçer. Güncel AutoWeapon bunu çağırmaz;
    // sürekli ateşte AlignmentTolerance ve bu sonuç atışı engellemez.
    public bool IsAligned(Vector3 targetPoint)
    {
        if (!isActiveAndEnabled || data == null || firePoint == null || turretPivot == null)
            return false;

        // Gerçek çıkış noktasından hedefe yön ile namlunun baktığı yönü aynı düzlemde karşılaştır.
        Vector3 targetDirection = Vector3.ProjectOnPlane(targetPoint - firePoint.position, weaponBase.up);
        Vector3 muzzleDirection = Vector3.ProjectOnPlane(firePoint.forward, weaponBase.up);
        // Sıfıra yakın yönlerde açı anlamlı değildir; diğerlerinde fark toleranstan küçük olmalı.
        return targetDirection.sqrMagnitude > 0.0001f && muzzleDirection.sqrMagnitude > 0.0001f &&
            Vector3.Angle(muzzleDirection, targetDirection) < data.AlignmentTolerance;
    }
}
