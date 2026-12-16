
using Unity.Netcode;
using UnityEngine;

public class PlayerCamera : NetworkBehaviour
{
    [SerializeField]
    private Vector3 cameraOffset =
        new Vector3(0f, 10f, -8f);

    [SerializeField] private float smoothSpeed = 5f;

    private Camera mainCamera;

    public override void OnNetworkSpawn()
    {
        Debug.Log("PlayerCamera spawned. Owner: " + OwnerClientId);
        Debug.Log("IsOwner: " + IsOwner);

        if (!IsOwner)
            return;

        mainCamera = Camera.main;

        if (mainCamera == null)
        {
            Debug.LogError("PlayerCamera: Cannot find Main Camera! Check its Tag.");
            return;
        }

        Debug.Log("PlayerCamera: Main Camera found!");
    }

    private void LateUpdate()
    {
        if (!IsOwner || mainCamera == null)
            return;

        Vector3 targetPosition = transform.position + cameraOffset;

        mainCamera.transform.position = Vector3.Lerp(
            mainCamera.transform.position,
            targetPosition,
            smoothSpeed * Time.deltaTime
        );

        mainCamera.transform.LookAt(transform.position);
    }
}
