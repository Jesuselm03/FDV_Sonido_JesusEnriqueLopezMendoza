using UnityEngine;

public class SonidoColision : MonoBehaviour
{
    private AudioSource miAudio;

    void Start()
    {
        miAudio = GetComponent<AudioSource>();
    }

    void OnCollisionEnter(Collision collision)
    {
        miAudio.Play();
    }
}
