using UnityEngine;

public class CollisionReporter : MonoBehaviour
{
    private VehicleCollisionDamage VCD;
    void Start()
    {
        VCD = gameObject.GetComponent<VehicleCollisionDamage>();
    }
    private void OnCollisionEnter(Collision collision){
        if (!isActiveAndEnabled || !collision.gameObject.CompareTag("Player"))
        {
            return;
        }
        
        VCD.collisionDamage(collision);

    }

}
