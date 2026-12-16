
using Unity.Netcode;
using UnityEngine;

public class CoinSpawner : NetworkBehaviour
{
    [SerializeField] private GameObject coinPrefab;
    [SerializeField] private int coinCount = 31;

    [SerializeField] private float arenaSize = 25f;

    public override void OnNetworkSpawn()
    {
        if (!IsServer)
            return;

        SpawnCoins();
    }

    private void SpawnCoins()
    {
        for (int i = 0; i < coinCount; i++)
        {
            Vector3 position = new Vector3(
                Random.Range(-arenaSize / 2f, arenaSize / 2f),
                0.5f,
                Random.Range(-arenaSize / 2f, arenaSize / 2f)
            );

            GameObject coin = Instantiate(
                coinPrefab,
                position,
                Quaternion.identity
            );

            coin.GetComponent<NetworkObject>().Spawn();
        }
    }
}
