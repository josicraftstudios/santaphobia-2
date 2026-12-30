using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.UI;

public class FPControler : MonoBehaviour
{
    [Header("Movement Settings")]
    public CharacterController controler;
    public float WalkSpeed = 6f;
    public float RunSpeed = 12f;
    public bool DisableControl;

    [Header("Look Settings")]
    public Transform camaraTarget;
    public float LookSpeed = 5f;
    public float minPitch = -80f;
    public float maxPitch = 80f;
    public bool invertY = false;

    [Header("Stamina Settings")]
    public float StaminaMax = 10;
    public float StaminaUse;
    public Slider staminaSlider;
    public Image StaminaFill;

    public float staminaGain;
    public float staminaGainWalking;
    private float Stamina;
    public bool Runing;
    public bool StaminaCut;
    



    [Header("Other Settings")]
    public float gravityMultipler = 2f;





    private bool Ruffeling;
    private GiftLogick GiftObj;
    private void Update()
    {
        Runing = false;
        HandleMovement();
        ApplyLook();

    }

    private void Start()
    {
        float Stamina = StaminaMax;
     
     }

    private void OnApplicationFocus(bool focus)
    {
        if (DisableControl)
            return;

        Cursor.lockState= CursorLockMode.Locked;
    }

    public void TeleportTo(Vector3 pos)
    {
        controler.enabled = false;
        transform.position = pos;
        controler.enabled = true;
    }

    #region move and look
    private void HandleMovement()
    {
        if (!controler)
            return;

        if (controler.isGrounded)
            velocity.y = -2f;

        Vector3 move = transform.right * moveInput.x + transform.forward * moveInput.y;

        bool torun = isRunning;

        StaminaFill.color = Color.blue;
        if (StaminaCut) {
            StaminaFill.color = Color.red;
            torun = false;
            if (Stamina > 2.5f) { StaminaCut = false; }
        }
        
        float speed = WalkSpeed;
        if (torun)
        {
            speed = RunSpeed;
            Stamina -= StaminaUse * Time.deltaTime;
            if (Stamina <= 0) { StaminaCut = true; }

        }
        else if (move == Vector3.zero) { Stamina += staminaGain * Time.deltaTime; } else
        {
            Stamina += staminaGainWalking * Time.deltaTime;
        }

        Stamina = Mathf.Min(StaminaMax, Stamina);
        staminaSlider.value = Stamina;
        
        

        if (move != Vector3.zero)
        {
            if (Ruffeling)
            {
                Ruffeling = false;
                GiftObj.StopRuffeling();
            }
            if (speed == RunSpeed) { Runing = true; }
        }

        move *= speed;

        controler.Move((move+velocity)*Time.deltaTime);
    }

    private void ApplyLook()
    {
        if (!camaraTarget)
            return;

        float delta = Time.deltaTime;
        float yaw = lookInput.x*LookSpeed*delta;
        float pitch = lookInput.y * LookSpeed * delta;

        if (invertY)
            pitch = -pitch;

        transform.Rotate(Vector3.up * yaw);
        camaraPitch = Mathf.Clamp(camaraPitch-pitch, minPitch, maxPitch);
        camaraTarget.localRotation = Quaternion.Euler(camaraPitch, 0f, 0f);
    }


    private Vector3 velocity;
    private float camaraPitch;

    private Vector2 moveInput;
    private Vector2 lookInput;
    public bool isRunning;


    private void OnMove(InputValue inputValue)
    {
        if (DisableControl)
        {
            moveInput = Vector2.zero;
            return;
        }
        moveInput = inputValue.Get<Vector2>();
    }

    private void OnLook(InputValue inputValue)
    {
        if (DisableControl)
        {
            lookInput = Vector2.zero;
            return;
        }
        lookInput = inputValue.Get<Vector2>();
    }

    private void OnSprint(InputValue inputValue)
    {
        if (DisableControl)
        {
            return;
        }
            isRunning = inputValue.isPressed;
    }
    #endregion

    #region FlashLight

    public FlashlightLightManeger FLLight;

    private void OnFlashLight(InputValue inputValue)
    {
        if (DisableControl)
            return;
      
        if (inputValue.isPressed)
        {
            FLLight.Playerupdate();
        }


    }
    #endregion

    #region Interact
    public bool Interact;
    private void OnInteract(InputValue inputValue)
    {
        if (DisableControl)
            return;

        if (inputValue.isPressed)
        {
            Interact = true;
            Invoke("InteractOff", 0.1f);
        }


    }

    private void InteractOff()
    {
        Interact = false;
    }
    #endregion

    void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Door"))
        {

            if (Interact)
            {
                Interact = false;
                Door DoorDo = other.GetComponent<Door>();
                DoorDo.DoorDoDoorStuff();
            }
        }

        if (other.CompareTag("Gift"))
        {

            if (Interact)
            {
                Interact = false;
                GiftLogick Gift = other.GetComponent<GiftLogick>();
                Gift.StartRuffeling();
                Ruffeling = true;
                GiftObj = Gift;
            }
        }

        if (other.CompareTag("Bed"))
        {

            if (Interact)
            {
                Interact = false;
                Bed bed = other.GetComponent<Bed>();
                bed.zzz();
            }
        }
    }
}
