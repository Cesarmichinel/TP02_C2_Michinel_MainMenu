using UnityEngine;

// Error: mismo problema que en Player 1.cs (archivo contra clase), y ademas la consigna pide reutilizar EL MISMO script de movimiento, no copiarlo.
// Borra esta clase, expone las teclas como [SerializeField] private KeyCode en Movement y pone ese componente en los dos sprites.
public class Movementplayer2 : MonoBehaviour
{
    // Warning: speed es public y cualquier clase lo puede mutar.
    // Pasalo a [SerializeField] private float speed = 1f;
    public float speed = 1f;

    void Start()
    {
       
    }


    void Update()
    {
        if (Input.GetKey(KeyCode.UpArrow))
        {
            transform.Translate(Vector3.up * speed * Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.DownArrow))
        {
            transform.Translate(Vector3.down * speed * Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            transform.Translate(Vector3.left * speed * Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.RightArrow))
        {
            transform.Translate(Vector3.right * speed * Time.deltaTime);
        }
    }
}