using UnityEngine;
using System.Collections.Generic;

public class ForceControl : MonoBehaviour
{
    public List<Rigidbody> objetosAMover = new List<Rigidbody>();

    public float fuerza;

    public GestualManager gestual;

    private void OnEnable()
    {
        if (gestual != null)
            gestual.UsarFuerza += AddForceToObjects;
    }

    private void OnDisable()
    {
        if (gestual != null)
            gestual.UsarFuerza -= AddForceToObjects;
    }

    private void AddForceToObjects(Vector2 dir)
    {
        foreach (Rigidbody rb in objetosAMover)
        {
            if (rb != null)
            {
                rb.AddForce(new Vector3(dir.x, dir.y, 0) * fuerza, ForceMode.Impulse);
            }
        }
    }
}
