using UnityEngine;

public class Projectile : MonoBehaviour
{   
    
    private float ProjectileLifetime;
    private float Damage;
    private float MoveSpeed;
    private IDamageable otherIDamagable;
    private AutoWeapon autoWeapon;
    private bool isTrigerred;
    private float time;
    private Collider ownerVehicle;
    

    public event System.Action OnDied;

    
    
    void Update()
    {   
        time += Time.deltaTime;
        if(isTrigerred == true  || time >= ProjectileLifetime ){
            time = 0f;
            OnDied?.Invoke();
        }
    }

    private void OnTriggerEnter(Collider other){
        if(isTrigerred || ownerVehicle == other || ownerVehicle == null){
            return;
        }
        
        if(other.GetComponent<IDamageable>() != null){
            isTrigerred = true;
            other.GetComponent<IDamageable>().TakeDamage(Damage, DamageType.Projectile);
            OnDied?.Invoke();
            
        }
    }
    private void projectileMove(){
        //ilerleyen safhalarda en yakın enemy bulunup ona doğeu mermiler atılacak. şu anda sadece düz atılacak mermiler.
        gameObject.GetComponent<Rigidbody>().linearVelocity = transform.forward* MoveSpeed;
    }

    public void Initialize(AutoWeapon ownerWeapon, VehicleHealth owner){
        ProjectileLifetime = ownerWeapon.data.projectileLifetime;
        Damage = ownerWeapon.data.damage;
        MoveSpeed = ownerWeapon.data.projectileSpeed;
        time = 0f;
        isTrigerred = false;
        ownerVehicle = owner.gameObject.GetComponent<Collider>();
        projectileMove();
    }
}