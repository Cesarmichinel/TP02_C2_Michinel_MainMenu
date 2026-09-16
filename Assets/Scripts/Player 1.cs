using UnityEngine;

// Error: el archivo se llama 'Player 1.cs' y la clase 'Movementplayer1'. En Unity el nombre del archivo y el de la clase TIENEN que coincidir, y ademas no puede tener espacios.
// Con este desfasaje el componente no carga en la escena y el jugador no se mueve. Renombra archivo y clase a Movement.cs / public class Movement.
public class Movementplayer1 : MonoBehaviour
{
    // Warning: speed es public y cualquier clase lo puede mutar (de hecho SettingsVelocity lo hace directo).
    // Pasalo a [SerializeField] private float speed = 1f; y expone un metodo SetSpeed(float) para que Settings lo cambie.
    public float speed = 1f;

    // Suggestion: Start quedo vacio.
    // Si no lo usas, borralo.
    void Start()
    {
       
    }


    void Update()
    {
        if (Input.GetKey(KeyCode.W))
        {
            transform.Translate(Vector3.up * speed * Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.S))
        {
            transform.Translate(Vector3.down * speed * Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.A))
        {
            transform.Translate(Vector3.left * speed * Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.D))
        {
            transform.Translate(Vector3.right * speed * Time.deltaTime);
        }

    }
}


