using UnityEngine;

public class BatmanControl : MonoBehaviour
{
    Animator anim;
    Vector3 posicionInicial;
    Quaternion rotacionInicial;

    public GestualManager gestual;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim = transform.GetComponent<Animator>();
        posicionInicial = transform.position;
        rotacionInicial = transform.rotation;
    }

    private void OnEnable()
    {
        if (gestual != null)
            gestual.realizarAnim += AplicarAnimacion;
    }

    private void OnDisable()
    {
        if (gestual != null)
            gestual.realizarAnim -= AplicarAnimacion;
    }

    private void AplicarAnimacion(int id)
    {
        transform.position = posicionInicial;
        transform.rotation = rotacionInicial;

        switch (id)
        {
            case 0:
                anim.SetTrigger("Wave");
                break;
            case 1:
                anim.SetTrigger("Yes");
                break;
            case 2:
                anim.SetTrigger("No");
                break;
            case 3:
                anim.SetTrigger("Victory");
                break;
            case 4:
                anim.SetTrigger("Dance");
                break;
            case 5:
                anim.SetTrigger("Punch");
                break;
            case 6:
                anim.SetTrigger("Surprise");
                break;
            default:
                break;
        }
    }
}
