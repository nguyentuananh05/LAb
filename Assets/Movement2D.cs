using UnityEngine;
using UnityEngine.InputSystem;

public class Movement2D : MonoBehaviour
{
    public float speed = 5f;
    Vector2 input;

    void Update()
    {
        input = Keyboard.current == null
            ? Vector2.zero
            : new Vector2(
                Keyboard.current.aKey.isPressed ? -1 : Keyboard.current.dKey.isPressed ? 1 : 0,
                Keyboard.current.sKey.isPressed ? -1 : Keyboard.current.wKey.isPressed ? 1 : 0
              );

        Vector3 dir = new Vector3(input.x, 0, input.y).normalized;
        transform.Translate(dir * speed * Time.deltaTime, Space.World);
    }
}
