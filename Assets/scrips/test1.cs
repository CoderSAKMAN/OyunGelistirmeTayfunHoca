using UnityEngine;

public class test1 : MonoBehaviour
{
   public int altin = 0;
   public int gumus = 0;
   public int tas = 0;
   public int bronz = 0;
   void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.gameObject.CompareTag("sandık"))
        {
            Debug.Log("Nesneye çarpıldı.");
        }
        
        else if (collision.collider.gameObject.CompareTag("altin"))
        {
            altin += 1;
            Debug.Log("altin:"+ altin);
        }

        else if (collision.collider.gameObject.CompareTag("gumus"))
        {
            gumus += 1;
            Debug.Log("gumus:"+ gumus);
        }
        else if (collision.collider.gameObject.CompareTag("tas"))
        {
            tas += 1;
            Debug.Log("tas:"+ tas);
        }
        else if (collision.collider.gameObject.CompareTag("bronz"))
        {
            bronz += 1;
            Debug.Log("bronz:" + bronz);
        }     
    }
}
