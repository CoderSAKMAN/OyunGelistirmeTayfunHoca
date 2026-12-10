using UnityEngine;

public class kamera_control : MonoBehaviour
{
    public GameObject Player;
    private Vector3 offset;
    public Camera MainCamera;

    void Start()
    {
    Player = GameObject.FindGameObjectWithTag("Player");
    offset = transform.position - Player.transform.position;
    MainCamera = this.gameObject.GetComponent<Camera>();
    }

    void Update()
    {
    MainCamera.transform.position = Player.transform.position + offset;
    }
}
