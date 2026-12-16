
using Unity.Netcode;
using UnityEngine;

public class ScoreUI : MonoBehaviour
{
    private void OnGUI()
    {
        if (NetworkManager.Singleton == null)
            return;

        if (!NetworkManager.Singleton.IsListening)
            return;

        GUILayout.BeginArea(new Rect(10, 10, 300, 250));

        GUILayout.Label("=== COIN COLLECTOR ===");

        foreach (var client in
                 NetworkManager.Singleton.ConnectedClientsList)
        {
            if (client.PlayerObject == null)
                continue;

            PlayerScore score =
                client.PlayerObject.GetComponent<PlayerScore>();

            if (score == null)
                continue;

            GUILayout.Label(
                "Player " + client.ClientId +
                ": " + score.CoinsCollected.Value + " coins"
            );
        }

        if (GameManager.Instance != null &&
            GameManager.Instance.GameOver.Value)
        {
            ulong winner =
                GameManager.Instance.WinnerClientId.Value;

            GUILayout.Space(20);

            GUILayout.Label("======================");

            GUILayout.Label(
                "PLAYER " + winner + " WINS!"
            );

            GUILayout.Label("GAME OVER!");
        }

        GUILayout.EndArea();
    }
}
