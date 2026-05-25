using UnityEngine;
using UnityEngine.InputSystem;
using StarterAssets; 

public class XRToStarterAssetsBridge : MonoBehaviour
{
    public InputActionReference xrMoveAction;
    
    private StarterAssetsInputs starterInputs;

    void Start()
    {
        // Get the component from the character
        starterInputs = GetComponent<StarterAssetsInputs>();
    }

    void Update()
    {
        if (starterInputs != null && xrMoveAction != null && xrMoveAction.action != null)
        {
            Vector2 moveValue = xrMoveAction.action.ReadValue<Vector2>();
            
            starterInputs.MoveInput(moveValue);
        }
    }
}