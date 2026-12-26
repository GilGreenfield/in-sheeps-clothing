using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    GameObject player;
    GameObject bulletHitPrefab; 
    Logic logic;
    float distanceFromPlayer;
    [SerializeField] float maxDistanceFromPlayer = 20;
    WolfScript shotWolf;
    GameObject HitInstance;


    private void Awake()
    {
        player = FindAnyObjectByType<PlayerController>().gameObject;
        logic = FindAnyObjectByType<Logic>();
        bulletHitPrefab = Resources.Load<GameObject>("Hit");

    }

    private void Update()
    {
        distanceFromPlayer = Vector3.Distance(player.transform.position, transform.position);

        if (distanceFromPlayer >= maxDistanceFromPlayer)
        {
            Destroy(gameObject); 
        }
    }

 
    private void OnTriggerEnter(Collider other)
    {
        Vector3 hitPosition = other.transform.position - player.transform.forward * 0.13f;
        hitPosition.y = 0.2f; 

        if (other.CompareTag("Sheep"))
        {
            
            Instantiate(bulletHitPrefab, hitPosition, transform.rotation);
            Destroy(gameObject);
            Debug.Log("You shot a sheep!");
            logic.shotSheep++;

        }

        else if (other.CompareTag("Wolf"))
        {
            shotWolf = other.GetComponent<WolfScript>();
            if (shotWolf != null)
            {
                Debug.Log("You shot a wolf!");
                logic.IncrementShotWolfs();
                Destroy(gameObject);
                shotWolf.wasShot = true;
                shotWolf.timesShot++;
                Instantiate(bulletHitPrefab, hitPosition, transform.rotation);
            }

        }


    }

}
