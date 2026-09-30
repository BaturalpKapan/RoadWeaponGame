using UnityEngine;
using UnityEngine.Pool;
public class EnemyPool : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField, Min(1)] private int poolSize = 10;
    private ObjectPool<GameObject> pool;
    // Bileşen başlatılırken havuzu kurar ve oluşturma, iade ve silme callback'lerini bağlar.
    // Bu işlem önceden araç üretmez; araçlar ihtiyaç olduğunda oluşturulur.
    void Awake()
    {
        pool = new ObjectPool<GameObject>(CreatePooledObject, null, OnReturnToPool, OnDestroyPoolObject, true, poolSize, 2*poolSize);
    }

    // pool.Get() çağrıldığında havuzda boşta araç yoksa Unity bu metodu çağırır.
    // Prefab'dan yeni araç üretir, pasifleştirir ve havuza döndürür.
    // Prefab aktifse Instantiate sırasında, pasifleştirmeden önce OnEnable çalışabilir.
    private GameObject CreatePooledObject()
    {
        GameObject obj = Instantiate(enemyPrefab, transform);
        obj.SetActive(false);
        obj.GetComponent<PooledEnemy>().Initialize(this);
        return obj;
    }

    // pool.Release(obj) sırasında Unity tarafından çağrılır ve aracı pasifleştirir.
    // İade sırasında Rigidbody hızlarını sıfırlamaz; sıfırlama yeni kullanımda yapılır.
    private void OnReturnToPool(GameObject obj)
    {
        obj.SetActive(false);
    }

    // Havuz, saklama sınırı dolduğu için iade edilen aracı tutamazsa bu callback'i çağırır.
    // Havuz temizlenirken boşta bekleyen araçlar için de çağrılır; nesneyi kalıcı olarak siler.
    private void OnDestroyPoolObject(GameObject obj)
    {
        Destroy(obj);
    }

    // Diğer scriptlerin konum ve dönüş bilgisi vererek araç istemesi için dışarıya açık giriş noktasıdır.
    // Havuzdan araç alır, konumunu ve dönüşünü ayarlar, önceki kullanımdan kalan hızları sıfırlar.
    // Ardından aktif olmasını sağlar ve aracı çağıran scripte döndürür; başlangıç sürüş hızını vermez.
    public GameObject GetPooledObject(Vector3 position, Quaternion rotation)
    {
        GameObject obj = pool.Get();
        obj.transform.position = position;
        obj.transform.rotation = rotation;
        Rigidbody rb = obj.GetComponent<Rigidbody>();
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        obj.GetComponent<PooledEnemy>().PrepareEnemy();
        obj.SetActive(true);
        return obj;
    }

    // Diğer scriptlerin bu havuzdan alınmış bir aracı iade etmek için çağıracağı giriş noktasıdır.
    // Release üzerinden havuzun iade işlemini ve OnReturnToPool callback'ini çalıştırır.
    public void ReturnPooledObject(GameObject obj)
    {   
        pool.Release(obj);
    }
}
