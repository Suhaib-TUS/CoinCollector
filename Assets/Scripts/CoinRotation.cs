
using Unity.Netcode;
using UnityEngine;

public class CoinRotation : NetworkBehaviour
{
    [SerializeField] private float rotationSpeed = 120f;

    private void Update()
    {
        // Only the server rotates the coin.
        if (!IsServer)
            return;

        transform.Rotate(
            0f,
            rotationSpeed * Time.deltaTime,
            0f,
            Space.Self
        );
    }
}
