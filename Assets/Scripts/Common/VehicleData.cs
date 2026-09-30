using UnityEngine;

[CreateAssetMenu(
    fileName = "VehicleData",
    menuName = "Scriptable Objects/VehicleData"
)]
public class VehicleData : ScriptableObject
{
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float contactDamage = 30f;
    [SerializeField] private float moveSpeed = 50f;

    public float MaxHealth => maxHealth;
    public float ContactDamage => contactDamage;
    public float MoveSpeed => moveSpeed;
}