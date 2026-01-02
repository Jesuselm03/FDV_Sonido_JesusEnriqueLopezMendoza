using UnityEngine;

public class MovimientoDoppler : MonoBehaviour
{
    public float velocidad = 20f; 

    void Update()
    {
        if (Input.GetKey(KeyCode.M))
        {
            transform.Translate(Vector3.right * velocidad * Time.deltaTime);
        }
    }
}
