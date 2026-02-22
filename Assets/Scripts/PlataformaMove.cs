

using UnityEngine;

public class PlataformaMove : MonoBehaviour
{
    public float distancia = 5f;      
    public float velocidad = 2f;      

    private Vector3 posicionInicial;
    private bool moviendoDerecha = true;

    void Start()
    {
        posicionInicial = transform.position;
    }

    void Update()
    {
        if (moviendoDerecha)
        {
            transform.Translate(Vector3.right * velocidad * Time.deltaTime);

            if (transform.position.x >= posicionInicial.x + distancia)
            {
                moviendoDerecha = false;
            }
        }
        else
        {
            transform.Translate(Vector3.left * velocidad * Time.deltaTime);

            if (transform.position.x <= posicionInicial.x - distancia)
            {
                moviendoDerecha = true;
            }
        }
    }
}
