using UnityEngine;

public class balltp : MonoBehaviour
{
    public float timer;
    public GameObject Ball;
    private GameObject currentBall;

    void Start()
    {
    
        currentBall = Instantiate(Ball, transform.position, Quaternion.identity);
    }

    void Update()
    {
        timer++;

        if (timer >= 2000)
        {
            Destroy(currentBall);
            currentBall = Instantiate(Ball, transform.position, Quaternion.identity);
            timer = 0;
        }
    }
}