using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class b : MonoBehaviour
{
    public int hp=100;
    public GameObject cube;
    public Transform pos;
    private Rigidbody rb;
    
    // Start is called before the first frame update
    void Start()
    {
        rb=GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Hazard"))
        {
            hp-=20;  
        }
        Debug.Log(hp);
        if (hp == 0)
        {
            Destroy(gameObject);
            hp = 100;
    
        }
    }
}
