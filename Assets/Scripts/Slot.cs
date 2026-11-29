using UnityEngine;

public class Slot : MonoBehaviour
{
    public UI UI;
    public int Points = 0;
    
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
        ScoreKeeper.Add(Points);
        UI.ShowScore(ScoreKeeper.GetScore());
    }
}
