using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;   // NEW input system

public class ClickManager : MonoBehaviour
{
    [SerializeField] private Camera cam;

    private void Awake()
    {
        if (cam == null) cam = Camera.main;
    }

    void Update()
    {
        // Left mouse (or primary pointer) click
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            // If clicking UI, ignore
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
                return;

            Vector2 mousePos = Mouse.current.position.ReadValue();
            Ray ray = cam.ScreenPointToRay(mousePos);

            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                ShapeBase shape = hit.collider.GetComponent<ShapeBase>();
                if (shape == null) shape = hit.collider.GetComponentInParent<ShapeBase>();

                if (shape != null)
                    shape.Clicked();
            }
        }
    }
}
