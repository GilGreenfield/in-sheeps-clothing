
using System.Collections;
using UnityEngine;

public class SheepScript : MonoBehaviour
{
    [SerializeField] GameObject player;
    [SerializeField] float awareToPlayerDistance = 2;
    [SerializeField] float turningSpeed = 2;
    [SerializeField] float approachToPlayerDistance = 1.4f;
    [SerializeField] float approachSpeed = 1;
    [SerializeField] float escapeTurningSpeed = 6;
    [SerializeField] float lightTillEscapeDelay = 0.1f;
    [SerializeField] float escapeSpeed = 2;
    [SerializeField] float escapeDistance = 2;
    [SerializeField] int maxEscapeTimes = 2;
    private float distanceToPlayer;
    private bool isEscaping = false;
    private Logic logic;
    private bool wasLitByFlashlight;
    private int timesEscaped = 0;
    private Rigidbody rb;
    private Material instanceMaterial;
    private Color sillhouetteColor;
    private Animator SilhouetteAnimator;
    private Animator SheepAnimator;
    public bool isHooked = false; // Not the culprit
    public bool isLitByFlashlight = false;
    bool wasShot;
    bool didDeathAni = false;
    GameObject poof;


    void Start()
    {
        poof = Resources.Load<GameObject>("Poof"); 
        logic = FindObjectOfType<Logic>();
        rb = GetComponent<Rigidbody>();
        player = FindAnyObjectByType<PlayerController>().gameObject; 
        SkinnedMeshRenderer renderer = transform.Find("SheepSilhouette").GetComponentInChildren<SkinnedMeshRenderer>();
        renderer.material = new Material(renderer.material);
        instanceMaterial = renderer.material;

        sillhouetteColor = instanceMaterial.color;

        SheepAnimator = transform.Find("Farm Sheep").GetComponent<Animator>();
        SilhouetteAnimator = transform.Find("SheepSilhouette").GetComponent<Animator>();
    }

    void Update()
    {
        distanceToPlayer = Vector3.Distance(player.transform.position, transform.position);

        if (distanceToPlayer <= awareToPlayerDistance && !isEscaping )
        {
            if (!wasShot)
            { LookAtThePlayer(); }
        }


        //else if (distanceToPlayer <= approachToPlayerDistance && !wasLitByFlashlight )
        //{
        //    if (!wasShot)
        //    { ApproachPlayer(); }

        //}

        if (wasShot && !didDeathAni)
        {
            didDeathAni = true; 
            SilhouetteAnimator.SetTrigger("Die");
            SheepAnimator.SetTrigger("Die");
            Destroy(gameObject, 3f);
            Invoke(nameof(PlayPoofAnimation), 2.9f); 
        }


    }


    void LookAtThePlayer()
    {
        Vector3 whereToLook = player.transform.position - transform.position;
        whereToLook.y = 0;

        Quaternion whereToLookQuant = Quaternion.LookRotation(whereToLook);
        transform.rotation = Quaternion.Slerp(transform.rotation, whereToLookQuant, turningSpeed * Time.deltaTime);

        if (timesEscaped < maxEscapeTimes)
        {
            SheepAnimator.SetTrigger("Walk");
            SilhouetteAnimator.SetTrigger("Walk");
        }
    
    }

    void ApproachPlayer()
    {
        if (!isEscaping && !isHooked)
        {
            transform.position = Vector3.MoveTowards(transform.position, player.transform.position, approachSpeed * Time.deltaTime);
        }
    }

    void StartEscapeSequence()
    {
        if (timesEscaped >= maxEscapeTimes)
        {
            Debug.Log($"Sheep {name} has reached max escapes and will no longer escape.");
            return; // Do nothing if max escapes reached
        }

        timesEscaped++;
        Debug.Log($"Sheep {name} starts escape sequence. Times escaped: {timesEscaped}");

        StartCoroutine(FadeAlpha(0f, 0.3f));
        StartCoroutine(LookAwayFromThePlayerAndRun());
    }




