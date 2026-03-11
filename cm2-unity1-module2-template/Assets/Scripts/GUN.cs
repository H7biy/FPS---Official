using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[RequireComponent(typeof (AudioSource))]
public class GUN : MonoBehaviour
{
    public GameObject projectilePrefab;
    public Transform firePoint;  // drag FirePoint here
    public float fireForce = 80f; // bullet speed
    public float fireRate = 10f;  // bullets per second
    public KeyCode e = KeyCode.E;
    public AudioClip Pp;
    public AudioClip fun; 

    private float nextTimeToFire = 0f;
    private AudioSource ll;

    void Start()
    {
        ll= GetComponent<AudioSource>();
    }

    void Update()
    {
        if ((Input.GetButton("Fire1") ||  Input.GetKey(e)) && Time.time >= nextTimeToFire)
        {
            nextTimeToFire = Time.time + 1f / fireRate;
            ll.PlayOneShot(Pp);
            ll.PlayOneShot(fun);
            Shoot();
        }
    }

    void Shoot()
    {
        GameObject projectile = Instantiate(projectilePrefab, firePoint.position, firePoint.rotation);
        projectile.GetComponent<Wo>().Launch(firePoint.forward);
        Debug.DrawRay(firePoint.position, firePoint.forward * 5f, Color.red, 2f);

    }
}