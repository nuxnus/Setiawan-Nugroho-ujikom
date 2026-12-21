using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{

    [SerializeField] 
    float movementSpeed = 350f;
    public float gravity = -9.81f;
    private CharacterController characterController;
    private InputAction moveAction;
    private InputAction Attack;
    private Vector3 velocity;

    public GameObject food;
    public Transform FoodPoint;
    void Awake()
    {
        characterController = GetComponent<CharacterController>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moveAction = InputSystem.actions["Move"];
        Attack = InputSystem.actions["Attack"];
    }

    // Update is called once per frame
    void Update()
    {
        if (characterController.isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        float moveX = moveAction.ReadValue<Vector2>().x;

        Vector3 move = new Vector3(moveX, 0, 0).normalized;
        characterController.Move(move * movementSpeed * Time.deltaTime);
        //attack
        if (Attack.WasPressedThisFrame())
        {
            Shoot();
        }

        velocity.y += gravity * Time.deltaTime;
        characterController.Move(velocity * Time.deltaTime);
    }

    public void Shoot()
    {
        if (food == null) return;
        
        Vector3 spawnPosition = FoodPoint != null ? FoodPoint.position : transform.position + new Vector3(0f, 1f, 1f);
        
        Instantiate(food, spawnPosition, Quaternion.identity);
    }
}
  
