using UnityEngine;
using UnityEngine.UI;

public class MYBALLS : MonoBehaviour
{
    public Text TEXT;
    public float balltime = 0;


       void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log(other);
        Debug.Log("hello");
        Debug.Log(balltime);
        if (other.gameObject.name == "Ball(Clone)")
        {
            balltime++;

            TEXT.text = balltime.ToString();
            
        }

    }
}