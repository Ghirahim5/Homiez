using Unity.VisualScripting;
using UnityEngine;

public class WeaponSway : MonoBehaviour
{
    [Header("SwaySettings")]
    [SerializeField] private float smooth;
    [SerializeField] private float swayMultiplier;
    [SerializeField] private PlayerInputHandler inputHandler;
void Update()
{
    // get mouse input from PlayerInputHandler
    Vector2 rotationInput = inputHandler.RotationInput;
    float mouseX = rotationInput.x * swayMultiplier;
    float mouseY = rotationInput.y * swayMultiplier;

    // calculate target rotation
    Quaternion rotationX = Quaternion.AngleAxis(-mouseY, Vector3.right);
    Quaternion rotationY = Quaternion.AngleAxis(mouseX, Vector3.up);
    Quaternion targetRotation = rotationX * rotationY;

    // smooth rotation
    transform.localRotation = Quaternion.Slerp(transform.localRotation, targetRotation, smooth * Time.deltaTime);
}

}
