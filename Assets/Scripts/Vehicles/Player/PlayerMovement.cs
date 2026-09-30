using UnityEngine;
using UnityEngine.Serialization;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private MonoBehaviour inputSource;
    [FormerlySerializedAs("minX")]
    [SerializeField] private float minWorldX = -25.54f;
    [FormerlySerializedAs("maxX")]
    [SerializeField] private float maxWorldX = 141.1f;
    [FormerlySerializedAs("minZ")]
    [SerializeField] private float minWorldZ = -42f;
    [FormerlySerializedAs("maxZ")]
    [SerializeField] private float maxWorldZ = 54f;
    [FormerlySerializedAs("totalMovement")]
    public float worldXMovementDelta;
    [FormerlySerializedAs("totalMovementZ")]
    public float worldZMovementDelta;

    private IPlayerMovementInput movementInput;
    private Rigidbody body;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        movementInput = inputSource as IPlayerMovementInput;

        if (movementInput == null)
        {
            Debug.LogError(
                "PlayerMovement: Input Source, IPlayerMovementInput uygulamalı.",
                this);

            enabled = false;
        }
    }

    void FixedUpdate(){
        if (GameManager.Instance == null || GameManager.Instance.CurrentState != GameState.Playing){
            return;
        }
        float horizontalInputDelta = movementInput.ConsumeHorizontalDelta();
        float worldXMovementRange = maxWorldX - minWorldX;

        float verticalInputDelta = movementInput.ConsumeVerticalDelta();
        float worldZMovementRange = maxWorldZ - minWorldZ;

        Vector3 targetWorldPosition = body.position;
        worldXMovementDelta = horizontalInputDelta * worldXMovementRange;
        worldZMovementDelta = verticalInputDelta * worldZMovementRange;
        targetWorldPosition.x = Mathf.Clamp(targetWorldPosition.x + worldXMovementDelta, minWorldX, maxWorldX);
        targetWorldPosition.z = Mathf.Clamp(targetWorldPosition.z + worldZMovementDelta, minWorldZ, maxWorldZ);
        

        body.MovePosition(targetWorldPosition);
    }
}
