
using Unity.Netcode;
using UnityEngine;

public class NetworkUI : MonoBehaviour
{
    private void OnGUI()
    {
        if (NetworkManager.Singleton == null)
            return;

        if (NetworkManager.Singleton.IsListening)
            return;

        GUILayout.BeginArea(new Rect(10, 10, 200, 150));

        GUILayout.Label("COIN COLLECTOR");

        if (GUILayout.Button("Start Host"))
        {
            NetworkManager.Singleton.StartHost();
        }

        if (GUILayout.Button("Start Client"))
        {
            NetworkManager.Singleton.StartClient();
        }

        GUILayout.EndArea();
    }
}
