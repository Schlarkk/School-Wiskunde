using UnityEngine;
using UnityEngine.InputSystem;

public class dragingpointbehavour : MonoBehaviour
{
    [SerializeField] private InputActionReference pressAction;
    [SerializeField] private InputActionReference pointAction;
    private bool dragging = false;
    void Update()
    {
        if (!dragging)
        {
            return;
        }

        Vector2 screenPos = pointAction.action.ReadValue<Vector2>();
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, 0));
        worldPos.z = 0;
        transform.position = worldPos;
    }
    private void OnEnable()
    {
        pointAction.action.Enable();
        pressAction.action.Enable();
        pressAction.action.started += OnPress;
        pressAction.action.canceled += OnRelease;
    }

    private void OnDisable()
    {
        pointAction.action.Disable();
        pressAction.action.Disable();
        pressAction.action.started -= OnPress;
        pressAction.action.canceled -= OnRelease;
    }

    private void OnPress(InputAction.CallbackContext context)
    {
        Vector2 screenPos = pointAction.action.ReadValue<Vector2>();
        Vector2 worldPos = Camera.main.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, 0));

        Collider2D hit = Physics2D.OverlapPoint(worldPos);

        if (hit != null && hit.gameObject == gameObject)
        {
            dragging = true;
        }
    }

    private void OnRelease(InputAction.CallbackContext context)
    {
        dragging = false;
    }
}
