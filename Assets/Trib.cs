        using System;
using UnityEngine; 
using EasyButtons;
using System.Collections.Generic;

public class Trib : MonoBehaviour
{
    public Transform startLocation;
    public Rigidbody rb;
    public List<ProxMine> mines = new List<ProxMine>();
    public List<IcePick> icePicks = new List<IcePick>();
    public LineRenderer line;
    
    public IcePick icePick;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void OnEnable()
    {
        
        transform.position = startLocation.position;
    }


    public void Update()
    {        
       /* //space to jump
        if (Input.GetKeyDown(KeyCode.Space))
        {
            rb.AddForce(Vector3.up * 10f, ForceMode.Impulse);
        }
        
        //shift to down jump
        if (Input.GetKeyDown(KeyCode.LeftShift))
        {
            rb.AddForce(Vector3.down * 10f, ForceMode.Impulse);
        }*/
        
        // tab to reset
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            Reset();
            
        }
        
        // new prox mine on click
        if (Input.GetMouseButtonDown(0))
        {
            // raytrace for ground from mouse position
            
            RaycastHit hit;
            
            Vector3 mousePos = Input.mousePosition;
            Ray ray = Camera.main.ScreenPointToRay(mousePos);
            
            
            
            
            if (Physics.Raycast(ray, out hit, 1000f))
            {
                Debug.Log("Hit ground at " + hit.point);
                ProxMine newMine = new ProxMine(Time.time, hit.point);
                mines.Add(newMine);
                Debug.Log("Placed mine at " + newMine.position + " at time " + newMine.timeSet);
                
            }
            
        
        }

        if (Input.GetMouseButtonDown(1))
        {
            
            RaycastHit hit;
            
            Vector3 mousePos = Input.mousePosition;
            Ray ray = Camera.main.ScreenPointToRay(mousePos);
            
            if (Physics.Raycast(ray, out hit, 30f))
            {
                Debug.Log("Hit ground at " + hit.point);
                IcePick newPick = new IcePick(Time.time, hit.point);
              icePick = newPick;
                Debug.Log("Placed ice pick at " + newPick.position + " at time " + newPick.timeSet);
                
            }
        }
        
        
        List<ProxMine> ToRemove = new List<ProxMine>();
        foreach (ProxMine mine in mines)
        {
            //grow til they pop ( 2 seconds, add force on explode)
            float age = Time.time - mine.timeSet;
            if (age < .05f)
            {
                float scale = Mathf.Lerp(0.5f, 2f, age / .05f);
                mine.gameObject.transform.localScale = Vector3.one * scale;
            }
            else
            {
                float d = (transform.position-mine.position).magnitude;
              
                    Vector3 forceDir = (transform.position - mine.position).normalized;
                    rb.AddExplosionForce(1000,mine.position,15);

                    ToRemove.Add(mine);
            
            }
        }
        
        foreach (ProxMine mine in ToRemove)
        {
            mines.Remove(mine);
            Destroy(mine.gameObject);
        }
        
        if(Input.GetMouseButton(1) && icePick.gameObject != null)
        {
            Vector3 forceDir = (transform.position - icePick.position);
            rb.AddForce(-forceDir*.1f*rb.linearVelocity.magnitude, ForceMode.Acceleration);
            rb.AddForce(-rb.linearVelocity*.3f, ForceMode.Acceleration);
            line.positionCount = 2;
            line.SetPosition(0, transform.position);
            line.SetPosition(1, icePick.position);
        }
        if(!Input.GetMouseButton(1) && icePick.gameObject != null)
        {
            Destroy(icePick.gameObject);
            line.positionCount = 0;
        }
        
        /*
        // while our mouse right is down raycast then pull towards it
        if (Input.GetMouseButton(1))
        {
            RaycastHit hit;
            
            Vector3 mousePos = Input.mousePosition;
            Ray ray = Camera.main.ScreenPointToRay(mousePos);




            if (Physics.Raycast(ray, out hit, 20f))
            {
                line.positionCount = 2;
                line.SetPosition(0, transform.position);
                line.SetPosition(1, hit.point);
                float d = (transform.position-hit.point).magnitude;


                Vector3 forceDir = (transform.position - hit.point);
                rb.AddForce(-forceDir*.1f*rb.linearVelocity.magnitude, ForceMode.Acceleration);
                rb.AddForce(-rb.linearVelocity*.3f, ForceMode.Acceleration);
                

            }
        }
        else
        {
           line.positionCount = 0;
        }
*/
        
        
        

    }

    public struct ProxMine
    {
        public float timeSet;
        public Vector3 position;
        public GameObject gameObject;
        public bool needsToExplode;
      
        public ProxMine(float timeSet, Vector3 position)
        {
            this.timeSet = timeSet;
            this.position = position;
            this.gameObject = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            this.gameObject.GetComponent<Collider>().enabled = false;
            this.gameObject.transform.position = position;
            this.gameObject.transform.localScale = Vector3.one * 0.5f;
            this.gameObject.GetComponent<Renderer>().material.color = Color.red;
            this.needsToExplode = false;
        }
    };

    public struct IcePick
    {
        public float timeSet;
        public Vector3 position;
        public GameObject gameObject;
        public bool needsToExplode;
      
        public IcePick(float timeSet, Vector3 position)
        {
            this.timeSet = timeSet;
            this.position = position;
            this.gameObject = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            this.gameObject.GetComponent<Collider>().enabled = false;
            this.gameObject.transform.position = position;
            this.gameObject.transform.localScale = new Vector3(0.2f,1f,0.2f);
            this.gameObject.GetComponent<Renderer>().material.color = Color.cyan;
            this.needsToExplode = false;
        }
    };

    // Update is called once per frame
    void FixedUpdate()
    {
        /*
        //slidy
        // look at velocity direction
        if (rb.linearVelocity.magnitude > 0.1f)
        {
            Vector3 lookDirection = rb.linearVelocity.normalized;
            Quaternion targetRotation = Quaternion.LookRotation(lookDirection, Vector3.up);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 2f);
        }
        
        //wasd to move
        Vector3 moveDirection = new Vector3(Input.GetAxis("Horizontal") *10, 0, Input.GetAxis("Vertical"));
        rb.AddForce(transform.TransformDirection(moveDirection * 5f), ForceMode.Acceleration);
        */
        
    }

    [Button("Reset Position")]
    public void Reset()
    {
        transform.position = startLocation.position;
        rb.linearVelocity = Vector3.one;
    }
}
