using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class HomingTarget
{
    public Transform followTarget;
    public GameObject ui;

    public HomingTarget(Transform transform, GameObject lockUI)
    {
        followTarget = transform;
        ui = lockUI;
    }

}

public class PlayerShip : MonoBehaviour
{
    //Necessary Components
    public HealthSystem health;
    public Camera camera;
    [SerializeField] Material boostEffect;
    [SerializeField] GameObject lockUI;
    [SerializeField] RectTransform hud;
    public ParticleSystem chargeEffect;
    [SerializeField] TrailRenderer thruster;
    public  Transform bulletSpawn;
    public Transform mesh;
    public CharacterController controller;

    
    bool usingMouse = false;
    bool thrusting = false;
    float speed;
    float targetSpeed;
    Vector3 moveInput = Vector3.zero;

    [SerializeField][Min(1)] float turnSpeed = 100;
    [SerializeField] float baseSpeed = 50;
    [SerializeField] float boostSpeed = 200;
    [SerializeField] float acceleration = 10;

    //For Shooting
    List<PlayerWeapon> weapons = new List<PlayerWeapon>();
    int equipIndex =  0;

    public  Text weaponText;
    public Image reticle;
    [HideInInspector] public Vector2 reticlePosition = new Vector2(0.5f,0.5f);
    public LayerMask lockOnLayer;
    public RaycastHit lockOn;
    

    bool justDied;

    
    void Start()
    {
        justDied = false;
        Cursor.visible = false;
        mesh.GetComponent<MeshRenderer>().materials[0].SetColor("_Color", GameSettings.playerBodyColor);
        mesh.GetComponent<MeshRenderer>().materials[1].SetColor("_Color", GameSettings.playerStripeColor);

        targetSpeed = baseSpeed;
        
        weapons.Add(new ChargeBlaster());
        weapons.Add(new Raverlazer());
        weaponText.text = weapons[equipIndex].name;

        if(!camera) camera = Camera.main;
    }
    
    void FixedUpdate()
    {
        //Boosting
        if(InputManager.player.Boost.IsPressed() && thrusting)
        {
            boostEffect.SetInt("_Show", 1);
            targetSpeed = boostSpeed;
            camera.fieldOfView = Mathf.Lerp(camera.fieldOfView, 70, 10 * Time.fixedDeltaTime);
        }
        else
        {
            boostEffect.SetInt("_Show", 0);
            targetSpeed = baseSpeed;
            camera.fieldOfView = Mathf.Lerp(camera.fieldOfView, 60, 10 * Time.fixedDeltaTime);
        }
        
        //Handles acceleration
        speed = Mathf.Lerp(speed, targetSpeed, acceleration * Time.fixedDeltaTime);

        //Handles targeting
        Ray ray = Camera.main.ScreenPointToRay(reticle.rectTransform.position);
        if (Physics.SphereCast(ray, 4, out lockOn, Camera.main.farClipPlane, lockOnLayer))
        {
            reticle.color = Color.red;
            
        }
        else
        {
            reticle.color = Color.white;
        }

    }
    
    void Update()
    {
        if (health.IsAlive())
        {
            if(thrusting) ThrustControls();
            else StrafeControls();

            AutoLevel();
            ToggleThrustMode();
            HandleWeapons();
        }
        else
        {
            if(!justDied)
            {
                GameManager.Get().objectPool.Spawn("explosion", transform.position);
                mesh.gameObject.SetActive(false);
                GameManager.Get().state = GameManager.GameState.GAME_OVER;
                justDied = true;
            }

        }
    }

    void AutoLevel()
    {
        if(transform.eulerAngles.z != 0 && !InputManager.player.Steer.IsPressed() && !InputManager.player.Aim.IsPressed())
        {
            float z = Mathf.LerpAngle(transform.eulerAngles.z, 0, 5 * Time.deltaTime);
            transform.rotation = Quaternion.Euler(transform.eulerAngles.x, transform.eulerAngles.y, z);
        }
    }

