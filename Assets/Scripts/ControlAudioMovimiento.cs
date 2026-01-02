using UnityEngine;

public class ControlAudioMovimiento : MonoBehaviour
{
    private AudioSource miAudioSource;
    private bool estaMoviendose = false;
    public float velocidad = 5f;

    void Start()
    {
        miAudioSource = GetComponent<AudioSource>();
        miAudioSource.loop = true;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            estaMoviendose = true;
            if (!miAudioSource.isPlaying)
            {
                miAudioSource.Play();
            }
        }

        if (Input.GetKeyDown(KeyCode.S))
        {
            estaMoviendose = false;
            miAudioSource.Stop();
        }

        if (estaMoviendose)
        {
            transform.Translate(Vector3.forward * velocidad * Time.deltaTime);
        }
    }
}
