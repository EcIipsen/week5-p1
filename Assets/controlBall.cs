using UnityEngine;

public class controlBall : MonoBehaviour
{
    private bool hasLaunched = false;
    private float moveSpeed =5f;
    private float movePower
    //private float launchForce =500f;
    //public force=500;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(!hasLaunched){
            float moveInput = Input.GetAxis("Horizontal");
            transform.position +=Vector3.right*moveInput*moveSpeed*Time.deltaTime;
        }
        if (!hasLaunched&&Input.GetKeyDown(KeyCode.Space)){
        Rigidbody rb = GetComponent<Rigidbody>();
        rb.AddForce(new Vector3(0.0f,0.0f,-500.0f));}
    }

   /* void OnMouseDown(){
        Rigidbody rb = GetComponent<Rigidbody>();
        rb.AddForce(new Vector3(0.0f,0.0f,-500.0f));
    }  */
}
