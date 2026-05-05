using UnityEngine;

public class MovimientoSnake : MonoBehaviour
{
    public float velocidadPelota = 5f;
    private Vector3 direccion = Vector3.forward;

    void Update()
    {
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");

        Vector3 inDirection = direccion;

        if (horizontalInput >= 0.1f) inDirection = new Vector3(1, 0, 0);
        else if (horizontalInput <= -0.1f) inDirection = new Vector3(-1, 0, 0);
        else if (verticalInput >= 0.1f) inDirection = new Vector3(0, 0, 1);
        else if (verticalInput <= -0.1f) inDirection = new Vector3(0, 0, -1);

        direccion = inDirection;

        if (direccion != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(direccion);
        }

        transform.Translate(direccion * velocidadPelota * Time.deltaTime, Space.World);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Pared"))
        {
            direccion = Vector3.Reflect(direccion, collision.contacts[0].normal);
        }
        else if (collision.gameObject.CompareTag("ObstaculoMalicioso"))
        {
            FindObjectOfType<GameManager>().Perder();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Premio"))
        {
            var col = other.gameObject.GetComponent<Collider>();
            if (col == null || col.enabled == false) return;

            col.enabled = false;
            other.gameObject.SetActive(false);
            FindObjectOfType<GameManager>().SumarPunto();
        }
    }
}