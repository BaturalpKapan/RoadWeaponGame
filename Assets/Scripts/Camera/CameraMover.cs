using UnityEngine;

public class CameraMover : MonoBehaviour
{   
    private float delta;
    private float minWorldX = 20;
    private float maxWorldX = 95;
    private float minWorldZ = -174.1f;
    private float maxWorldZ = -116.5f;
    private float worldXMovementDelta;
    private float worldZMovementDelta;
    [SerializeField] private PlayerMovement player;

    // Update is called once per frame
    void FixedUpdate()
    {
        worldXMovementDelta = player.worldXMovementDelta * 0.45f;
        float worldXMovementRange = maxWorldX - minWorldX;

        worldZMovementDelta = player.worldZMovementDelta * 0.35f;

        Vector3 targetWorldPosition = transform.position;
        targetWorldPosition.x = Mathf.Clamp( targetWorldPosition.x + worldXMovementDelta, minWorldX, maxWorldX);
        targetWorldPosition.z = Mathf.Clamp(targetWorldPosition.z + worldZMovementDelta, minWorldZ, maxWorldZ);
        transform.position = targetWorldPosition;
    }
}
