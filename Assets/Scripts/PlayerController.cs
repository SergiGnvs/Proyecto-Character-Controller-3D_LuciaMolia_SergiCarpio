using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    
    //Agregar una referencia como atributo de la clase
    //Esta clase tiene un atributo de tipo CharacterController que es privado"
    private CharacterController controller;

    //Esta clase tiene un atributo de tipo PlayerInput de tipo input que es privado"
    private PlayerInput input;
    //Si sale en gris es que no se ha utilizado todavía
    private Vector2 inputMovement;

    [Header("Movimiento")]
    [SerializeField] private float speed;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        /*
        //En el inicio recuperamos el COMPONENTE CharacterController
        controller = GetComponent<CharacterController>();
        //En el inicio recuperamos el COMPONENTE PlayerInput
        input = GetComponent<PlayerInput>();
        speed = 10;
        */
    }

    // Update is called once per frame
    void Update()
    {
        
        inputMovement = input.actions["Move"].ReadValue<Vector2>(); // (x,y) -> W, A, movido Joystick en el eje X o Y...etc

        //El character controller ya tiene métodos integrados como isGrounded por ejemplo
        if (controller.isGrounded)
        {
            Debug.Log("Estoy en el suelo");
        }

        Vector3 movement = new Vector3(inputMovement.x, 0f, inputMovement.y);
        //Como se mueve en su eje local, lo transformamos para que se mueva en base al eje del mundo
        Vector3 worldVector = transform.TransformDirection(movement * speed);
        controller.SimpleMove(movement * speed);
        
        //Usamos el componente controller con su MÉTODO SimpleMove
        /*
        controller.SimpleMove(Vector3.right * speed);
        Debug.Log("Vector en el espacio local: " + (Vector3.right * speed));
        Vector3 worldVector = transform.TransformDirection(Vector3.right * speed);
        Debug.Log("Vector en el espacio del mundo: " + (worldVector));
        */
    
    }

}
