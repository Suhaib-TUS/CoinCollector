
using Unity.Netcode;
using UnityEngine;

public class GameManager : NetworkBehaviour
{
    public static GameManager Instance;

    [SerializeField] private int coinsToWin = 16;

    public NetworkVariable<bool> GameOver =
        new NetworkVariable<bool>(
            false,
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Server
        );

    public NetworkVariable<ulong> WinnerClientId =
        new NetworkVariable<ulong>(
            ulong.MaxValue,
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Server
        );

    public override void OnNetworkSpawn()
    {
        Instance = this;
    }

    public override void OnNetworkDespawn()
    {
        if (Instance == this)
            Instance = null;
    }

    public void CheckWinner(ulong playerId, int score)
    {
        if (!IsServer || GameOver.Value)
            return;

        if (score >= coinsToWin)
        {
            WinnerClientId.Value = playerId;
            GameOver.Value = true;

            Debug.Log("Player " + playerId + " wins!");
        }
    }
}
