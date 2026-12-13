using UnityEngine;

public class Slot : MonoBehaviour
{
    public int Points = 10;
    public UI UI;
    public GameObject FireworksParticlePrefab;
    public Sounds Sounds;
    
    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Ball"))
        {
            OnBallEntered(other);
        }
    }

    private void OnBallEntered(Collider2D ball)
    {
        ScorePoints();
        SpawnParticles(ball);
        PlayFireWorksSounds();
    }

    private void PlayFireWorksSounds()
    {
        Sounds.PlayForeworksSound();
    }

    private void SpawnParticles(Collider2D ball)
    {
        Vector3 particlePosition = GetParticlePosition(ball);
        Instantiate(FireworksParticlePrefab, particlePosition, Quaternion.identity);
    }

    private Vector3 GetParticlePosition(Collider2D ball)
    {
        Vector3 ballPosition = ball.transform.position;
        ballPosition.y = ballPosition.y + 0.25f;
        return ballPosition;
    }

    private void ScorePoints()
    {
        Scorekeeper.Add(Points);
        UI.ShowScore(Scorekeeper.GetScore());
    }
}
