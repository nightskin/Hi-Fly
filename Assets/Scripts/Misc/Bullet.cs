using UnityEngine;

public class Bullet : MonoBehaviour
{
    //Components
    [SerializeField] AudioSource sfx;
    public TrailRenderer trail;
    [SerializeField] AudioClip shootSound;
    [SerializeField] AudioClip hitSound;

    // Bullet Atttributes
    public float max_lifetime = 5;
    public int power = 10;
    public float maxSpeed = 1000;
    public bool isPowerBomb = false;

    //Physics Variables
    [HideInInspector] public Transform homingTarget = null;
    [HideInInspector] public GameObject owner = null;
    [HideInInspector] public Vector3 direction;

    Vector3 prevPosition;
    bool hadCollided;
    float lifetime = 0;


    void OnEnable()
    {
        trail.Clear();
        direction = Vector3.zero;
        hadCollided = false;
        sfx.clip = shootSound;
        sfx.Play();
        trail.emitting = true;
        prevPosition = transform.position;
        lifetime = max_lifetime;
    }
    void OnDisable()
    {
        homingTarget = null;
        trail.emitting = false;
    }

    void Update()
    {
        if(GameManager.Get().state == GameManager.GameState.GAME_PLAY)
        {
            //Basic Movement
            prevPosition = transform.position;
            if (homingTarget)
            {
                transform.position = Vector3.MoveTowards(transform.position, homingTarget.position, maxSpeed * Time.deltaTime);
            }
            else
            {
                transform.position += direction * maxSpeed * Time.deltaTime;
            }

            //If bullet has not hit something check collisions
            if (!hadCollided)
            {
                CheckCollisions();
            }
            else
            {
                if (!sfx.isPlaying)
                {
                    DeSpawn();
                }
            }

            //Destroy Bullet After A Certain Time has Past
            if (lifetime > 0)
            {
                lifetime -= Time.deltaTime;
            }
            else
            {
                DeSpawn();
            }
        }
    }
    void CheckCollisions()
    {
        if (Physics.Linecast(prevPosition, transform.position, out RaycastHit rayhit))
        {
            if (rayhit.transform.gameObject != owner)
            {
                if (rayhit.transform.tag == "Destructible")
                {
                    if(isPowerBomb) GameManager.Get().objectPool.Spawn("powerBomb", rayhit.point);
                    else GameManager.Get().objectPool.Spawn("sparks", rayhit.point);

                    Asteroid asteroid = rayhit.transform.GetComponent<Asteroid>();
                    if (asteroid)
                    {
                        asteroid.RemoveBlock(rayhit);
                    }
                    Planet planet = rayhit.transform.GetComponent<Planet>();
                    if(planet)
                    {
                        planet.RemoveBlock(rayhit);
                    }
                    hadCollided = true;
                }
                else if (rayhit.transform.tag == "Surface")
                {
                    if(isPowerBomb) GameManager.Get().objectPool.Spawn("powerBomb", rayhit.point);
                    else GameManager.Get().objectPool.Spawn("sparks", rayhit.point);
                    hadCollided = true;
                }
                else if (rayhit.transform.tag == "Enemy" || rayhit.transform.tag == "Player")
                {   
                    if(isPowerBomb) GameManager.Get().objectPool.Spawn("powerBomb", rayhit.point);
                    else
                    {
                        GameManager.Get().objectPool.Spawn("sparks", rayhit.point);
                        sfx.PlayOneShot(hitSound);
                    }

                    HealthSystem health = rayhit.transform.GetComponent<HealthSystem>();
                    if (health)
                    {
                        EnemyShip enemyShip = rayhit.transform.GetComponent<EnemyShip>();
                        if(enemyShip) StartCoroutine(enemyShip.Stun(0.25f));
                        health.TakeDamage(power);
                        if(health.IsDead())
                        {
                            if(enemyShip) enemyShip.Die();
                        }
                    }
                    hadCollided = true;
                }
                else if (rayhit.transform.tag == "Reflective")
                {
                    homingTarget = null;
                    owner = null;
                    lifetime = max_lifetime;
                    direction = Vector3.Reflect(direction, rayhit.normal);
                }
            }
        }
    }
    void DeSpawn()
    {
        gameObject.SetActive(false);
    }
}
