using UnityEngine;

public class NewPlayerScript : MonoBehaviour
{
    private float speed =5;
    public GameObject visual;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //transform.Translate(transform.forward * speed * Time.deltaTime);
        if(Input.GetKey(KeyCode.Space))
        { 
            Rotate(new Vector3(0,90,0));
        }
        else
        {
            Rotate(new Vector3(0, -90, 0));
        }
    }
    private void Rotate(Vector3 rot)
    {
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(rot), 10 * Time.deltaTime);
    }
}
