using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Move : MonoBehaviour
{
    private Rigidbody2D rb;
    private Animator anim;
    public float speed;
    private bool isFacingRight = true;
    private float horizontalMove;
    private SpriteRenderer spriteRenderer;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        //anim = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        horizontalMove = Input.GetAxis("Horizontal");
        rb.velocity = new Vector2(horizontalMove * speed, rb.velocity.y);
        Flip();

        //anim.SetFloat("move", Mathf.Abs(horizontalMove));
    }

    void Flip()
    {
        if (horizontalMove < 0)   
        {
            spriteRenderer.flipX = true;
        }else if(horizontalMove > 0)
        {
            spriteRenderer.flipX = false;
        }
    }
}
