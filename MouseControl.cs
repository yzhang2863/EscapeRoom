using UnityEngine;

public class MouseControl : MonoBehaviour
{

    public GameObject menu; 

    private bool isMenuVisible;

    void Start()
    {
        isMenuVisible = menu.activeSelf;
        SetMouseVisibility(isMenuVisible);
    }

    void Update()
    {
        if (menu.activeSelf != isMenuVisible)
        {
            isMenuVisible = menu.activeSelf;
            SetMouseVisibility(isMenuVisible);
        }
    }

    void SetMouseVisibility(bool isVisible)
    {
        Cursor.visible = isVisible;
        Cursor.lockState = isVisible ? CursorLockMode.None : CursorLockMode.Locked;
    }
}