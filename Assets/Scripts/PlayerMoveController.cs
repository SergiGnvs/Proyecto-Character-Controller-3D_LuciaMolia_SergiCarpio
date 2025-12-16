using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMoveController : MonoBehaviour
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
    [SerializeField] private float gravity;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //En el inicio recuperamos el COMPONENTE CharacterController
        controller = GetComponent<CharacterController>();
        //En el inicio recuperamos el COMPONENTE PlayerInput
        input = GetComponent<PlayerInput>();

        speed = 10f;
        gravity = -9.8f;
    }

    // Update is called once per frame
    void Update()
    {
        //Obtenemos el vector 2 leido del input (a través de la acción "Move")
        inputMovement = input.actions["Move"].ReadValue<Vector2>(); // (x,y) -> W, A, movido Joystick en el eje X o Y...etc

        //Mapeamos de 2D a 3D con la siguiente correspondencia x -> x, y -> z
        Vector3 motion = new Vector3(inputMovement.x, 0f, inputMovement.y);

        //Pasamos a coordenadas del mundo para mover al objeto con respecto a su eje de coordenadas
        Vector3 worldMotion = transform.TransformDirection(motion);

        //Aplicamos la llamada a Move con el vector worldMotion del mundo,
        //multiplicado por la speed indicada y por el delta de tiempo
        controller.Move(motion * speed * Time.deltaTime);
        
    }
}

