using UnityEngine;

public class Roller : MonoBehaviour
{
    [SerializeField] private Vector3 rotationAxis = Vector3.up;
    [SerializeField] private float rotationSpeed = 100f;
    [SerializeField] private bool rotateClockwise = true;
    
    private void Update()
    {
        float direction = rotateClockwise ? 1f : -1f;
        float rotationAmount = rotationSpeed * direction * Time.deltaTime;
        
        transform.Rotate(rotationAxis, rotationAmount);
    }
    
    public void SetRotationSpeed(float newSpeed)
    {
        rotationSpeed = newSpeed;
    }
    
    public void SetRotationDirection(bool clockwise)
    {
        rotateClockwise = clockwise;
    }
    
    public void ToggleRotationDirection()
    {
        rotateClockwise = !rotateClockwise;
    }
    
    public void StopRotation()
    {
        rotationSpeed = 0f;
    }
    
    public void StartRotation(float speed)
    {
        rotationSpeed = speed;
    }
}