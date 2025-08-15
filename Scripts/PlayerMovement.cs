using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerMovement : MonoBehaviour
{
   
    public float Speed = 5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float HorizontalMovement = Input.GetAxis("Horizontal");
        transform.Translate(HorizontalMovement * Time.deltaTime * Speed,0,0);

      if( transform.position.x > 10f)
        {
            transform.position = new Vector3(10f, transform.position.y, transform.position.z);
        }
      if(transform.position.x < -5.7f)
            {
                transform.position = new Vector3(-5.7f, transform.position.y, transform.position.z);
        }
       
    }

   
}


