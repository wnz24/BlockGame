using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BoxMovement : MonoBehaviour
{
    public float speed = 5f;
    public float tiltForce = 4f;
    public int damage = 1;

    void Update()
    {
        transform.Translate(Vector3.down * Time.deltaTime * speed);

        if (transform.position.y <= -6f)
        {
            Destroy(gameObject);
        }
       
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            StartCoroutine(HitReaction());
        }
    }

    IEnumerator HitReaction()
    {
        Debug.Log("Player hit! Slowing down...");
        ScoreManager.instance.LoseLife(damage);

        // Apply torque for visual effect
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb)
        {
            rb.AddTorque(new Vector3(tiltForce, 0, 0), ForceMode.Impulse);
        }

        // Slow down time immediately
        Time.timeScale = 0.2f;

        // Wait in *real time*, unaffected by timeScale
        yield return new WaitForSecondsRealtime(1f);

        // Destroy after slow-mo
        Destroy(gameObject);

        // Restore normal time
        Time.timeScale = 1f;
        Debug.Log("Resuming game...");
    }
   
}
