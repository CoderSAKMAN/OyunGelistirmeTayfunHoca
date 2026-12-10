using UnityEngine;

public class Carpisma : MonoBehaviour
{
    void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.gameObject.CompareTag("sandık"))
        {
            Debug.Log("Nesneye çarpıldı.");
        }    
    }
}
