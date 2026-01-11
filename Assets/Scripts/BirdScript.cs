using UnityEngine;
using UnityEngine.InputSystem; 

public class BirdScript : MonoBehaviour
{

    public Rigidbody2D rb;
    public float flapStrength;
    private LogicScript logic;
    public bool birdIsAlive = true;
    public float deadZoneTop = 17;
    public float deadZoneBottom = -12;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();
    }

    // Update is called once per frame
    void Update()
    {

        if(Keyboard.current.spaceKey.wasPressedThisFrame && birdIsAlive == true)
        {
            Jump();
        }
        if ( transform.position.y < deadZoneBottom | transform.position.y > deadZoneTop)
        {
            logic.gameOver();
        }
        
    }


    private void OnCollisionEnter2D(Collision2D collision) 
    {
        logic.gameOver();
        birdIsAlive = false;
    }
    void Jump()
    {
        rb.linearVelocity = Vector2.up * flapStrength;
    }
}