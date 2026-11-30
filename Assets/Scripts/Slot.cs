using UnityEngine;

public class Slot : MonoBehaviour
{
    public UI UI;
    public int Points = 0;
    public GameObject FireworksParticlePrefab;
    public Sounds Sounds;
    
    public void OnTriggerEnter2D(Collider2D ball)
    {
        if (ball.CompareTag("Ball"))
        {
            OnBallEntered(ball);
        }
    }

    private void OnBallEntered(Collider2D ball)
    {
        ScorePoints();
        SpawnParticles(ball);
        PlayFireworksSound();
    }

    private void PlayFireworksSound()
    {
        Sounds.PlayFireworksSound();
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
        ScoreKeeper.Add(Points);
        UI.ShowScore(ScoreKeeper.GetScore());
    }
}
