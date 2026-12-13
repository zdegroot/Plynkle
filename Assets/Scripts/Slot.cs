using UnityEngine;

public class Slot : MonoBehaviour
{
    public int Points = 10;
    public UI UI;
    
    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Ball"))
        {
            OnBallEntered(other);
        }
    }

    private void OnBallEntered(Collider2D other)
    {
        ScorePoints();
    }

    private void ScorePoints()
    {
        Scorekeeper.Add(Points);
        UI.ShowScore(Scorekeeper.GetScore());
    }
}
