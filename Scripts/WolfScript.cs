using UnityEngine;
using UnityEngine.SceneManagement;

public class WolfScript : MonoBehaviour
{
    private GameObject player;
    [SerializeField] private float awareToPlayerDistance = 3f;
    [SerializeField] private float approachToPlayerDistance = 1.4f;
    [SerializeField] private float TurningSpeed = 2;
    [SerializeField] private float approachSpeed = 2;
    [SerializeField] private GameObject sheepSilhouette;
    [SerializeField] private GameObject wolfModel;
    Rigidbody rb;
    private Logic logic;
    public bool wasLitByFlashlight = false;
    public bool isHooked = false;
    private bool isRevealed = false;
    public bool wasShot = false;
    Animator wolfAnimator;
    Animator sheepAnimator; 
    float deathTimer = 0;
    float deathTime = 2f;
    bool hasRoared = false;
    public int timesShot;
    int maxHealth = 3;
    bool died = false;
    bool didDamageAnimation;
    FlashLight flashlight;
    private ParticleSystem poofEffect;
    GameObject poof;
    bool hasDoneWalkAni = false;
    bool hasStartedAttacking = false;




    void Awake()
    {
        if (SceneManager.GetActiveScene().buildIndex == 1)
        { maxHealth = 1; }
        else if(SceneManager.GetActiveScene().buildIndex == 2)
        { maxHealth = 2; }
        else
        { maxHealth = 3;  }

        wolfModel = transform.Find("Forest Wolf - Grey").gameObject;
        wolfAnimator = wolfModel.GetComponent<Animator>();
        poofEffect = transform.Find("FX_Mineing").GetComponent<ParticleSystem>();
        logic = FindObjectOfType<Logic>();
        player = GameObject.FindGameObjectWithTag("Player");
        rb = gameObject.GetComponent<Rigidbody>();
        wolfModel.SetActive(false);
        flashlight = FindAnyObjectByType<FlashLight>();
        poofEffect.Stop();
        isHooked = false;
        poof = Resources.Load<GameObject>("Poof");
        sheepAnimator = transform.Find("SheepSilhouette").GetComponent<Animator>();
        hasDoneWalkAni = false;
    }


    void Update()
    {

        float distanceToPlayer = Vector3.Distance(player.transform.position, transform.position);

        if (distanceToPlayer <= 0.23f)
        {
            Destroy(gameObject);
            logic.didTheWolfAttack = true;
            Debug.Log("Wolf attacked the player!");
        }

        if (distanceToPlayer <= awareToPlayerDistance )
        {
            if (!isRevealed)
            {
                lookAtThePlayer();
            }
        }
        else
        {
            hasDoneWalkAni = false; 
        }


        if (hasStartedAttacking && !died)
        {
            ApproachPlayer(); 
        }


        if (isRevealed && !isHooked && !died)
        {

            lookAtThePlayer();

            if (!hasRoared)
            {
                wolfAnimator.SetTrigger("Spell Cast");
                hasRoared = true;

            }

            Invoke("AggressiveAttack", 1);

        }


        if (wasLitByFlashlight && !isRevealed)
        {
            poofEffect.Play(); 
            RevealWolf();
        }


        if (wasShot && !died)
        {
            
            if (!didDamageAnimation)
            {

                if (!isRevealed)
                {
                 
                    RevealWolf();
                    ResetWasShot();

                }
                else
                {
                    wolfAnimator.SetTrigger("Take Damage");
                    didDamageAnimation = true;
                    Invoke("ResetWasShot", 0.5f);

                }

            }

        }

        if (timesShot >= maxHealth && !died)
        {
            died = true;
            wolfAnimator.SetTrigger("Die");

            if (flashlight != null)
            { flashlight.isWolfAttacking = false; }

            
        }


        if (died)
        {
            deathTimer += Time.deltaTime;
            if (deathTimer >= deathTime)
            {
                Instantiate(poof, transform.position, transform.rotation);
                Destroy(gameObject);
            }
        }

    }



    void lookAtThePlayer()
    {

        if (!hasDoneWalkAni)
        {
            sheepAnimator.SetTrigger("Walk");
            hasDoneWalkAni = true;
        }

        Vector3 whereToLook = player.transform.position - transform.position;
        whereToLook.y = 0;

        Quaternion whereToLookQuant = Quaternion.LookRotation(whereToLook);
        transform.rotation = Quaternion.Slerp(transform.rotation, whereToLookQuant, TurningSpeed * Time.deltaTime);
    }

    void ApproachPlayer()
    {
        sheepAnimator.SetTrigger("Walk");
      
        transform.position = Vector3.MoveTowards(transform.position, player.transform.position, approachSpeed * Time.deltaTime);

    }

    public void RevealWolf()
    {
        if (isRevealed) return; 
        isRevealed = true;

        poofEffect.Play();

        wolfModel.SetActive(true);
        sheepSilhouette.SetActive(false);

    }

   

    void AggressiveAttack()
    {
        if (!died)
        {
            hasStartedAttacking = true;
            if (flashlight != null)
            {flashlight.isWolfAttacking = true; }
        }
    }

    private void ResetWasShot()
    {
        wasShot = false;
        didDamageAnimation = false; 
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            logic.wasAWolfCaught = true; 
        }
    }
}

