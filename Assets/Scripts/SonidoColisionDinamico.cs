using UnityEngine;

public class SonidoColisionDinamico : MonoBehaviour
{
    private AudioSource miAudio;
    public float divisorDeFuerza = 20f;

    void Start()
    {
        miAudio = GetComponent<AudioSource>();
    }

    void OnCollisionEnter(Collision collision)
    {
        float fuerzaGolpe = collision.relativeVelocity.magnitude;
        float volumen = Mathf.Clamp01(fuerzaGolpe / divisorDeFuerza);

        if (miAudio.clip != null)
        {
            miAudio.PlayOneShot(miAudio.clip, volumen);
        }
    }
}