using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public int puntos = 0;
    public int puntosParaGanar = 10;

    public TextMeshProUGUI textoPuntos;
    public TextMeshProUGUI textoFinal;
    public GameObject botonReinicio;
    public LevelGenerator generator;

    void Start()
    {
        Time.timeScale = 1;
        textoFinal.gameObject.SetActive(false);
        botonReinicio.SetActive(false);
        ActualizarUI();
    }

    public void SumarPunto()
    {
        puntos++;
        ActualizarUI();

        if (puntos >= puntosParaGanar)
        {
            Ganar();
        }
        else
        {
            
            generator.SpawnSingleCoin();
        }
    }

    void ActualizarUI()
    {
        textoPuntos.text = "Puntos: " + puntos;
    }

    public void Perder()
    {
        textoFinal.text = "¡FIN DEL JUEGO!\n[Vuelve a intentarlo]";
        textoFinal.color = Color.red;
        Finalizar();
    }

    private void Ganar()
    {
        textoFinal.text = "¡VICTORIA!\n[Eres el mejor]";
        textoFinal.color = Color.green;
        Finalizar();
    }

    private void Finalizar()
    {
        textoFinal.gameObject.SetActive(true);
        botonReinicio.SetActive(true);
        Time.timeScale = 0;
    }

    public void ReiniciarJuego()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}