    IEnumerator LookAwayFromThePlayerAndRun()
    {
        Vector3 awayFromPlayer = (transform.position - player.transform.position).normalized;

        float randomAngle = Random.Range(-90, 90);
        Vector3 randomAwayDirection = Quaternion.Euler(0, randomAngle, 0) * awayFromPlayer;
        randomAwayDirection.y = 0;

        Quaternion targetRotation = Quaternion.LookRotation(randomAwayDirection);

        while (Quaternion.Angle(transform.rotation, targetRotation) > 2f)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, escapeTurningSpeed * Time.deltaTime);
            yield return null;
        }
        yield return StartCoroutine(SheepEscape());
    }

    IEnumerator SheepEscape()
    {
        SheepAnimator.SetTrigger("Roll");
        SilhouetteAnimator.SetTrigger("Roll");

        Vector3 escapeDirection = transform.forward.normalized;
        float escapedDistance = 0f;

        while (escapedDistance < escapeDistance)
        {
            float step = escapeSpeed * Time.deltaTime;
            rb.MovePosition(rb.position + escapeDirection * step);
            escapedDistance += step;

            yield return null;
        }

        rb.velocity = Vector3.zero;

        // Reset state and log escape
        isEscaping = false;
        Debug.Log($"Sheep {name} completed escape. Times escaped: {timesEscaped}");
    }


    private void OnCollisionEnter(Collision collision)
    {

        if (collision.gameObject.CompareTag("Player"))
        {
            if (isHooked)
            {
                Debug.Log($"Caught 1 sheep! Total caught: ");
                logic.IncrementCaughtSheep();
                Destroy(gameObject);
            }
         
        }

    }

    private IEnumerator FadeAlpha(float targetAlpha, float duration)
    {
        float startAlpha = instanceMaterial.color.a;
        float elapsedTime = 0f;

        Debug.Log($"[FadeAlpha] Starting fade for {name}: {startAlpha} -> {targetAlpha} over {duration}s");

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;

            float newAlpha = Mathf.Lerp(startAlpha, targetAlpha, elapsedTime / duration);
            sillhouetteColor.a = newAlpha;
            instanceMaterial.color = sillhouetteColor;

            yield return null;
        }

        sillhouetteColor.a = targetAlpha;
        instanceMaterial.color = sillhouetteColor;

        Debug.Log($"[FadeAlpha] Completed fade for {name}. Final Alpha: {targetAlpha}");
    }


    public void OnFlashlightTurnOff()
    {
        isLitByFlashlight = false;

        StartCoroutine(FadeAlpha(1f, 0.2f)); // Fade back to opaque
    }

    private void PlayPoofAnimation()
    {
        Instantiate(poof, transform.position, transform.rotation);

    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("FlashlightCollider"))
        {
            wasLitByFlashlight = true;

            Debug.Log($"Flashlight triggered on sheep: {name}");

            // If max escapes reached, only fade in (reveal)
            if (timesEscaped >= maxEscapeTimes)
            {
                StartCoroutine(FadeAlpha(0f, 0.3f)); // Fade to reveal
                return; // Exit here, no escape logic
            }

            if (!isEscaping)
            {
                isLitByFlashlight = true;
                isEscaping = true; // Prevent further triggers until escape is completed

                // Start fade-out and escape sequence
                StartCoroutine(FadeAlpha(0f, 0.3f));

                if (timesEscaped <= maxEscapeTimes)
                {
                    Invoke(nameof(StartEscapeSequence), lightTillEscapeDelay);
                }
            }
        }


        if (other.gameObject.CompareTag("bullet"))
        {
            wasShot = true;
        }

    }



    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("FlashlightCollider"))
        {
            Debug.Log($"Flashlight exited: Trigger activated for sheep: {name}");

            // Reset light state
            isLitByFlashlight = false;

            // Always fade back to opaque
            StartCoroutine(FadeAlpha(1f, 0.2f));
        }
    }

}
