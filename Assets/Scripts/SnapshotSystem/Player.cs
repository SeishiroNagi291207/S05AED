using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public int str;
    public int dtx;
    public int spd;

    private InputSystem_Actions input;
    private Vector2 movement;

    public float speed = 5f;

    private void Awake()
    {
        input = new InputSystem_Actions();
    }

    private void OnEnable()
    {
        input.Enable();

        input.Player.Move.performed += ctx => movement = ctx.ReadValue<Vector2>();
        input.Player.Move.canceled += ctx => movement = Vector2.zero;

        // Stats
        input.Player.StrUp.performed += ctx => str++;
        input.Player.StrDown.performed += ctx => str--;

        input.Player.DtxUp.performed += ctx => dtx++;
        input.Player.DtxDown.performed += ctx => dtx--;

        input.Player.SpdUp.performed += ctx => spd++;
        input.Player.SpdDown.performed += ctx => spd--;
    }

    private void OnDisable()
    {
        input.Disable();
    }

    void Update()
    {
        Vector3 move = new Vector3(movement.x, 0, movement.y);
        transform.Translate(move * speed * Time.deltaTime);
    }
}