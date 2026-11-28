using UnityEngine;

public class CameraController : MonoBehaviour
{
    public UDPReceiver udpReceiver;
    public Vector3 posicionOriginal;

    private void Start()
    {
        posicionOriginal = transform.position;
    }

    void OnEnable()
    {
        if (udpReceiver != null)
            udpReceiver.OnDataReceived += HandleTrackingData;
    }

    void OnDisable()
    {
        if (udpReceiver != null)
            udpReceiver.OnDataReceived -= HandleTrackingData;
    }

    private void HandleTrackingData(TrackingData data)
    {
        // Ejemplo: mover este GameObject con las coordenadas recibidas
        transform.position = new Vector3(posicionOriginal.x-data.x*0.01f, posicionOriginal.y-data.y * 0.01f, posicionOriginal.z -data.z * 0.01f);
    }
}