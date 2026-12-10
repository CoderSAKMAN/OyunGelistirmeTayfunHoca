using UnityEngine;
/*
Debug.Log(Random.Range(0,101));
*/
public class rastgele_konum : MonoBehaviour
{
    [SerializeField] GameObject uretilecekNesne;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
            for (int i = 0; i<20;i++)
            {
                float randomX = Random.Range(0f,100f);
                float randomZ = Random.Range(0f,100f);
                Instantiate(uretilecekNesne, new Vector3(randomX,0.5f,randomZ),Quaternion.identity);
            }
    }
}
