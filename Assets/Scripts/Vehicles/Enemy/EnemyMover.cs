using UnityEngine;
using System.Collections.Generic;

public class EnemyMover : MonoBehaviour
{
    

    private static EnemyMover instance;
    // Tek kayıtla can, Rigidbody ve pool kimliğine ulaşılır; collider başına kayıt tutulmaz.
    private readonly List<PooledEnemy> enemies = new();

    // WeaponTargeting bu listeyi okuyarak hedef seçer; bu erişim üzerinden kayıt ekleyip silemez.
    // Yönetici yoksa boş dizi verilir, her sorguda yeni liste oluşturulmaz.
    public static IReadOnlyList<PooledEnemy> RegisteredEnemies =>
        instance != null ? instance.enemies : System.Array.Empty<PooledEnemy>();
   

    // Unity başlangıçta çağırır; static Register/Unregister sahnedeki bu yöneticiyi kullanır.
    private void Awake()
    {
        instance = this;
    }

    // PooledEnemy.OnEnable ve mevcut EnemySpawner çağırır. Aynı araç yalnızca bir kez kaydedilir.
    public static void Register(Rigidbody enemy)
    {
        if (instance == null || enemy == null)
        {
            return;
        }

        // Component araması yalnızca kayıt sırasında yapılır; hedef taraması hazır referansı kullanır.
        PooledEnemy pooledEnemy = enemy.GetComponent<PooledEnemy>();
        // Hazırlanmamış enemy'yi ele. Contains, iki çağrının aynı kaydı/hareket hızını tekrarlamasını önler.
        if (pooledEnemy == null || !pooledEnemy.IsSpawned || instance.enemies.Contains(pooledEnemy))
        {
            return;
        }

        instance.enemies.Add(pooledEnemy);
        // Başlangıç hızını yalnızca ilk kayıtta ver; sonraki fizik çarpışmalarının hızını ezme.
        float MoveSpeed = pooledEnemy.Health.Data.MoveSpeed;
        enemy.linearVelocity = Vector3.back * MoveSpeed;
    }

    // PooledEnemy iade edilirken veya kapanırken çağırır; verilen Rigidbody'nin kaydını çıkarır.
    public static void Unregister(Rigidbody enemy){
        if (instance == null || enemy == null)
        {
            return;
        }
        // Silme sırasında indeksler kayacağı için listeyi sondan başa dolaş.
        for (int i = instance.enemies.Count - 1; i >= 0; i--)
        {
            if (instance.enemies[i] != null && instance.enemies[i].Body == enemy)
            {
                instance.enemies.RemoveAt(i);
            }
        }
    }

    // Unity fizik adımlarında çağırır. Mevcut yol çıkış sınırını geçen enemy'yi pool'a iade eder.
    private void FixedUpdate()
    {
        for (int i = enemies.Count - 1; i >= 0; i--)
        {
            PooledEnemy enemy = enemies[i];

            // Dışarıdan Destroy edilmiş objenin artık kullanılamayan kaydını temizle.
            if (enemy == null)
            {
                enemies.RemoveAt(i);
                continue;
            }

            // Konumu saklanan Rigidbody üzerinden oku; sahnenin mevcut -56 çıkış sınırı korunur.
            if (enemy.Body.position.z <= -150f)
            {
                // Önce kaydı kaldır; ReturnToPool içindeki Unregister artık eşleşme bulmayacaktır.
                enemies.RemoveAt(i);
                enemy.ReturnToPool();
            }
        }
    }

    // Yok edilen yönetici hâlâ güncel instance ise temizle; varsa başka yöneticinin referansına dokunma.
    private void OnDestroy()
    {
        if (instance == this)
        {
            instance = null;
        }
    }
}
