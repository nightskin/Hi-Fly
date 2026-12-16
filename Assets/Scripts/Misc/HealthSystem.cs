using UnityEngine;
using UnityEngine.UI;

public class HealthSystem : MonoBehaviour
{
    [SerializeField] Slider healthBar;
    [SerializeField] Text text;
    [SerializeField] int maxHP = 100;
    [SerializeField] Material[] hitMaterials;
    
    public int hp;
    bool flickering = false;
    float flickerTimer;
    float damageFlicker = 0.05f;

    MeshRenderer meshRenderer;
    Material[] defaultMaterials;

    void Start()
    {
        meshRenderer = GetComponent<MeshRenderer>();
        defaultMaterials = meshRenderer.materials;
    }

    void OnEnable()
    {
        hp = maxHP;
        if(healthBar)
        {
            healthBar.wholeNumbers = true;
            healthBar.maxValue = maxHP;
            healthBar.minValue = 0;
            healthBar.value = hp;
        }
        if (text)
        {
            text.text = hp.ToString() + "/" + maxHP.ToString();
        }
    }

    void Update()
    {
        if(flickering)
        {
            if(flickerTimer > 0)
            {
                flickerTimer -= Time.deltaTime;
            }
            else
            {
                meshRenderer.materials = defaultMaterials;
                flickering = false;
            }
        }
    }
    
    public int CurrentHP()
    {
        return hp;
    }

    public int MaxHP()
    {
        return maxHP;
    }

    public void IncreaseMaxHP(int amount)
    {
        maxHP += amount;
        Heal(MaxHP());

        if (healthBar)
        {
            healthBar.value = hp;
        }
        if (text)
        {
            text.text = hp.ToString() + "/" + maxHP.ToString();
        }
    }

    public void TakeDamage(int amount)
    {
        hp -= amount;
        if(hp < 0) 
        {
            hp = 0;
        }

        if(healthBar)
        {
            healthBar.value = hp;
        }
        if (text)
        {
            text.text = hp.ToString() + "/" + maxHP.ToString();
        }

        meshRenderer.materials = hitMaterials;        
        flickerTimer = damageFlicker;
        flickering = true;
    }

    public void Heal(int amount)
    {
        hp += amount;
        if(hp > maxHP)
        {
            hp = maxHP;
        }

        if (healthBar)
        {
            healthBar.value = hp;
        }
        if (text)
        {
            text.text = hp.ToString() + "/" + maxHP.ToString();
        }
    }

    public bool HasBeenHitOnce()
    {
        return hp < maxHP;
    }

    public bool IsAlive()
    {
        return hp > 0;
    }

    public bool IsDead()
    {
        return hp <= 0;
    }
}
