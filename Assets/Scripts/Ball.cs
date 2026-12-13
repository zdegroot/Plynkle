using UnityEngine;

public class Ball : MonoBehaviour
{
    public AudioClip PegHitClip;
    private AudioSource audioSource;
    private static bool isBallInPlay;
    
    public void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        isBallInPlay = true;
    }

    public void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Peg"))
        {
            audioSource.PlayOneShot(PegHitClip);
            audioSource.pitch = audioSource.pitch + 0.1f;
        }    
    }
    
    
    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("SlotTrigger"))
        {
            Destroy(gameObject);
        }
    }

    public static bool IsBallInPLay()
    {
        return isBallInPlay;
    }

    public void OnDestroy()
    {
        isBallInPlay = false;
    }
}
