using UnityEngine;

public class MiddleLoop : MonoBehaviour
{
    public float velocidad = 0.45f;
    public float limiteX = -15f;
    public float reinicioX = 10f;

    private float posicionYFija;

    void Start()
    {
        posicionYFija = transform.position.y;
    }

    void Update()
    {
        transform.Translate(Vector2.left * velocidad * Time.deltaTime);

        if (transform.position.x < limiteX)
        {
            transform.position = new Vector3(reinicioX, posicionYFija, transform.position.z);
        }
    }
}