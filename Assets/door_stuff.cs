using UnityEngine;
using UnityEngine.UI;
public class door_stuff : MonoBehaviour
{
   public GameObject Door;
   public Button Button;

   public void NoMoreDoor()
   {
	Destroy (Door);
	Button.image.color = Color.red;
   }
}
