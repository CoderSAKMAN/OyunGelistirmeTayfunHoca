using UnityEngine;

public class oyuncu_harketi : MonoBehaviour
{
    void Start()
    {
        
    }

    void Update()
    {
        /*if (Input.GetKey(KeyCode.A))
        {
            transform.rotation = Quaternion.AngleAxis(-90, Vector3.up);
        }
        if (Input.GetKey(KeyCode.D))
        {
            transform.rotation = Quaternion.AngleAxis(90, Vector3.up);
        }
        if (Input.GetKey(KeyCode.W))
        {
            transform.rotation = Quaternion.AngleAxis(360, Vector3.up);
        }
        if (Input.GetKey(KeyCode.S))
        {
            transform.rotation = Quaternion.AngleAxis(-180, Vector3.up);
        }
        if (Input.GetKey(KeyCode.Space))
        {
            transform.rotation = Quaternion.AngleAxis(0, Vector3.up);
        }
        */

        if (Input.GetKey(KeyCode.A))
        {
            transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.Euler(0f, -90f, 0f), 0.05f);
        }
        if (Input.GetKey(KeyCode.D))
        {
            transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.Euler(0f, 90f, 0f), 0.05f);
        }
        if (Input.GetKey(KeyCode.W))
        {
            transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.Euler(0f, 0f, 0f), 0.05f);
        }
        if (Input.GetKey(KeyCode.S))
        {
            transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.Euler(0f, 180f, 0f), 0.05f);
        }
    }
}