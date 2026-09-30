using UnityEngine;

public class PlayerDeathHandler : MonoBehaviour
{
    private VehicleHealth vehicleHealth;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        vehicleHealth = GetComponent<VehicleHealth>();
    }
    private void OnEnable(){
        vehicleHealth.OnDied += GameOver;
    }

    private void OnDisable(){
        vehicleHealth.OnDied -= GameOver;
    }

    private void GameOver(){
        GameManager.Instance.GameOver();
    }
}
