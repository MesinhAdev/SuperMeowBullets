using UnityEngine;

public class ControlScript : MonoBehaviour
{
    public KeyCode interactKey = KeyCode.E;
    public KeyCode specialKey = KeyCode.F;

    public bool IsInteracting()
    {
        return Input.GetKeyDown(interactKey);
    }

    public bool IsUsingSpecial()
    {
        return Input.GetKeyDown(specialKey);
    }
}