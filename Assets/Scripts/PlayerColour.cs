
using Unity.Netcode;
using UnityEngine;

public class PlayerColour : NetworkBehaviour
{
    [SerializeField] private Renderer playerRenderer;

    public override void OnNetworkSpawn()
    {
        if (playerRenderer == null)
        {
            playerRenderer = GetComponentInChildren<Renderer>();
        }

        if (playerRenderer == null)
        {
            Debug.LogError("PlayerColor: No Renderer found!");
            return;
        }

        Color color = OwnerClientId == 0
            ? Color.blue
            : Color.red;

        playerRenderer.material.color = color;

        Debug.Log(
            "Player " + OwnerClientId +
            " spawned with color " + color
        );
    }
}
