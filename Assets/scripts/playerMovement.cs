using UnityEngine;
using UnityEngine.InputSystem;

public class playerMovement : MonoBehaviour
{

    private PlayerInput playerInput;
    private Rigidbody rb;
    float movementX;
    float movementY;
    bool isMovingRight;
    int speed = GlobalVariables.playerSpeed;

    [SerializeField] Animator animation;

    [SerializeField] SpriteRenderer sprite;

    // Start is called once before the first execution of =Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        animation = GetComponent<Animator>();
        sprite = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        animation.SetBool("isWalking", !Mathf.Approximately(movementX, 0f));
        if(isMovingRight && movementX < 0)
        {
            isMovingRight = false;
            sprite.flipX = true;
        }
        else if(!isMovingRight && movementX >0)
        {
            isMovingRight = true;
            sprite.flipX = false;
        }
    }

    private void FixedUpdate()
    {
        float xMoveDistance = movementX * speed * Time.fixedDeltaTime;
        float yMoveDistance = movementY * speed * Time.fixedDeltaTime;
        transform.position = new Vector2(transform.position.x + xMoveDistance, transform.position.y + yMoveDistance);

    }

    void OnMove(InputValue value)
    { //get the input of the player
        Vector2 v = value.Get<Vector2>(); //assign it to the vector 2

        movementX = v.x; //x value of the vector
        movementY = v.y; // y value of the vector
    }
}
