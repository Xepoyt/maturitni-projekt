using UnityEngine;
using UnityEngine.Audio;

public class VodaSound : MonoBehaviour
{
    public AudioResource VodaZvuk;

    void Start()
    {
        gameObject.GetComponent<AudioSource>().resource = VodaZvuk;
        gameObject.GetComponent<AudioSource>().Play();
    }
}
