using UnityEngine;

public class VehicleCollisionDamage : MonoBehaviour
{
    private GameObject enemyCar;
    private GameObject PlayerCar;
    private IDamageable enemyIDamage; // enemy car
    private IDamageable PlayerIDamage; // playerCar
    

    public void collisionDamage(Collision collision){
            // henüz enemy typlerını bilmiyoruz yani oluşturmadım oluşturunca buraya enem typelarına göre farklı damagelar ile fonksiyon çağırırız.
            enemyCar = gameObject;
            PlayerCar = collision.gameObject;
            float enemyGivenDamage = enemyCar.GetComponent<VehicleHealth>().Data.ContactDamage;
            float playerGivenDamage = PlayerCar.GetComponent<VehicleHealth>().Data.ContactDamage;
            enemyIDamage = enemyCar.GetComponent<IDamageable>();
            PlayerIDamage = PlayerCar.GetComponent<IDamageable>();
            enemyIDamage.TakeDamage(playerGivenDamage, DamageType.Collision);
            PlayerIDamage.TakeDamage(enemyGivenDamage, DamageType.Collision);




            
    }
}
