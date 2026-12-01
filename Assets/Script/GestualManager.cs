using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class GestualManager : MonoBehaviour
{
    [Header("Entrada desde Python")]
    public UDPReceiver udpReceiver;

    //[Header("Llamar evento")]
    public event Action<Vector2> deslizamiento;
    public event Action<Vector2> UsarFuerza;
    public event Action<int> realizarAnim;
    public event Action ideaLight;


    [Header("Debug UI")]
    [SerializeField] TextMeshProUGUI textDebug;
    [SerializeField] float timeEraseDebug;
    private float tmpTrsDeb;
    private bool showingDebug;
    [SerializeField] int gestureCount;
    [SerializeField] bool debugMode;
    [SerializeField] GameObject panelDebug;


    void OnEnable()
    {
        if (udpReceiver != null)
            udpReceiver.OnGestureReceived += HandleGestureData;
    }

    void OnDisable()
    {
        if (udpReceiver != null)
            udpReceiver.OnGestureReceived -= HandleGestureData;
    }

    private void HandleGestureData(TrackingData data)
    {
        //Hacer las acciones

        switch (data.gestos[0].gesto)
        {
            case "saludo":
                realizarAnim?.Invoke(0);
                break;
            case "deslizar_derecha":
                deslizamiento?.Invoke(new Vector2(1, 0));
                break;
            case "deslizar_izquierda":
                deslizamiento?.Invoke(new Vector2(-1, 0));
                break;
            case "deslizar_arriba":
                deslizamiento?.Invoke(new Vector2(0, 1));
                break;
            case "deslizar_abajo":
                deslizamiento?.Invoke(new Vector2(0, -1));
                break;
            case "arrastrar_derecha":
                UsarFuerza?.Invoke(new Vector2(1, 0));
                break;
            case "arrastrar_izquierda":
                UsarFuerza?.Invoke(new Vector2(-1, 0));
                break;
            case "arrastrar_arriba":
                UsarFuerza?.Invoke(new Vector2(0, 1));
                break;
            case "arrastrar_abajo":
                UsarFuerza?.Invoke(new Vector2(0, -1));
                break;
            case "agarrar":

                break;
            case "pulgar_arriba":
                realizarAnim?.Invoke(1);
                break;
            case "pulgar_abajo":
                realizarAnim?.Invoke(2);
                break;
            case "indice":
                ideaLight?.Invoke();
                break;
            case "victoria":
                realizarAnim?.Invoke(3);
                break;
            case "te_quiero":
                //NOC
                break;
            case "sonrisa":
                realizarAnim?.Invoke(4);
                break;
            case "boca_abierta":
                realizarAnim?.Invoke(5);
                break;
            case "cejas_arriba":
                realizarAnim?.Invoke(6);
                break;
            default:
                Debug.Log("Taok");
                break;
        }

        if (debugMode)
        {
            gestureCount += 1;
            textDebug.text = $"- {gestureCount} \nGesto {data.gestos[0].gesto}";
            tmpTrsDeb = timeEraseDebug;
            showingDebug = true;
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.X))
        {
            debugMode = !debugMode;
            panelDebug.SetActive(!panelDebug.activeSelf);
        }

        if (tmpTrsDeb > 0)
        {
            tmpTrsDeb -= Time.deltaTime;
        }
        else if (showingDebug)
        {
            showingDebug = false;
            textDebug.text = $"- {gestureCount} \nGesto -";
        }
    }
}
