
using Unity.Netcode;
using UnityEngine;

public class PlayerScore : NetworkBehaviour
{
    public NetworkVariable<int> CoinsCollected =
        new NetworkVariable<int>(
            0,
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Server
        );

    public void AddCoin()
    {
        if (!IsServer)
            return;

        // Don't collect coins after the game ends.
        if (GameManager.Instance.GameOver.Value)
            return;

        CoinsCollected.Value++;

        // Check if this player has won.
        GameManager.Instance.CheckWinner(
            OwnerClientId,
            CoinsCollected.Value
        );
    }
}
