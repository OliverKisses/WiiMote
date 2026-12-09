using UnityEngine;

public class teleport : MonoBehaviour
{
    public GameObject checkpoint;


       void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log(other.gameObject.name);

        if (other.gameObject.name == "player")
        {
            other.gameObject.transform.position = checkpoint.transform.position;
        }

    }
}
