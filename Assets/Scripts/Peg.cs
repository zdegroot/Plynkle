using System.Transactions;
using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class Peg : MonoBehaviour
{
    public List<Sprite> Sprites;
    
    private SpriteRenderer spriteRenderer;
    public Sounds Sounds;
    public GameObject RingParticlePrefab;

    private int currentSpriteNumber = 0;

    public void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = Sprites[currentSpriteNumber];
    }
    
    public void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Ball"))
        {
            OnBallHit();
        }
    }

    private void OnBallHit()
    {
        if (NoMoreSprites())
        {
            Sounds.PlayPegDestroySound();
            Destroy(gameObject);
        }
        else
        {
            Sounds.PlayPegHitSound();
            ShowNextSprite();
            SpawnRingParticle();
        }
    }

    private void SpawnRingParticle()
    {
        Instantiate(RingParticlePrefab, transform.position, Quaternion.identity);
    }

    private void ShowNextSprite()
    {
        currentSpriteNumber++;
        spriteRenderer.sprite = Sprites[currentSpriteNumber];
    }

    private bool NoMoreSprites()
    {
        if (currentSpriteNumber == 2)
        {
            return true;
        }

        return false;
    }
}
