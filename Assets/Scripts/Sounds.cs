using UnityEngine;

public class Sounds : MonoBehaviour
{
    private AudioSource audioSource;
    public AudioClip CannonClip;
    public AudioClip PegDestoryClip;
    public AudioClip PegHitClip;
    public AudioClip FireworksClip;

    public void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }
    
    public void PlayCannonSound()
    {
        audioSource.PlayOneShot(CannonClip);
    }
    
    public void PlayPegHitSound()
    {
        audioSource.PlayOneShot(PegHitClip);
    }
    
    public void PlayPegDestroySound()
    {
        audioSource.PlayOneShot(PegDestoryClip);
    }
    
    public void PlayForeworksSound()
    {
        audioSource.PlayOneShot(FireworksClip);
    }
    
}
