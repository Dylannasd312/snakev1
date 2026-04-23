using UnityEngine;

public class Food : MonoBehaviour
{
    public int gridSize = 9;

    public void Reposition()
    {
        float x = Random.Range(-gridSize, gridSize);
        float y = Random.Range(-gridSize, gridSize);

        transform.position = new Vector2(Mathf.Round(x), Mathf.Round(y));
    }
}