using UnityEngine;

public class InputReader : MonoBehaviour
{    
    public event System.Action Clicked;

    private void OnMouseUpAsButton()
    {
        Clicked?.Invoke();
    }
}