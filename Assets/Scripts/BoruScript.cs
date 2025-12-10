using UnityEngine;

public class BoruScript : MonoBehaviour
{
    public float hiz = 3f; 

    void Update()
    {
       
        transform.Translate(Vector3.left * hiz * Time.deltaTime);
    }
}