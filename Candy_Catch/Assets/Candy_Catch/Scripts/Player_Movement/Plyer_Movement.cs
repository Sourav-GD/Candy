using UnityEngine;

public class Plyer_Movement : MonoBehaviour
{
    public Transform Player;
    public float speed;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        speed = 10f;  
    }

    // Update is called once per frame
    void Update()
    {
       if (Input.GetKey(KeyCode.D)) 
       {
          Player.transform.position = new Vector3(transform.position.x + speed * Time.deltaTime, transform.position.y, transform.position.z); 
       }

        else if (Input.GetKey(KeyCode.A))
        {
            Player.transform.position = new Vector3(transform.position.x - speed * Time.deltaTime, transform.position.y, transform.position.z);
        }
    }
}
