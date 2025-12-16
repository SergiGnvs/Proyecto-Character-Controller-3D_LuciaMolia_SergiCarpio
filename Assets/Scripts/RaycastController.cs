using UnityEngine;
using UnityEngine.InputSystem;

public class RaycastController : MonoBehaviour
{
    private Ray ray;

    RaycastHit infoHit;
     

    PlayerInput input;

    [SerializeField] private Camera myCamera;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        myCamera = GameObject.FindGameObjectWithTag("MainCamera").GetComponent<Camera>();
        input = GetComponent<PlayerInput>();
    }

    // Update is called once per frame
    void Update()
    {
        //Para que salga en linea recta sin reaccionar a la camara
        //ray.origin = transform.position;
        //ray.direction = transform.TransformDirection(Vector3.forward);
        Vector2 mousePosition = input.actions["MousePosition"].ReadValue<Vector2>();
        ray = myCamera.ScreenPointToRay(mousePosition);

        float raycastLenght = 1f;

        Debug.DrawRay(ray.origin, ray.direction * 1f, Color.yellow);

        if(Physics.Raycast(ray, out infoHit, 1f))
        {
            Debug.Log("Estás tocando un objeto con Collider " + infoHit.collider.gameObject.tag);
            Debug.Log("A distancia " + infoHit.distance.ToString());
            infoHit.collider.SendMessage("ActivateObject", true, SendMessageOptions.DontRequireReceiver);
        }
    }
}
