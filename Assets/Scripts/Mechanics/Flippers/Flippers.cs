using UnityEngine;

public class Flippers : MonoBehaviour
{
    [SerializeField] private bool useInputManager = false;
    [SerializeField] private string inputName;
    
    [Space]
    [SerializeField] private bool isLeftFlipper = false;
    [SerializeField] private bool isRightFlipper = false;
    
    [Space]
    [SerializeField] private AudioClip flipSound;
    
    private HingeJoint hinge;
    private AudioSource audioSource;
    private bool isTouched = false;
    private bool isPaused = false;
    private bool isActive = true;
    
    private void Awake()
    {
        Physics.IgnoreLayerCollision(8, 9, true);
        Physics.IgnoreLayerCollision(10, 9, true);
        Physics.IgnoreLayerCollision(11, 9, true);
        Physics.IgnoreLayerCollision(12, 9, true);
        Physics.IgnoreLayerCollision(13, 9, true);
        Physics.IgnoreLayerCollision(0, 9, true);
        
        audioSource = GetComponent<AudioSource>();
    }
    
    private void Start()
    {
        hinge = GetComponent<HingeJoint>();
    }
    
    private void Update()
    {
        if (!isActive) return;
        
        var hingeSpring = hinge.spring;
        hingeSpring.spring = Random.Range(1.99f, 2.01f);
        hinge.spring = hingeSpring;
        
        HandleTouchInput();
        HandleKeyboardInput();
    }
    
    private void HandleTouchInput()
    {
        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch touch = Input.GetTouch(i);
            Vector2 touchPos = touch.position;
            
            if (touch.phase == TouchPhase.Began)
            {
                if (ShouldActivateFlipper(touchPos))
                {
                    PlayFlipSound();
                    isTouched = true;
                }
            }
            else if (touch.phase == TouchPhase.Ended)
            {
                isTouched = false;
            }
        }
    }
    
    private void HandleKeyboardInput()
    {
        if (useInputManager)
        {
            if (Input.GetAxisRaw(inputName) > 0.4f)
            {
                ActivateMotor();
            }
            else
            {
                DeactivateMotor();
            }
        }
        else
        {
            if (Input.GetKey(inputName) || isTouched)
            {
                ActivateMotor();
            }
            else
            {
                DeactivateMotor();
            }
            
            if (Input.GetKeyDown(inputName))
            {
                PlayFlipSound();
            }
        }
    }
    
    private bool ShouldActivateFlipper(Vector2 touchPosition)
    {
        bool rightSide = isRightFlipper && 
                        touchPosition.x > Screen.width * 0.5f && 
                        touchPosition.y < Screen.height * 0.6f;
                        
        bool leftSide = isLeftFlipper && 
                       touchPosition.x < Screen.width * 0.5f && 
                       touchPosition.y < Screen.height * 0.6f;
        
        return rightSide || leftSide;
    }
    
    private void ActivateMotor()
    {
        hinge.useMotor = true;
    }
    
    private void DeactivateMotor()
    {
        hinge.useMotor = false;
    }
    
    private void PlayFlipSound()
    {
        if (flipSound != null && audioSource != null)
        {
            audioSource.volume = 1;
            audioSource.PlayOneShot(flipSound);
        }
    }
    
    public void SetActive(bool active)
    {
        isActive = active;
        if (!active) DeactivateMotor();
    }
    
    public void Pause(bool pause)
    {
        isPaused = pause;
        SetActive(!pause);
    }
    
    public void SimulateFlip()
    {
        PlayFlipSound();
        isTouched = true;
    }
    
    public void StopFlip()
    {
        isTouched = false;
    }
}