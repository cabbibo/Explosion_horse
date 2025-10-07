using UnityEngine;

public class FollowTrib : MonoBehaviour
{
    public Trib trib;
    public Vector3 offset; 
    
    Vector3 target;
    
    //use mouse rotate around trib
    float x, y;
    public float sensitivity = 5f;
 

    // Update is called once per frame
    void Update()
    {
        
        x += Input.GetAxis("Mouse X") * sensitivity;
        y -= Input.GetAxis("Mouse Y") * sensitivity;
        
        Quaternion rotation = Quaternion.Euler(y, x, 0);
        offset = rotation * new Vector3(0, 2, -5);
        target = trib.transform.position + offset;
        transform.position = Vector3.Lerp(transform.position, target, Time.deltaTime * 10f);
        
      
        transform.LookAt(trib.transform.position + trib.transform.up );
        
    }
    
    
}
