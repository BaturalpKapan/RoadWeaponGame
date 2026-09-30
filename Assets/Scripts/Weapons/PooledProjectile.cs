using UnityEngine;

public class PooledProjectile: MonoBehaviour
{
    private Projectile  projectile;
    private ProjectilePool projectilePool;
    private bool inPool = true;
    public event System.Action<Projectile> OnInitialize;

    // Unity bu bileşeni ilk kez başlatırken çağırır; aynı nesnedeki can bileşenini bulur.
    private void Awake()
    {
        projectile = GetComponent<Projectile>();
    }

    // EnemyPool, yeni aracı oluşturduğunda Initialize(this) çağırarak kendisini tanıtır.
    // ownerPool parametresini saklarız; böylece araç hangi havuza döneceğini bilir.
    // Araç pasifken Awake henüz çalışmamış olabileceği için can referansını burada da alır.
    public void Initialize(ProjectilePool ownerPool)
    {
        
        projectilePool = ownerPool;
        projectile = GetComponent<Projectile>();
        
    }

    // Araç etkinleştiğinde ölüm olayına abone olur.
    // Can bittiğinde VehicleHealth, OnDied olayını yayımlar ve ReturnToPool çağrılır.
    // += satırı aracı hemen iade etmez; yalnızca ölümde çağrılacak metodu kaydeder.
    public void OnEnable()
    {
        projectile.OnDied += ReturnToPool;
    }

    // EnemyPool, aracı her alışta etkinleştirmeden önce bu metodu çağırır.
    // Canı doldurur ve aracı tekrar hayatta yapar.
    // inPool = false sayesinde bu yeni kullanımın sonunda araç tekrar iade edilebilir.
    public void PrepareProjectile()
    {
        OnInitialize?.Invoke(projectile);
        inPool = false;
    }

    // Araç pasifleştiğinde ölüm olayı aboneliğini kaldırır.
    // Böylece tekrar etkinleşmelerde aynı metoda üst üste abone olunmaz.
    public void OnDisable(){
        projectile.OnDied -= ReturnToPool;
    }

    // Hem ölüm olayı hem de dışarıdaki bir script bu public metotla iade isteyebilir.
    // !inPool, aracın henüz iade edilmediği anlamına gelir.
    // Önce true yaparak tekrar iade isteğini engeller, sonra aracı kendi havuzuna verir.
    // Havuz aracı pasifleştirir; bunun sonucunda OnDisable aboneliği kaldırır.
    // inPool zaten true ise hiçbir işlem yapmadan çıkar. Burada hızlar sıfırlanmaz.
    public void ReturnToPool(){
        if(!inPool){
            inPool = true;
            projectilePool.ReturnPooledObject(gameObject);
        }else{
            return;
        }
        
    }
}
