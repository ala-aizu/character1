using UnityEngine;
using UnityEngine.InputSystem;
using StarterAssets; 

public class XRToStarterAssetsBridge : MonoBehaviour
{
    [Header("XR Inputs")]
    [Tooltip("Reference to the XR joystick action (e.g., XRI LeftHand Locomotion/Move)")]
    public InputActionReference xrMoveAction;
    
    [Tooltip("Reference to the XR button for jumping (optional)")]
    public InputActionReference xrJumpAction;

    [Header("Starter Assets References")]
    private StarterAssetsInputs starterInputs;

    void Start()
    {
        // Get the component from the character
        starterInputs = GetComponent<StarterAssetsInputs>();
    }

    void Update()
    {
        if (starterInputs != null)
        {
            // 1. Handle Movement
            if (xrMoveAction != null && xrMoveAction.action != null)
            {
                Vector2 moveValue = xrMoveAction.action.ReadValue<Vector2>();
                starterInputs.MoveInput(moveValue);
            }

            // 2. Handle Jumping (If you want a button mapped to jump)
            if (xrJumpAction != null && xrJumpAction.action != null)
            {
                bool isJumping = xrJumpAction.action.IsPressed();
                starterInputs.JumpInput(isJumping);
            }
        }
    }
}