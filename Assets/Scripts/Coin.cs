
using Unity.Netcode;
using UnityEngine;

public class Coin : NetworkBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (!IsServer)
            return;

        if (GameManager.Instance == null)
            return;

        if (GameManager.Instance.GameOver.Value)
            return;

        PlayerScore playerScore =
            other.GetComponentInParent<PlayerScore>();

        if (playerScore == null)
            return;

        playerScore.AddCoin();

        NetworkObject.Despawn(true);
    }
}
