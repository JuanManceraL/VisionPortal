using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using UnityEngine;
using TMPro;

public class UDPReceiver : MonoBehaviour
{
    [Header("Configuración de red")]
    public int port = 5052;
    public bool printToConsole = true;

    public bool conectado = false;
    public Vector3 ultimaPosicion;

    private UdpClient udpClient;
    private Thread receiveThread;
    private bool isRunning = false;

    private readonly object dataLock = new object();
    private string latestData = "";
    private bool hasNewData = false;

    public TrackingData LatestTrackingData { get; private set; }
    public event Action<TrackingData> OnDataReceived; // Rotacion / Gestos / Manos
    public event Action<TrackingData> OnRotationReceived;
    public event Action<TrackingData> OnGestureReceived;
    public event Action<TrackingData> OnHandReceived;

    [Header("Menu Inicio / Debug")]
    bool iniciado;
    public GameObject panelInicio;
    [SerializeField] TextMeshProUGUI textDebug;

    void Start()
    {
        iniciado = false;
        StartReceiving();
        panelInicio.SetActive(true);
    }

    private void StartReceiving()
    {
        try
        {
            udpClient = new UdpClient(port);
            isRunning = true;

            receiveThread = new Thread(ReceiveLoop);
            receiveThread.IsBackground = true;
            receiveThread.Start();

            conectado = true;

            Debug.Log($"[UDP] Escuchando en el puerto {port}");
        }
        catch (Exception e)
        {
            Debug.LogError($"[UDP] Error al abrir el puerto {port}: {e.Message}");
        }
    }

    private void ReceiveLoop()
    {
        IPEndPoint remoteEndPoint = new IPEndPoint(IPAddress.Any, 0);

        while (isRunning)
        {
            try
            {
                byte[] data = udpClient.Receive(ref remoteEndPoint);
                string text = Encoding.UTF8.GetString(data);

                lock (dataLock)
                {
                    latestData = text;
                    hasNewData = true;
                }
            }
            catch (SocketException)
            {
                // Se dispara normalmente al cerrar el socket en OnApplicationQuit
                if (!isRunning) break;
            }
            catch (Exception e)
            {
                Debug.LogError($"[UDP] Error en recepción: {e.Message}");
            }
        }
    }

    void Update()
    {
        string dataToProcess = null;

        lock (dataLock)
        {
            if (hasNewData)
            {
                dataToProcess = latestData;
                hasNewData = false;
            }
        }

        if (dataToProcess != null)
        {
            if (!iniciado)
            {
                textDebug.text = $"Conectado Puerto: {port}";
                textDebug.color = Color.green;
            }

            if (printToConsole)
                Debug.Log($"[UDP] Recibido: {dataToProcess}");

            try
            {
                TrackingData parsedData = JsonUtility.FromJson<TrackingData>(dataToProcess);
                LatestTrackingData = parsedData;
                ultimaPosicion = new Vector3(LatestTrackingData.x, LatestTrackingData.y, LatestTrackingData.z) * 0.01f;

                // Notifica a cualquier script suscrito
                OnDataReceived?.Invoke(parsedData);

                if (LatestTrackingData.TieneRotacion)
                {
                    OnRotationReceived?.Invoke(parsedData);
                }

                if (LatestTrackingData.TieneManos)
                {
                    OnHandReceived?.Invoke(parsedData);
                }

                if (LatestTrackingData.TieneGestos)
                {
                    OnGestureReceived?.Invoke(parsedData);
                }
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[UDP] JSON inválido: {e.Message}");
            }

            // Aquí procesas tus datos (ej. JsonUtility.FromJson<TuClase>(dataToProcess))
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
        }

        if (Input.GetKeyDown(KeyCode.P))
        {
            if (!iniciado)
            {
                IniciarVentana();
            }
        }
    }

    void OnApplicationQuit()
    {
        StopReceiving();
    }

    void OnDestroy()
    {
        StopReceiving();
    }

    private void StopReceiving()
    {
        isRunning = false;

        if (udpClient != null)
        {
            udpClient.Close();
            udpClient = null;
        }

        if (receiveThread != null && receiveThread.IsAlive)
        {
            receiveThread.Join(100);
            receiveThread = null;
        }
    }

    public void IniciarVentana()
    {
        panelInicio.SetActive(false);
        iniciado = false;
    }
}





[System.Serializable]
public struct GestoData
{
    public string mano;
    public string gesto;
    public string forma;
}

[System.Serializable]
public struct ManoData
{
    public string mano;
    public string forma;
}

[System.Serializable]
public class TrackingData
{
    // Campos que siempre llegan
    public int frame;
    public float x;
    public float y;
    public float z;

    // Campos opcionales: si no vienen en el JSON, se quedan en NaN
    public float yaw = float.NaN;
    public float pitch = float.NaN;
    public float roll = float.NaN;

    // Arreglos opcionales: si no vienen en el JSON, se quedan en null
    public GestoData[] gestos;
    public ManoData[] manos;

    // Propiedades auxiliares para validar rápido
    public bool TieneRotacion => !float.IsNaN(yaw) && !float.IsNaN(pitch) && !float.IsNaN(roll);
    public bool TieneGestos => gestos != null && gestos.Length > 0;
    public bool TieneManos => manos != null && manos.Length > 0;
}