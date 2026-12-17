using UnityEngine;

public class HelloWorld : MonoBehaviour
{
    public Rigidbody rb;

    public void Awake()
    {
        Debug.Log("HelloWorldAwake");
    }

    public void Start()
    {
        Debug.Log("HelloWorldStart");
        Debug.Log("Hello World");
        rb = GetComponent<Rigidbody>();
    }

    public void Update(){
        rb.velocity = new Vector3(0,0,1);
        Debug.Log("This Update Means movement in Z axis");
    }

}