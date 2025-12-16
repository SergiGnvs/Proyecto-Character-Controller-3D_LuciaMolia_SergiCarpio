using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMoveRotationJumpController : MonoBehaviour
{
    //Agregar una referencia como atributo de la clase
    //Esta clase tiene un atributo de tipo CharacterController que es privado"
    private CharacterController controller;

    //Esta clase tiene un atributo de tipo PlayerInput de tipo input que es privado"
    private PlayerInput input;
    //Si sale en gris es que no se ha utilizado todavía
    private Vector2 inputMovement;
    private float verticalVelocity;

    [Header("Movimiento")]
    [SerializeField] private float speed;
    [SerializeField] private float rotSpeed;
    [Header("Gravedad y Salto")]
    [SerializeField] private float gravity;
    [SerializeField] private float jumpHeight;


    void Awake()
    {
        //En el inicio recuperamos el COMPONENTE CharacterController
        controller = GetComponent<CharacterController>();
        //En el inicio recuperamos el COMPONENTE PlayerInput
        input = GetComponent<PlayerInput>();
    }
    // Update is called once per frame
    void Update()
    {
        //LEER INPUT
        ReadInput();

        //FÍSICAS (saltar, gravedad, evitar doble salto...)
        HandleGroundedAndJump();
        ApplyGravity();

        //ROTACIÓN Y MOVIMIENTO
        RotatePlayer();
        MovePlayer();

    }


    void ReadInput()
    {
        inputMovement = input.actions["Move"].ReadValue<Vector2>(); // (x,y) -> W, A, movido Joystick en el eje X o Y...etc
    }

    void HandleGroundedAndJump()
    {
        if (controller.isGrounded)
        {
            if (verticalVelocity < 0f)
            {
                verticalVelocity = -2f;
            }
            if (input.actions["Jump"].WasPerformedThisFrame())
            {
                //Para convertir el salto en cuanto quieres que salte el personaje
                verticalVelocity = Mathf.Sqrt(-2f * jumpHeight * gravity);
            }
        }
        
    }

    void ApplyGravity()
    {
        verticalVelocity += gravity * Time.deltaTime;
    }

    void RotatePlayer()
    {
        float rotationAxis = inputMovement.x;
        //En que eje rotar? (0, 1, 0), Cuanto? leído x * velocidad de rotación * delta de tiempo
        controller.transform.Rotate(Vector3.up * rotationAxis * rotSpeed * Time.deltaTime);

    }

    void MovePlayer()
    {
        float forwardAxis = inputMovement.y;

        Vector3 localMove = new Vector3(forwardAxis, 0f, 0f);

        Vector3 worldMove = transform.TransformDirection(localMove) * speed;

        worldMove.y = verticalVelocity;

        controller.Move(worldMove * Time.deltaTime);
    }
}
