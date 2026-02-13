using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private Animator animator;

    [SerializeField] private DynamicJoystick joystick;

    [SerializeField] private Rigidbody2D rb;

    [SerializeField] private float moveSpeed;

    private Vector2 moveDirection;

    void Start()
    {
        
    }

    
    void Update()
    {
        moveDirection = joystick.Direction.normalized;
        animator.SetFloat("MoveX", moveDirection.x);
        animator.SetFloat("MoveY", moveDirection.y);

        if (rb.velocity.sqrMagnitude > 0.01f ) {
            animator.SetBool("Moving", true);
        } else {
            animator.SetBool("Moving", false);
        }
    }

    private void FixedUpdate() {
        rb.velocity = moveDirection * moveSpeed;
    }

}
