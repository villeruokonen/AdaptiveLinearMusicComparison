using UnityEngine;

public class ConnectionHotkeys : MonoBehaviour
{
    #if UNITY_EDITOR || DEVELOPMENT_BUILD
    private Unity.Netcode.NetworkManager _manager;
    void Start()
    {
        _manager = GetComponent<Unity.Netcode.NetworkManager>();
    }
    void Update()
    {
        if (_manager.IsHost || _manager.IsClient)
            return;
        
        if (Input.GetKeyDown(KeyCode.H)) _manager.StartHost();
        if (Input.GetKeyDown(KeyCode.C)) _manager.StartClient();
    }
    #endif
}
