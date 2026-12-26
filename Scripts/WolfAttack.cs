using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class WolfAttack : MonoBehaviour
{
    private GameObject player;
    [SerializeField] float TurningSpeed = 2;
    [SerializeField] float approachSpeed = 2;
    Logic logic;
    Animator wolfAnimator;


    void Start()
    {
        wolfAnimator = GetComponentInChildren<Animator>();
        player = GameObject.FindGameObjectWithTag("Player");
        logic = FindFirstObjectByType<Logic>();
        wolfAnimator.SetBool("Run", true);

    }

    void Update()
    {
        float distanceToPlayer = Vector3.Distance(player.transform.position, transform.position);

        if (distanceToPlayer <= 0.4f)
        {
            Destroy(gameObject);
            logic.didTheWolfAttack = true;

        }

            lookAtThePlayer();
            Approachplayer();
    }

    void lookAtThePlayer()
    {

        {
            Vector3 whereToLook = player.transform.position - transform.position;
            whereToLook.y = 0;

            Quaternion whereToLookQuant = Quaternion.LookRotation(whereToLook);

            transform.rotation = Quaternion.Slerp(transform.rotation, whereToLookQuant, TurningSpeed * Time.deltaTime);
        }


    }
    void Approachplayer()
    {
        transform.position = Vector3.MoveTowards(transform.position, player.transform.position, approachSpeed * Time.deltaTime);
    }

   

 

}
