using UnityEngine;
using UnityEngine.InputSystem;
using Exploder;
using Exploder.Utils;

public class ExploderClicker : MonoBehaviour
{
    public LayerMask destroyerLayer;

    [SerializeField] private Camera clickCamera;

    private ExploderObject exploder;

    private void Awake()
    {
        exploder = ExploderSingleton.Instance;
    }

    private void Update()
    {
        if (exploder == null)
        {
            exploder = ExploderSingleton.Instance;
        }

        if (!TryGetPointerDown(out Vector2 screenPosition))
        {
            return;
        }

        Camera cameraToUse = clickCamera != null ? clickCamera : Camera.main;
        if (cameraToUse == null || exploder == null)
        {
            return;
        }

        Ray ray = cameraToUse.ScreenPointToRay(screenPosition);
        if (!Physics.Raycast(ray, out RaycastHit hitInfo, Mathf.Infinity, destroyerLayer))
        {
            return;
        }

        GameObject target = ResolveExplosionTarget(hitInfo.collider, destroyerLayer);
        if (target != null)
        {
            exploder.ExplodeObject(target);
        }
    }

    private static bool TryGetPointerDown(out Vector2 screenPosition)
    {
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            screenPosition = Touchscreen.current.primaryTouch.position.ReadValue();
            return true;
        }

        if (Pointer.current != null && Pointer.current.press.wasPressedThisFrame)
        {
            screenPosition = Pointer.current.position.ReadValue();
            return true;
        }

        screenPosition = Vector2.zero;
        return false;
    }

    private static GameObject ResolveExplosionTarget(Collider hitCollider, LayerMask layerMask)
    {
        Transform current = hitCollider.transform;
        Transform highestMatching = null;

        while (current != null)
        {
            if (IsInLayerMask(current.gameObject.layer, layerMask))
            {
                highestMatching = current;
            }
            else if (highestMatching != null)
            {
                break;
            }

            current = current.parent;
        }

        return highestMatching != null ? highestMatching.gameObject : null;
    }

    private static bool IsInLayerMask(int layer, LayerMask layerMask)
    {
        return (layerMask.value & (1 << layer)) != 0;
    }
}
