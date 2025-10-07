using UnityEngine;

public class PlayerCam : MonoBehaviour
{
    
    float x, y;
    public Transform oreintation;
    public float xSensitivity = 5f;
    public float ySensitivity = 5f;
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        
    }

    // Update is called once per frame
    void Update()
    {
        
        float mouseX = Input.GetAxisRaw("Mouse X") * xSensitivity * Time.deltaTime;
        float mouseY = Input.GetAxisRaw("Mouse Y") * ySensitivity * Time.deltaTime;
        
        x -= mouseY;
        y += mouseX;
        
        x = Mathf.Clamp(x, -90f, 90f);
        transform.rotation = Quaternion.Euler(x,y, 0);
        oreintation.rotation = Quaternion.Euler(0,y, 0);
        
        
    }
}