    void HandleWeapons()
    {
        //Shooting
        if(InputManager.player.Shoot.WasPressedThisFrame())
        {
            weapons[equipIndex].FirePressed(this);
        }
        else if(InputManager.player.Shoot.IsPressed())
        {
            weapons[equipIndex].FireDown(this);
        }
        else if(InputManager.player.Shoot.WasReleasedThisFrame())
        {
            weapons[equipIndex].FireReleased(this);
        }

        //Swapping Weapons
        if(InputManager.player.ToggleWeapon.WasPressedThisFrame())
        {
            if(equipIndex == 0) equipIndex = 1;
            else if(equipIndex == 1) equipIndex = 0;

            weaponText.text = weapons[equipIndex].name;               
        }
    }

    void ToggleThrustMode()
    {
        if(InputManager.player.ToggleThrustMode.WasPressedThisFrame())
        {
            if(thrusting)
            {
                thrusting = false;
                thruster.emitting = false;
                camera.transform.parent = transform;
                reticle.rectTransform.anchoredPosition = Vector2.zero;
                reticlePosition = new Vector2(0.5f,0.5f);
            }
            else
            {
                thrusting = true;
                thruster.emitting = true;
                camera.transform.parent = transform.parent;
            }
        }
    }

    void StrafeControls()
    {
        //Moving
        moveInput.x = InputManager.player.Steer.ReadValue<Vector2>().x;
        moveInput.y = InputManager.player.Steer.ReadValue<Vector2>().y;
        moveInput.z = InputManager.player.Ascend_Descend.ReadValue<float>();

        if(moveInput.y > 0)
        {
            thruster.emitting = true;
        }
        else
        {
            thruster.emitting = false;
        }

        controller.Move(((transform.forward * moveInput.y) + (transform.right * moveInput.x) + (transform.up * moveInput.z)).normalized * speed * Time.deltaTime);

        //veering left and right
        float turnX = moveInput.x * -45;
        mesh.localEulerAngles = new Vector3(0,0, Mathf.LerpAngle(mesh.localEulerAngles.z,turnX, 10 * Time.deltaTime));

        //Aiming
        Vector2 look = InputManager.player.Aim.ReadValue<Vector2>();
        transform.rotation *= Quaternion.AngleAxis(look.x * turnSpeed * Time.deltaTime, Vector3.up);
        transform.rotation *= Quaternion.AngleAxis(-look.y * turnSpeed * Time.deltaTime, Vector3.right);
    }

    void ThrustControls()
    {
        controller.Move(transform.forward * speed * Time.deltaTime);
    
        //veering left and right
        float turnX = InputManager.player.Steer.ReadValue<Vector2>().x * -45;
        mesh.localEulerAngles = new Vector3(0,0,Mathf.LerpAngle(mesh.localEulerAngles.z,turnX, 10 * Time.deltaTime));

        //Steering
        Vector2 look = InputManager.player.Steer.ReadValue<Vector2>();
        transform.rotation *= Quaternion.AngleAxis(look.x * turnSpeed * Time.deltaTime, Vector3.up);
        transform.rotation *= Quaternion.AngleAxis(look.y * turnSpeed * Time.deltaTime, Vector3.right);


        if(Gamepad.current.rightStick.ReadValue().magnitude > 0)
        {
            usingMouse = false;
        }
        else if(Mouse.current.delta.ReadValue().magnitude > 0)
        {
            usingMouse = true;
        }


        //Aiming
        if(usingMouse)
        {
            reticlePosition = Mouse.current.position.ReadValue();
            reticle.rectTransform.position = reticlePosition;
        }
        else
        {
            Vector2 aimInput = InputManager.player.Aim.ReadValue<Vector2>();
            reticlePosition += aimInput * Time.deltaTime;
            reticlePosition.x = Mathf.Clamp(reticlePosition.x,0,1);
            reticlePosition.y = Mathf.Clamp(reticlePosition.y,0,1);
            reticle.rectTransform.position = camera.ViewportToScreenPoint(reticlePosition);
        }


        //Center CrossHair
        if(InputManager.player.CenterCrossHair.WasPressedThisFrame())
        {
            reticle.rectTransform.anchoredPosition = Vector2.zero;
            reticlePosition = new Vector2(0.5f,0.5f);
        }
    }

}
