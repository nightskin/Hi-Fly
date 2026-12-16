using UnityEngine;

public abstract class PlayerWeapon
{
    public string name;
    public int power = 1;

    public abstract void FirePressed(PlayerShip player);
    public abstract void FireDown(PlayerShip player);
    public abstract void FireReleased(PlayerShip player);


}


public class Raverlazer : PlayerWeapon
{
    Lazer lazer;

    public Raverlazer()
    {
        name = "RAVER LAZER";
    }

    public override void FirePressed(PlayerShip player)
    {
        if (!lazer)
        {
            lazer = GameManager.Get().objectPool.Spawn("lazer", Vector3.zero).GetComponent<Lazer>();
            lazer.owner = player.mesh.gameObject;

            Ray ray = Camera.main.ScreenPointToRay(player.reticle.rectTransform.position);
            if (Physics.Raycast(ray, out RaycastHit hit, Camera.main.farClipPlane, player.lockOnLayer))
            {
                lazer.direction = (hit.point - lazer.origin).normalized;
            }
            else
            {
                lazer.direction = ray.direction;
            }
        }
    }

    public override void FireDown(PlayerShip player)
    {
        if (lazer)
        {
            if (player.lockOn.collider)
            {
                lazer.direction = (player.lockOn.point - lazer.origin).normalized;
            }
            else
            {
                Ray ray = Camera.main.ScreenPointToRay(player.reticle.rectTransform.position);
                if (Physics.Raycast(ray, out RaycastHit hit, Camera.main.farClipPlane))
                {
                    if (hit.transform.tag != "Player")
                    {
                        lazer.direction = (hit.point - lazer.origin).normalized;
                    }
                }
                else
                {
                    lazer.direction = ray.direction;
                }
            }
        }
    }

    public override void FireReleased(PlayerShip player)
    {
        if (lazer)
        {
            lazer.GetComponent<Lazer>().endFire = true;
            lazer = null;
        }
    }

}

public class ChargeBlaster : PlayerWeapon
{ 
    float chargeAmount = 0;

    public ChargeBlaster()
    {
        name = "CHARGE BLASTER";
    }


    public override void FirePressed(PlayerShip player)
    {
        player.chargeEffect.gameObject.SetActive(true);
    }

    public override void FireDown(PlayerShip player)
    {
        chargeAmount += Time.deltaTime;
    }

    public override void FireReleased(PlayerShip player)
    {
        //Initialize Bullet
        GameObject obj = GameManager.Get().objectPool.Spawn("bullet", player.bulletSpawn.position);
        if (obj)
        {
            Bullet b = obj.GetComponent<Bullet>();
            b.owner = player.mesh.gameObject;

            if(chargeAmount >= 1)
            {
                b.isPowerBomb = true;
            }
            else
            {
                b.isPowerBomb = false;
            }

            if (player.lockOn.collider)
            {
                b.homingTarget = player.lockOn.collider.transform;
            }
            else
            {
                Ray ray = Camera.main.ScreenPointToRay(player.reticle.rectTransform.position);
                if (Physics.Raycast(ray, out RaycastHit hit))
                {
                    if (hit.transform.gameObject == b.owner)
                    {
                        b.direction = ray.direction;
                    }
                    else
                    {
                        b.direction = (hit.point - player.bulletSpawn.position).normalized;
                    }
                }
                else
                {
                    b.direction = ray.direction;
                }
            }
            chargeAmount = 0;
        }
        player.chargeEffect.gameObject.SetActive(false);
    }

}

