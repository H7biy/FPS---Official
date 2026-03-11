using UnityEngine;

public class Wo : MonoBehaviour
{
    public float speed = 80f;     // bullet speed
    public float lifeTime = 5f;   // auto destroy after 5 seconds

    private Rigidbody rb;

    public AudioSource ll;
    public AudioClip[] chuke;

    public void Start()
    {
        ll=GetComponent<AudioSource>();
    }

    // Call this to launch the bullet in a direction
    public void Launch(Vector3 direction)
    {
        rb = GetComponent<Rigidbody>();

        // Make sure Rigidbody settings are correct
        rb.isKinematic = false;
        rb.useGravity = false;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

        rb.velocity = direction * speed;

        Destroy(gameObject, lifeTime); // auto destroy
    }

    private void OnCollisionEnter(Collision collision)
    {
        // Destroy on impact
        playrandom();
        Destroy(gameObject);
    }

    public void playrandom()
    {
        int num = Random.Range(0,chuke.Length);
        ll.PlayOneShot(chuke[num]);
    }
}


