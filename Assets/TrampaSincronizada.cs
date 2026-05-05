using UnityEngine;
using System.Collections;

public class TrampaSincronizada : MonoBehaviour
{
    public float tiempoActivo = 2f;    
    public float tiempoInactivo = 2f;  

    private MeshRenderer renderer;
    private BoxCollider collider;

    void Start()
    {
        renderer = GetComponent<MeshRenderer>();
        collider = GetComponent<BoxCollider>();
        StartCoroutine(CicloTrampa());
    }

    IEnumerator CicloTrampa()
    {
        while (true)
        {
            renderer.enabled = false;
            collider.enabled = false;
            yield return new WaitForSeconds(tiempoInactivo);

            renderer.enabled = true;
            collider.enabled = true;
            yield return new WaitForSeconds(tiempoActivo);
        }
    }
}