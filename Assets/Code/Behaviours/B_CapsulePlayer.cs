using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// * Conectar esta clase con el componente PlayerInput
/// * Crear métodos específicos para las acciones del ActionsMap
/// * Rellenar estos métodos con la funcionalidad correspondiente
/// 
/// </summary>
public class B_CapsulePlayer : MonoBehaviour
{

//    #region ATTRIBUTES

//    [Header ("EXTERNAL REFERENCES")]

//    [SerializeField]
//    Rigidbody2D playerRigidbody;

//    [SerializeField]
//    M_SwingPoints swingPointsManager;
//=======

///// <summary>
///// * Crear una referencia al AnimatorController
///// * Vincular variables de movimiento con parámetros del Animator Controller
///// </summary>
//public class B_CapsulePlayer : MonoBehaviour
//{
//    #region ATTRIBUTES

//    [Header("EXTERNAL REFERENCES")]

//    [SerializeField]
//    Rigidbody2D rb_2D;
//>>>>>>> develop

//    [SerializeField]
//    Animator animController;

//<<<<<<< HEAD
//    [Header("EDITABLE VALUES")]
//=======
//    [SerializeField]
//    M_SwingPoints swingPointsManager;

//    [Header("EDITABLE VALUES")]

//>>>>>>> develop
//    [SerializeField]
//    [Range(1, 30)]
//    float jumpForce = 2;

//    [SerializeField]
//    [Range(1, 30)]
//    float dashForce = 3;

//    [SerializeField]
//<<<<<<< HEAD
//    [Range(1, 20)]
//    float moveSpeed = 3;
//    [SerializeField]
//    [Range(0, 1)]
//    float crouch = 0.5f;


//    float movementValue;

//    float facingDirection = 1;

//    bool isDashing = false;

//    bool isGrounded = false;

//    bool isDoubleJumping = false;

//    bool isCrouching = false;

//    bool isSwinging = false;

//    float localScaleX;

//    GameObject player;

//    #endregion


//    #region METHODS

//    private void Awake()
//    {
//        localScaleX = transform.localScale.x;
//    }
//    void FixedUpdate()
//    {
//        if (facingDirection == 1)
//        {
//            transform.localScale = new Vector3(facingDirection * localScaleX, transform.localScale.y, transform.localScale.z);
//        }
//        if (facingDirection == -1)
//        {
//            transform.localScale = new Vector3(facingDirection * localScaleX, transform.localScale.y, transform.localScale.z);
//        }
//        if (!isDashing && !isSwinging)
//        {
//            playerRigidbody.linearVelocityX = movementValue * moveSpeed;
//            animController.SetFloat("HorizontalSpeed", Mathf.Abs(playerRigidbody.linearVelocityX));
//            animController.SetBool("Crouched", false);
//        }
        
//        if (isCrouching)
//        {
//            animController.SetBool("Crouched", true);
//            if (facingDirection == 1)
//            {
//                transform.localScale = new Vector3(facingDirection * localScaleX, crouch, transform.localScale.z);
//            }
//            if (facingDirection == -1)
//            {
//                transform.localScale = new Vector3(facingDirection * localScaleX, crouch, transform.localScale.z);
//            }
//        }
//    }

//    void OnJump()
//    {
//        if (isGrounded)
//        {
//            StartCoroutine(JumpRoutine());
//        }
//        else if (!isDoubleJumping)
//        {
//            playerRigidbody.linearVelocityY = jumpForce;
//            StartCoroutine(JumpRoutine());
//            isDoubleJumping = true;
//        }
        
//    }

//    void OnDash()
//    {
//        if (!isDashing)
//        {
//            StartCoroutine(DashRoutine());
//        }
        
//=======
//    [Range(1, 15)]
//    float moveSpeed = 3;

//    float movementValue;
//    float originalXScale;

//    // Variable para controlar hacia dónde enfoco acciones y conectores
//    float facingDirection = 1;

//    bool isDashing = false;
//    bool isGrounded = false;
//    bool isDoubleJumping = false;
//    bool isCrouching = false;
//    bool isSwinging = false;

//    #endregion

//    #region METHODS

//    void Awake()
//    {
//        originalXScale = transform.localScale.x;
//        Debug.Log("¡La respuesta está aquí!");
//>>>>>>> develop
//    }

//    void OnMove(InputValue value)
//    {
//<<<<<<< HEAD
//        movementValue = value.Get<float>();
//        facingDirection = movementValue >= 0 ? 1 : -1;    
//=======
//        // Introducir información de Input en la variable movementValue
//        movementValue = value.Get<float>();               

//        if (movementValue != 0) 
//        {
//            facingDirection = movementValue > 0 ? 1 : -1;

//            transform.localScale = new Vector3(
//                originalXScale * facingDirection,
//                transform.localScale.y,
//                transform.localScale.z);
//        }    
//        Debug.Log("Esto es demasiado 6_7");
//    }

//    /// <summary>
//    /// Ojo PEDAZO DE PISTA
//    /// </summary>
//    void Update()
//    {
//        Debug.Log("Esto es demasiado 6_8");
//    }
    
//    void FixedUpdate()
//    {
//        if (!isDashing && !isSwinging && !isCrouching)
//        {
//            rb_2D.linearVelocityX = movementValue * moveSpeed;
//            animController.SetFloat("HorizontalSpeed", Mathf.Abs(rb_2D.linearVelocityX));            
//        }

//        // Control de velocidad vertical para modificar animaciones:
//        animController.SetFloat("VerticalSpeed", rb_2D.linearVelocityY);
//    }

//    void OnJump(InputValue value)
//    {
//        // Acceder al componente RigidBody2D a través de la variable y modificar su velocidad vertical
//        if (isGrounded && !isCrouching)
//        {
//            rb_2D.linearVelocityY = jumpForce;
//        }
//        else if (!isDoubleJumping && !isCrouching)
//        {
//            rb_2D.linearVelocityY = jumpForce;
//            isDoubleJumping = true; 
//        }
//    }

//    void OnDash()
//    {
//        if (!isDashing && !isCrouching)
//        {
//            StartCoroutine(DashRoutine());
//        }         
//    }

//    IEnumerator DashRoutine()
//    {
//        // Empujar al jugador con la fuerza indicada
//        rb_2D.linearVelocityX = dashForce * facingDirection;
//        // Modificar el booleano de estado
//        isDashing = true;
//        // Esperar un tiempo X
//        yield return new WaitForSeconds(0.5f);
//        // Modificar el booleano de estado
//        isDashing = false;
//>>>>>>> develop
//    }

//    void OnCrouch(InputValue value)
//    {
//        isCrouching = value.isPressed;
//<<<<<<< HEAD
//        Vector3 newPlayerScale = new Vector3(transform.localScale.x, isCrouching ? crouch : 1f, transform.localScale.z);
//        transform.localScale = newPlayerScale;
//    }


//    void OnSwing(InputValue value)
//    {
//        if(value.isPressed)        
//        {
//            isSwinging = true;
//         swingPointsManager.ConnectPlayerToJoint();         
//        }
//        else
//        {
//            isSwinging = false;
//         swingPointsManager.DisconnectPlayerFromJoint();
//        }
//    }

//    void OnMiddleHit()
//    {
//        StartCoroutine(HitRoutine());
//    }

//    //void OnHighHit()
//    //{
//    //    //StartCoroutine(HardHitRoutine());
//    //}
//    IEnumerator DashRoutine()
//    {
//        playerRigidbody.linearVelocityX = dashForce * facingDirection;
//        isDashing = true;
//        yield return new WaitForSeconds(0.5f);
//        isDashing = false;

//    }

//    IEnumerator JumpRoutine()
//    {
//        playerRigidbody.linearVelocityY = jumpForce;
//        animController.SetFloat("VerticalSpeed", playerRigidbody.linearVelocityY);
//        yield return new WaitForSeconds(1);
//        animController.SetFloat("VerticalSpeed", playerRigidbody.linearVelocityY);
        

//    }
//    IEnumerator HitRoutine()
//    {
//        animController.SetBool("Hit", true);
//        yield return new WaitForSeconds(0.5f);
//        animController.SetBool("Hit", false);
//    }
//    //IEnumerator HardHitRoutine()
//    //{
//    //    animController.SetBool("HardHit", true);
//    //    yield return new WaitForSeconds(0.5f);
//    //    animController.SetBool("HardHit", false);
//    //}

//    void OnTriggerEnter2D(Collider2D collision)
//    {
//=======

//        animController.SetBool("IsCrouching", isCrouching);
//    }

//    void OnTriggerEnter2D(Collider2D collision)
//    {     
//>>>>>>> develop
//        if (collision.CompareTag("Ground"))
//        {
//            isGrounded = true;
//            isDoubleJumping = false;
//<<<<<<< HEAD
//            //animController.SetTrigger("Landing");
//            animController.SetBool("Grounded", isGrounded);
//        }
        
//    }

//    private void OnTriggerExit2D(Collider2D collision)
//=======
//            animController.SetBool("IsGrounded", isGrounded);
//        }        
//    }

//    void OnTriggerExit2D(Collider2D collision)
//>>>>>>> develop
//    {
//        if (collision.CompareTag("Ground"))
//        {
//            isGrounded = false;
//<<<<<<< HEAD
//            animController.SetBool("Grounded", isGrounded);
//        }
        
//=======
//            animController.SetBool("IsGrounded", isGrounded);
//        }        
//    }

//    void OnSwing(InputValue value)
//    {
//        isSwinging = value.isPressed;

//        if (isSwinging)
//        {            
//            swingPointsManager.ConnectPlayerToJoint();
//        }
//        else
//        {
//            swingPointsManager.DisconnectPlayerFromJoint();
//        }        
//    }

//    void BooleanQuestion(bool A, bool B)
//    {
//        int result = 0;

//        if (A || B)
//        {
//            result = 1;
//        }
//        else
//        {
//            result = -1;
//        }
//>>>>>>> develop
//    }

//    #endregion
}
