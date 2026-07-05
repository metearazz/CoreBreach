using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SOPlayerStats stats;
    [SerializeField] private Rigidbody2D rb;

    [Header("Player Stats")]
    [SerializeField] private float currentSpeed;


    float horizontalMovement;
    float verticalMovement;
    
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        currentSpeed = stats.baseMoveSpeed;
    }

    // Update is called once per frame
    void Update()
    {
        rb.linearVelocity = new Vector2(horizontalMovement * currentSpeed, verticalMovement * currentSpeed);
    }

    public void Move(InputAction.CallbackContext context)
    {
        horizontalMovement = context.ReadValue<Vector2>().x;
        verticalMovement = context.ReadValue<Vector2>().y;
    }
}
