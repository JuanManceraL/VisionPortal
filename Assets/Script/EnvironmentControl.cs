using UnityEngine;
using System.Collections;

public class EnvironmentControl : MonoBehaviour
{
    public Color[] posiblesColores;

    public GestualManager gestual;

    public float maxIntensity;
    public float minIntensity;
    public float amountChangeIntensity;

    public Light luz1;
    public Light luz2;
    
    public GameObject luzIndice;

    int actualColor;
    float actualIntensity;

    private void OnEnable()
    {
        if (gestual != null)
        {
            gestual.deslizamiento += ChangeEnvironment;
            gestual.ideaLight += EncenderLuz;
        }

    }

    private void OnDisable()
    {
        if (gestual != null)
        {
            gestual.deslizamiento -= ChangeEnvironment;
            gestual.ideaLight -= EncenderLuz;
        }
    }

    private void Start()
    {
        actualColor = 0;
        luz1.color = posiblesColores[0];
        luz2.color = posiblesColores[0];
        actualIntensity = maxIntensity - (minIntensity / 2);
        luz1.intensity = actualIntensity;
        luz2.intensity = actualIntensity;
    }

    private void ChangeEnvironment(Vector2 change)
    {
        Debug.Log("Cambiando ambiente" + change);

        if (change.y == 0) //Cambio color
        {
            actualColor += (int) change.x;

            Debug.Log("New color = " + actualColor);

            if (actualColor >= posiblesColores.Length)
                actualColor = 0;
            else if (actualColor < 0)
                actualColor = posiblesColores.Length - 1;

            Debug.Log("Final color = " + actualColor);

            luz1.color = posiblesColores[actualColor];
            luz2.color = posiblesColores[actualColor];
        }
        else // Cambiar intensidad
        {
            actualIntensity += (change.y * amountChangeIntensity);

            Debug.Log("New intensity = " + actualIntensity);

            if (actualIntensity > maxIntensity)
                actualIntensity = maxIntensity;
            else if (actualIntensity < minIntensity)
                actualIntensity = minIntensity;

            Debug.Log("Final intensity = " + actualIntensity);

            luz1.intensity = actualIntensity;
            luz2.intensity = actualIntensity;
        }
    }

    void EncenderLuz()
    {
        luzIndice.SetActive(true);
        StartCoroutine(ApagarLuz());
    }

    IEnumerator ApagarLuz()
    {
        yield return new WaitForSeconds(4f);
        luzIndice.SetActive(false);
    }
}
