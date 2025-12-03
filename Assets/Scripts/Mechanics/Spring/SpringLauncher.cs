using UnityEngine;

public class SpringLauncher : MonoBehaviour
{
    [SerializeField] private float maxPullDistance;
    [SerializeField] private float pullSpeed;
    [SerializeField] private float launchForceMultiplier;
    [SerializeField] private float springReturnSpeed;
    [SerializeField] private Transform visualPullPart;
    
    private ConfigurableJoint joint;
    private Rigidbody rb;
    private Vector3 initialLocalPosition;
    private float currentPullDistance;
    private bool isPulling;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        joint = GetComponent<ConfigurableJoint>();
        initialLocalPosition = transform.localPosition;
        
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody>();
            rb.mass = 1f;
            rb.drag = 0.5f;
            rb.angularDrag = 0.5f;
        }
        
        SetupJoint();
    }

    private void SetupJoint()
    {
        if (joint == null)
        {
            joint = gameObject.AddComponent<ConfigurableJoint>();
        }
        joint.xMotion = ConfigurableJointMotion.Locked;
        joint.yMotion = ConfigurableJointMotion.Locked;
        joint.zMotion = ConfigurableJointMotion.Limited;
        joint.angularXMotion = ConfigurableJointMotion.Locked;
        joint.angularYMotion = ConfigurableJointMotion.Locked;
        joint.angularZMotion = ConfigurableJointMotion.Locked;

        SoftJointLimit limit = new SoftJointLimit();
        limit.limit = maxPullDistance;
        joint.linearLimit = limit;

        JointDrive drive = new JointDrive();
        drive.positionSpring = springReturnSpeed;
        drive.positionDamper = 1f;
        drive.maximumForce = Mathf.Infinity;
        joint.zDrive = drive;   
        joint.anchor = Vector3.zero;
        joint.connectedAnchor = Vector3.zero;
    }

    private void Update()
    {
        HandleInput();
        UpdateVisual();
    }

    private void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.Space) && !isPulling)
        {
            StartPulling();
        }
        
        if (Input.GetKey(KeyCode.Space) && isPulling)
        {
            ContinuePulling();
        }
        
        if (Input.GetKeyUp(KeyCode.Space) && isPulling)
        {
            Launch();
        }
    }

    private void StartPulling()
    {
        isPulling = true;
        currentPullDistance = 0f;
        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }

    private void ContinuePulling()
    {
        currentPullDistance += pullSpeed * Time.deltaTime;
        currentPullDistance = Mathf.Clamp(currentPullDistance, 0f, maxPullDistance);
        
        Vector3 targetPosition = new Vector3(0f, 0f, -currentPullDistance);
        Vector3 currentPos = joint.targetPosition;
        joint.targetPosition = Vector3.Lerp(currentPos, targetPosition, Time.deltaTime * 10f);
    }

    private void UpdateVisual()
    {
        if (visualPullPart != null)
        {
            Vector3 pullOffset = new Vector3(0f, 0f, -currentPullDistance);
            visualPullPart.localPosition = pullOffset;
        }
    }

    private void Launch()
    {
        isPulling = false;

        float pullPercentage = currentPullDistance / maxPullDistance;
        float force = launchForceMultiplier * pullPercentage;

        Vector3 launchDirection = transform.forward;
        //rb.AddForce(launchDirection * force, ForceMode.Impulse);

        currentPullDistance = 0f;
        joint.targetPosition = Vector3.zero;
    }

    public void ResetLauncher()
    {
        isPulling = false;
        currentPullDistance = 0f;
        joint.targetPosition = Vector3.zero;
        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        
        if (visualPullPart != null)
        {
            visualPullPart.localPosition = Vector3.zero;
        }
    }
}