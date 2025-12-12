using UnityEngine;

public class BillboardToCamera : MonoBehaviour
{
    /// <summary>
    /// Camera that the sprite should face
    /// </summary>
    public Camera targetCamera;

    void LateUpdate()
    {
        if (targetCamera == null) return;

        // Face camera but keep sprite upright
        Vector3 lookDir = targetCamera.transform.position - transform.position;
        lookDir.y = 0f; // keep upright (do not tilt)
        if (lookDir.sqrMagnitude > 0.0001f)
            transform.rotation = Quaternion.LookRotation(-lookDir);
    }
}
