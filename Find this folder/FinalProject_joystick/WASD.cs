using UnityEngine;

public class WASD : MonoBehaviour
{
    Vector3 inputDir; 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        inputDir = Direction();
        Debug.Log("player input: " + inputDir);
    }

    Vector3 Direction()
    {
        Vector3 dir = Vector3.zero;
        if (Input.GetKey(KeyCode.W))
        {
            dir = dir + Vector3.back;
        }

        else if (Input.GetKey(KeyCode.S))
        {
            dir = dir + Vector3.forward;
        }
        if(Input.GetKey(KeyCode.A))
        {
            dir += Vector3.left;
        }
        else if(Input.GetKey(KeyCode.D))
        {
            dir += Vector3.right;
        }

        return Vector3.zero;
    }
}
