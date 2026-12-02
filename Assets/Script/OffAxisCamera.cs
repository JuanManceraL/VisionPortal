using UnityEngine;

[RequireComponent(typeof(Camera))]
public class OffAxisCamera : MonoBehaviour
{
    [Header("Dimensiones físicas del monitor (en metros)")]
    public float screenWidth = 0.345f;
    public float screenHeight = 0.195f;

    [Header("Calibración de la webcam (en metros)")]
    [Tooltip("Desfase desde el centro de la pantalla hasta la webcam (ej. +height/2 en Y si está arriba)")]
    public Vector3 webcamOffset = new Vector3(0f, 0.10f, 0f);

    [Header("Entrada desde Python (en metros, relativa a la webcam)")]
    public UDPReceiver udpReceiver;
    public Vector3 headPositionRaw = new Vector3(0f, 0f, 0.6f);

    [Header("Conversión y ejes")]
    [Tooltip("0.01 si Python envía centímetros, 1 si envía metros")]
    public float unitScale = 0.01f;
    public bool invertX = false;
    public bool invertY = false;

    [Header("Suavizado")]
    [Range(1f, 30f)]
    public float smoothSpeed = 15f;

    private Camera cam;
    private Vector3 smoothedHeadPos;

    bool enableAxisCam;

    void Awake()
    {
        cam = GetComponent<Camera>();
        smoothedHeadPos = headPositionRaw + webcamOffset;
        enableAxisCam = true;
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

        if (cam != null)
            cam.ResetProjectionMatrix();
    }

    private void HandleTrackingData(TrackingData data)
    {
        float x = data.x * unitScale * (invertX ? -1f : 1f);
        float y = data.y * unitScale * (invertY ? -1f : 1f);
        float z = data.z * unitScale;

        headPositionRaw = new Vector3(x, y, z);
    }

    void LateUpdate()
    {
        if (!enableAxisCam)
        {
            headPositionRaw = new Vector3(0, 0, 0.6f);
        }

        // Aplicar offset de la webcam y suavizar para eliminar jitter del tracking
        Vector3 targetPos = headPositionRaw + webcamOffset;
        smoothedHeadPos = Vector3.Lerp(smoothedHeadPos, targetPos, Time.deltaTime * smoothSpeed);

        // Asegurar que la cámara siempre esté frente a la pantalla (Z < 0) para evitar división por cero
        float distance = Mathf.Max(smoothedHeadPos.z, 0.05f);
        Vector3 eyePos = new Vector3(smoothedHeadPos.x, smoothedHeadPos.y, -distance);

        // Posicionar la cámara sin rotarla (siempre paralela al plano de la pantalla)
        transform.localPosition = eyePos;
        transform.localRotation = Quaternion.identity;

        // Calcular los bordes del frustum proyectados al nearClipPlane
        float near = cam.nearClipPlane;
        float far = cam.farClipPlane;
        float scale = near / distance;

        float left = (-screenWidth * 0.5f - eyePos.x) * scale;
        float right = (screenWidth * 0.5f - eyePos.x) * scale;
        float bottom = (-screenHeight * 0.5f - eyePos.y) * scale;
        float top = (screenHeight * 0.5f - eyePos.y) * scale;

        // Asignar la matriz de proyección asimétrica
        cam.projectionMatrix = Matrix4x4.Frustum(left, right, bottom, top, near, far);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Z))
        {
            enableAxisCam = !enableAxisCam;
        }
    }

    /*
    void OnDisable()
    {
        if (cam != null)
            cam.ResetProjectionMatrix();
    }*/
}