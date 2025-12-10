using UnityEngine;

public class FlyScript : MonoBehaviour
{
    public float ziplamaGucu = 5f; 
    private Rigidbody2D rb;

    void Start()
    {
        
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {

        if (Input.GetMouseButtonDown(0))
        {
            
            rb.linearVelocity = Vector2.up * ziplamaGucu;
        }
    }
}