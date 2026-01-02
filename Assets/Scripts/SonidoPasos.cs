using UnityEngine;

public class SonidoPasos : MonoBehaviour
{
    private AudioSource miAudio;
    
    public AudioClip[] clipsPasos; 

    public float intervaloPasos = 0.5f;
    private float contador = 0f;
    public float velocidadMovimiento = 5f;

    void Start()
    {
        miAudio = GetComponent<AudioSource>();
        if (miAudio) 
        {
            miAudio.loop = false;
            miAudio.playOnAwake = false;
        }
    }

    void Update()
    {
        float h = Input.GetAxis("Horizontal");
        float v = Input.GetAxis("Vertical");
        Vector3 direccion = new Vector3(h, 0, v);
        
        transform.Translate(direccion * velocidadMovimiento * Time.deltaTime);

        if (direccion.magnitude > 0.1f)
        {
            contador -= Time.deltaTime;

            if (contador <= 0)
            {
                ReproducirPasoAleatorio();
                contador = intervaloPasos;
            }
        }
        else
        {
            contador = 0f; 
        }
    }

    void ReproducirPasoAleatorio()
    {
        if (clipsPasos.Length > 0)
        {
            int indiceAleatorio = Random.Range(0, clipsPasos.Length);
            
            miAudio.PlayOneShot(clipsPasos[indiceAleatorio]);
        }
    }
}