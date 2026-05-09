using Unity.Netcode.Components;
using UnityEngine;

public static class NetworkTransformExtensions
{
    public static void TeleportPosition(this NetworkTransform transform, Vector3 position)
    {
        if (transform.TryGetComponent<CharacterController>(out var controller))
            controller.enabled = false;

        transform.Teleport(position, transform.transform.rotation, transform.transform.localScale);

        if (controller)
            controller.enabled = true;
    }
}