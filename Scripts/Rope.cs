using UnityEngine;

public class Rope : MonoBehaviour
{
   
    [SerializeField] LineRenderer lineRenderer;
    bool isReturning;
    bool isDocked;
    bool enemyWasHooked;
    float hookDistance;
    [SerializeField] float hookSpeed = 1500.0f;
    [SerializeField] float maxHookDistance = 1.1f;
    [SerializeField] float returnSpeed = 4f;
    Rigidbody rb;
    [SerializeField] Transform fatherHookObject;
    GameObject caughtAnimal;
    bool isHooking = false; 
    

    private void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
        isReturning = false;
        isDocked = true;
        enemyWasHooked = false;
        hookDistance = 0;
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        hookDistance = Vector3.Distance(fatherHookObject.position, transform.position);

        if (Input.GetKeyDown(KeyCode.Mouse0) && gameObject.activeInHierarchy)
        {
            StartHooking();
        }

        if (hookDistance > maxHookDistance && !isReturning)
        {
            if (enemyWasHooked)
            {
                rb.isKinematic = true; 
            }
            else
            {
                rb.velocity = Vector3.zero;
            }

            Invoke("StartReturnHook", 0.1f); 
        }

        if (isReturning && hookDistance < 0.2f)
        {
            DockHook();
        }

        // LineRenderer Updates
        lineRenderer.SetPosition(0, fatherHookObject.position);
        lineRenderer.SetPosition(1, transform.position);
    }


    private void FixedUpdate()
    {
        if (isReturning && !isDocked)
        {
            ReturnHook(transform);
        }

        if (caughtAnimal != null)
        {
            ReturnHook(caughtAnimal.transform);
        }

    }


    public void StartHooking()
    {
        isDocked = false;
        rb.isKinematic = false;
        rb.AddForce(transform.forward * hookSpeed, ForceMode.Impulse);
    }

    private void StartReturnHook()
    {
        isReturning = true;
        rb.isKinematic = true; 
    }


    private void ReturnHook(Transform hookedObject)
    {
        if (hookedObject.CompareTag("Wolf") || hookedObject.CompareTag("Sheep"))
        {
            Vector3 edgeOfTheRope = transform.position;
            edgeOfTheRope.y = 0; 
            float step = returnSpeed * Time.fixedDeltaTime;
            hookedObject.position = Vector3.MoveTowards(edgeOfTheRope, fatherHookObject.position, step);
        }
        else
        {
            float step = returnSpeed * Time.fixedDeltaTime;
            hookedObject.position = Vector3.MoveTowards(hookedObject.position, fatherHookObject.position, step);
        }

    }

    private void DockHook()
    {
        isDocked = true;
        isReturning = false;
        isHooking = false;
        rb.isKinematic = true;
        transform.position = fatherHookObject.position;
    }



    private void OnTriggerEnter(Collider other)
    {
        if (!isHooking)
        {
            if (other.CompareTag("Sheep"))
            {
                other.GetComponent<SheepScript>().isHooked = true;
                returnSpeed = 5f;
                Debug.Log("I caught a SHEEP");
                Debug.Log($"Triggered with: {other.name} ({other.tag})");
                caughtAnimal = other.gameObject;
                isHooking = true; 


            }

            if (other.CompareTag("Wolf"))
            {
                isHooking = true; 
                other.GetComponent<WolfScript>().isHooked = true;
                returnSpeed = 5f;
                Debug.Log("I caught a WOLF");
                Debug.Log($"Triggered with: {other.name} ({other.tag})");
                caughtAnimal = other.gameObject;

            }
        }

    }




}