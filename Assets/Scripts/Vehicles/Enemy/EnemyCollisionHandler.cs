using UnityEngine;
[RequireComponent(typeof(Rigidbody))]
public class EnemyCollisionHandler : MonoBehaviour
{
    // Retained for existing references. Rigidbody physics owns collision response.
    // Do not add collision callbacks here: Unity also invokes them when disabled.
}
