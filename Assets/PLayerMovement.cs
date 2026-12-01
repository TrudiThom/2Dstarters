using UnityEditor.ShaderGraph.Internal;
using UnityEngine;

public class PLayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    private Rigidbody2D rb;
    private float horizontalInput;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

    }

    // Update is called once per frame
    void Update()
    {
        //Detects A/D or Left/Right arrow keys
        horizontalInput = Input.GetAxisRaw("Horizontal");
    }


    void FixedUpdate()
    {
        // Move left and right while keeping current verticsl gravity 
        rb.linearVelocity = new Vector2(horizontalInput * moveSpeed, rb.linearVelocity.y);
    }


}
    
