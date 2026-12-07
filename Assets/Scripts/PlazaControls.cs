using UnityEngine;
using UnityEngine.InputSystem;

public class PlazaControls : MonoBehaviour
{
    public float moveSpeed = 15f;
    public float zoomSpeed = 20f;
    public float minHeight = 8f;
    public float maxHeight = 60f;
    public int fontSize = 32;

    Vector3 startPosition;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        var keyboard = Keyboard.current;
        if (keyboard.spaceKey.wasPressedThisFrame)
        { 
            Time.timeScale = Time.timeScale == 0f ? 1f : 0f;
        }

        Vector3 move = Vector3.zero;
        if (keyboard.rightArrowKey.isPressed)
        {
            move.x += 1f;
        }

        if (keyboard.leftArrowKey.isPressed)
        {
            move.x -= 1f;
        }

        if (keyboard.upArrowKey.isPressed)
        {
            move.z += 1f;
        }

        if (keyboard.downArrowKey.isPressed)
        {
            move.z -= 1f;
        }

        transform.position += move * moveSpeed * Time.unscaledDeltaTime;

        float zoom = 0f;

        if (keyboard.aKey.isPressed)
        {
            zoom += 1f;
        }

        if (keyboard.zKey.isPressed)
        {
            zoom -= 1f;
        }

        Vector3 zoomed = transform.position + transform.forward * zoom * zoomSpeed * Time.unscaledDeltaTime;

        if (zoomed.y > minHeight && zoomed.y < maxHeight)
        {
            transform.position = zoomed;
        }

        if (keyboard.rKey.wasPressedThisFrame)
        {
            transform.position = startPosition;
        }

        Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
        Character.hovered = Physics.Raycast(ray, out RaycastHit hit) ? hit.collider.GetComponent<Character>() : null;
    }

    void OnGUI()
    {
        if (Character.hovered == null) return;
        
        Vector2 mouse = Mouse.current.position.ReadValue();
        var text = Character.hovered.name + (Character.hovered.Running ? " (corre)" : " (anda)") + "\n" + Character.hovered.GetComponent<SteeringMachine>().Report();
        var style = new GUIStyle(GUI.skin.box) { fontSize = fontSize, alignment = TextAnchor.UpperLeft, padding = new RectOffset(12, 12, 10, 10) };
        Vector2 size = style.CalcSize(new GUIContent(text));
        GUI.Box(new Rect(mouse.x + 20f, Screen.height - mouse.y, size.x, size.y), text, style);
    }
}
