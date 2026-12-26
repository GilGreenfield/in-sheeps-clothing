using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlashLight : MonoBehaviour
{
    [SerializeField] Light flashlight; 
    [SerializeField] Collider lightsCollider; 
    [SerializeField] int wolfAttackTime = 1;
    bool isFlashlightOn = false;
    public bool isWolfAttacking = false;
    float flashlightTimer = 0;
    GameObject wolf;
    public GameObject player;

    private void Start()
    {
        wolf = Resources.Load<GameObject>("Wolf Attack");
    }

   

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0) && gameObject.activeInHierarchy)
        {
            ToggleFlashlight();
        }

        //if (flashlight.enabled)
        //{
        //    flashlightTimer += Time.deltaTime;

        //    if (flashlightTimer > wolfAttackTime && !isWolfAttacking)
        //    {
        //        isWolfAttacking = true;
        //        flashlightTimer = 0;
        //        InstantiateWolfAttack();
        //    }
        //}
        else
        {
            flashlightTimer = 0;
        }

        if(!isFlashlightOn)
        {
            NotifySheepFlashlightTurnedOff();

        }


    }

    public void ToggleFlashlight()
    {
        isFlashlightOn = !isFlashlightOn;
        flashlight.enabled = isFlashlightOn;
        lightsCollider.enabled = isFlashlightOn;


        if (!isFlashlightOn)
        {
            NotifySheepFlashlightTurnedOff();
        }
    }

    void NotifySheepFlashlightTurnedOff()
    {
        SheepScript[] sheeps = FindObjectsOfType<SheepScript>();

        foreach (SheepScript sheep in sheeps)
        {
            if (sheep.isLitByFlashlight)
            {
                sheep.OnFlashlightTurnOff();
            }
        }
    }



    public void TurnOffFlashlightWhenTogglingObjects()
    {
        flashlight.enabled = false;
        lightsCollider.enabled = false; 
      isFlashlightOn = false;
    }

    public void InstantiateWolfAttack()
    {
        Vector3 spawnPosition = player.transform.position + player.transform.forward * 3;
        spawnPosition.y = 0f;

        Vector3 rotation = player.transform.eulerAngles + new Vector3(0, 180, 0);
        Quaternion wolfRotation = Quaternion.Euler(rotation);

        Instantiate(wolf, spawnPosition, wolfRotation);
    }
}
