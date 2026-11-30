using System;
using System.Xml.Serialization;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.Windows;

public class PlayerController : MonoBehaviour
{
    //Animaciones
    private Animator animator;

    //Variables para la interacción del usuario
    [SerializeField] private InputActionAsset inputActionAssets; //En inspector se le asigna el input system 
    private InputAction interact; //Desde unity asignamos controles 
    private InputAction moveAction; //Tecla para mover el personaje
    private InputAction jumpAction; //Tecla para saltar
    private InputAction runAction; // Tecla para correr


    //Movimiento
    public static Vector2 move;
    public float speed;
    public float runSpeed;

    [SerializeField] private Rigidbody2D rigi;
    private float gravity;
    private float sandFallSpeed = 0.1f;

    //Salto
    public float jump;
    public float doubleJump;
    private bool canDoubleJump;

    //Visión del personaje 
    [SerializeField] private bool lookingRight = true;


    //Detector de pared


    //Variables de musgo y hielo
    public static bool enterSand;





    private void Awake()
    {

        animator = GetComponentInChildren<Animator>();//Accedemos al componente animator
        rigi = GetComponent<Rigidbody2D>(); //Accedemos al componente
        gravity = rigi.gravityScale;
        interact = inputActionAssets.FindAction("Interact");
        moveAction = inputActionAssets.FindAction("Move");
        jumpAction = inputActionAssets.FindAction("Jump");
        runAction = inputActionAssets.FindAction("Run");

    }

    private void OnEnable()
    {
        inputActionAssets.FindActionMap("Player").Enable();
    }


    private void OnDisable()
    {
        inputActionAssets.FindActionMap("Player").Disable();
    }

    private void Update()
    {
        //Movimiento
        move = moveAction.ReadValue<Vector2>();
        Movement();

        if (enterSand)
        {
            CheckGround.isGround = true;
        }

        Jump();
        if (enterSand && rigi.linearVelocity.y < -sandFallSpeed)
        {
            rigi.linearVelocity = new Vector2(rigi.linearVelocity.x, -sandFallSpeed);

        }

        //Vision
        RotateView(move.x);

        //Animación



    }

    public void Jump()
    {
        if (jumpAction.WasPressedThisFrame())
        {

            if (CheckGround.isGround)
            {
                //animator.SetBool("isJump", true);
                CheckGround.isGround = false;
                canDoubleJump = true;
                rigi.linearVelocity = new Vector2(rigi.linearVelocity.x, 0f);

                if (enterSand)
                {
                    float forceSand = jump * 0.4f;
                    rigi.AddForce(Vector2.up * forceSand, ForceMode2D.Impulse);
                }
                else
                {
                    rigi.AddForce(Vector2.up * jump, ForceMode2D.Impulse);

                }
            }
            else
            {
                if (jumpAction.WasPressedThisFrame())
                {
                    if (canDoubleJump)
                    {
                        //animator.SetBool("doubleJump", true);
                        CheckGround.isGround = false;
                        rigi.linearVelocity = new Vector2(rigi.linearVelocity.x, 0f);
                        rigi.AddForce(Vector2.up * doubleJump, ForceMode2D.Impulse);
                        canDoubleJump = false;
                    }
                }

            }



        }

        /*if (CheckGround.isGround == true)
        {
            animator.SetBool("isJump", false);
            animator.SetBool("doubleJump", false);
            animator.SetBool("isFall", false);

        }
        else
        {
            animator.SetBool("isJump", true);
            animator.SetBool("isFall", rigi.linearVelocity.y < 0);


        }*/

    }



    public void Movement()
    {
        rigi.linearVelocityX = move.x * speed;


        if (move.x != 0 && CheckGround.isGround)
        {
            // animator.SetBool("isWalk", true);

        }
        else
        {
            //animator.SetBool("isWalk", false);

        }

        if (runAction.IsPressed() && move.x != 0 && CheckGround.isGround)
        {
            rigi.linearVelocityX = move.x * runSpeed;

        }
        else
        {
            //animator.SetBool("isRun", false);

        }


    }

    private void RotateView(float directionX)
    {
        if (directionX > 0 && !lookingRight)
        {

            Rotate();
        }
        else if (directionX < 0 && lookingRight)
        {
            Rotate();
        }
    }

    private void Rotate()
    {
        lookingRight = !lookingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1;
        transform.localScale = scale;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Obstacle"))
        {
            //animator.SetTrigger("isHit");
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }



    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Sand"))
        {
            enterSand = true;

        }

    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Sand"))
        {
            enterSand = false;


        }

    }
}
