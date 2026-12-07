using UnityEngine;
using System.Collections.Generic;
using UnityEngine.InputSystem;

public class platformDriver : MonoBehaviour
{
    [SerializeField] private bool isDragging;
    [SerializeField] private bool CanDrag;
    //float Scroll = Input.mouseScrollDelta;

    private SpriteRenderer spriteRenderer;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();

        if(CanDrag)
        {
            spriteRenderer.color = Color.green;
        }
        else
        {
            spriteRenderer.color = Color.white;
        }
    }

    void Update()
    {   
        if (!CanDrag) return;

            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                Vector2 mouseWorldPos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
                RaycastHit2D hit = Physics2D.Raycast(mouseWorldPos, Vector2.zero);
                
                if (hit.collider != null && hit.collider.gameObject == gameObject)
                {
                    isDragging = true;
                }
            }

            if (Mouse.current.leftButton.wasReleasedThisFrame)
            {
                isDragging = false;
            }

            if (isDragging)
            {
                transform.position = (Vector2)Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
                
                float Scroll = Mouse.current.scroll.ReadValue().y;
                
                if (Scroll != 0)
                {
                    transform.Rotate(0f, 0f,(45 * Scroll));
                }
                
            }
        }
    
}