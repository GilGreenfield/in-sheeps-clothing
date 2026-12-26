using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerController : MonoBehaviour
{
    [SerializeField] int mouseRotationSpeed = 1;
    [SerializeField] float playerSpeed = 0.5f;
    [SerializeField] GameObject flashlight;
    [SerializeField] GameObject rope;
    [SerializeField] GameObject gun;
    [SerializeField] Transform bulletSpawnTransform;
    [SerializeField] float bulletFiringSpeed = 3f;
    [SerializeField] Transform muzzlePosition;
    Vector2 mouseRotation;
    Rigidbody rb;
    private bool isMouseReset = false;
    Image gunCross;
    private void Awake()
    {
        rb = gameObject.GetComponent<Rigidbody>();
        GameObject image = GameObject.Find("+");
        gunCross = image.GetComponent<Image>(); 
    }

    
    void Update()
    {

        ControlPlayersMovement();

        if (Input.GetKeyDown(KeyCode.Alpha1))
        { SelectItem("Flashlight"); }

        if (Input.GetKeyDown(KeyCode.Alpha2))
        { SelectItem("Rope"); }

        if (Input.GetKeyDown(KeyCode.Alpha3))
        { SelectItem("Gun"); }


        RotateCameraWithMouse();
            

            if (Input.GetKeyDown(KeyCode.Mouse0) && gun.activeInHierarchy)
            {
                Shoot();

            }


        }


        private void ControlPlayersMovement()
        {
            Vector3 rightLeftMovement = transform.right * Input.GetAxis("Horizontal");
            Vector3 forwardBackwardMovement = transform.forward * Input.GetAxis("Vertical");
            Vector3 playerMovement = (rightLeftMovement + forwardBackwardMovement) * playerSpeed;
            rb.MovePosition(rb.position + playerMovement);

        }



        public void RotateCameraWithMouse()
        {
        if (!isMouseReset)
        {
            ResetMouseInput(); // Properly initialize mouse input
            isMouseReset = true; // Mark as reset
            return;
        }

        mouseRotation.x += Input.GetAxis("Mouse X") * mouseRotationSpeed;
            mouseRotation.y += Input.GetAxis("Mouse Y") * mouseRotationSpeed;
            transform.localRotation = Quaternion.Euler(-mouseRotation.y, mouseRotation.x, 0);
        }


    public void SelectItem(string itemName)
        {
            bool isFlashlightSelected = (itemName == "Flashlight");

            flashlight.SetActive(isFlashlightSelected);
            rope.SetActive(itemName == "Rope");
            gun.SetActive(itemName == "Gun");
            gunCross.enabled = (itemName == "Gun");

            Debug.Log($"Selected item: {itemName}. Flashlight active: {isFlashlightSelected}");

            if (!isFlashlightSelected)
            {
                var flashlightScript = flashlight.GetComponent<FlashLight>();
                if (flashlightScript != null)
                {
                    flashlightScript.TurnOffFlashlightWhenTogglingObjects();
                }

                NotifySheepFlashlightTurnedOff();
            }
        }



        private void NotifySheepFlashlightTurnedOff()
        {
            SheepScript[] sheeps = FindObjectsOfType<SheepScript>();

            foreach (SheepScript sheep in sheeps)
            {
                if (sheep.isLitByFlashlight)
                {
                    Debug.Log($"Notifying sheep: {sheep.name} to simulate flashlight exit.");
                    sheep.OnFlashlightTurnOff();
                }
            }
        }


        public void Shoot()
        {
            if (gun.activeInHierarchy)
            {
                GameObject gunMuzzle = Resources.Load<GameObject>("Muzzle");
                GameObject bulletPreFab = Resources.Load<GameObject>("Bullet");
                Instantiate(gunMuzzle, muzzlePosition.position, transform.rotation * Quaternion.Euler(0, 270, 0));

                Vector3 bulletSpawnPosition = bulletSpawnTransform.position;

                GameObject bulletInstance = Instantiate(bulletPreFab, bulletSpawnPosition, Quaternion.Euler(0, 90, 90));

                Rigidbody bulletRB = bulletInstance.GetComponent<Rigidbody>();
                bulletRB.AddForce(transform.forward * bulletFiringSpeed, ForceMode.Impulse);
            }
            else
            { Debug.Log("Gun is disabled."); }
        }
    void ResetMouseInput()
    {
        // Initialize the rotation values to match the current rotation of the player
        Vector3 currentRotation = transform.localEulerAngles;
        mouseRotation.x = currentRotation.y; // Horizontal rotation corresponds to Y-axis
        mouseRotation.y = -currentRotation.x; // Vertical rotation corresponds to X-axis (negative)
    }
}


