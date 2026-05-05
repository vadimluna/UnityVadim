using UnityEngine;

public class LevelGenerator : MonoBehaviour
{
    public GameObject prefabPremio;
    public GameObject prefabObstaculoL;
    public GameObject prefabTrampa;

    public float xLimit = 6f;
    public float zLimit = 6f;

    void Start()
    {
        
        for (int i = 0; i < 3; i++) SpawnObject(prefabObstaculoL);

       
        for (int i = 0; i < 3; i++) SpawnObject(prefabTrampa);

       
        for (int i = 0; i < 4; i++) SpawnObject(prefabPremio);
    }


    public void SpawnSingleCoin()
    {
        SpawnObject(prefabPremio);
    }

    void SpawnObject(GameObject prefab)
    {
        int attempts = 0;
        bool positionFound = false;

        while (!positionFound && attempts < 100)
        {
            attempts++;

            float posX = Mathf.Round(Random.Range(-xLimit, xLimit) / 2f) * 2f;
            float posZ = Mathf.Round(Random.Range(-zLimit, zLimit) / 2f) * 2f;
            Vector3 nuevaPosicion = new Vector3(posX, 0.5f, posZ);

            if (LugarEstaLibre(nuevaPosicion))
            {
                positionFound = true;
                Quaternion rotacion = Quaternion.Euler(0, Random.Range(0, 4) * 90, 0);
                Instantiate(prefab, nuevaPosicion, rotacion);
            }
        }
    }

    bool LugarEstaLibre(Vector3 posicion)
    {
        if (Vector3.Distance(posicion, Vector3.zero) < 2f) return false;

        GameObject[] obstaculos = GameObject.FindGameObjectsWithTag("ObstaculoMalicioso");
        foreach (GameObject obs in obstaculos)
        {
            if (Vector3.Distance(posicion, obs.transform.position) < 2f) return false;
        }

        GameObject[] premios = GameObject.FindGameObjectsWithTag("Premio");
        foreach (GameObject premio in premios)
        {
            if (Vector3.Distance(posicion, premio.transform.position) < 2f) return false;
        }

        return true; 
    }
}