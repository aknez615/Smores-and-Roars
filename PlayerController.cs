using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] float moveSpeed = 5f;
    private Rigidbody2D rb;
    private Vector2 moveInput;
    private Animator animator;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    private void Start()
    {
        
    }

    private void Update()
    {
        animator.SetBool("IsMoving", moveInput.magnitude > 0);

        // Direction priority: Vertical first
        if (moveInput.y > 0)
            animator.SetInteger("Direction", 1); // Up
        else if (moveInput.y < 0)
            animator.SetInteger("Direction", 0); // Down
        else if (moveInput.x > 0)
            animator.SetInteger("Direction", 2); // Right
        else if (moveInput.x < 0)
            animator.SetInteger("Direction", 3); // Left

        Debug.Log($"MoveX: {moveInput.x}, MoveY: {moveInput.y}, IsMoving: {moveInput != Vector2.zero}");
    }

    private void FixedUpdate()
    {
        rb.velocity = moveInput * moveSpeed;
    }

    public void Move(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
    }
}
