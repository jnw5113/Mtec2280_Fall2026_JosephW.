using UnityEngine;
using System.IO.Ports;
using System.Runtime.ExceptionServices;
using UnityEngine.UI;
///* Joseph Williams*///
///* Joystick_Works*//// 

public class joystick : MonoBehaviour
{
     public bool button1; 
     public bool button2;
     public bool button3;
     public bool button4;
     public bool button5;
     public bool button6;
     public bool button7;
     public bool button8;
     public bool button;
     public bool prevButton;
    public bool curButton;
    public bool prevButton1;
    public bool curButton1;
   static SerialPort _serialPort; // link to SerialPort//
   string[] sensors; /// array for all the buttons///
   public  Rigidbody moveMove; /// rigidbody connect to player.
   public bool juggle; /// toggle I dont use////
  Vector3 inputDir; /// helps the character move///
  public bool isGrounded; /// bool to help with "grounded" tag
  public float speed = 50f;
  public float hopHelp = 3;
  public bool bigBoost;
  float timmyTimer = 0f;
  float curTime; 
  float prevTime;
     
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
      
      _serialPort = new SerialPort("/dev/cu.usbserial-10",115200); /// connects to the serial port, with baud rate///
      _serialPort.Open(); /// opens the serial conection between arduino and unity
        moveMove = GetComponent<Rigidbody>(); /// connects the rigidbody to the 
      
    }

    // Update is called once per frame
    void Update()
    {
       if (_serialPort.BytesToRead > 0) // if their it's bites in the serial
        { 
        //   Debug.Log("Data recieved");  
          string cMAs =  _serialPort.ReadLine(); //// takes the serial and moves it to a string////
        //   Debug.Log(cMAs);
           string[] sensors = cMAs.Split(','); // splits the string into an array
        if(sensors.Length >= 8) /// distribute the array into individual buttons
            {
                button1 = sensors[0] == "0";
                button2 = sensors[1] == "0";
                button3 = sensors[2] == "0";
                button4 = sensors[3] == "0";
                button5 = sensors[4] == "1";
                button6 = sensors[5] == "1";
                button7 = sensors[6] == "1";
                button8 = sensors[7] == "1";

if (button1)
                {
                    // Debug.Log("Hello World");
                }
               inputDir = Direction();
if (curButton && !prevButton && isGrounded) //// to be able to jump/// yellow button
                {
                    juggle = !juggle;
                   isGrounded = false;
                   inputDir.y = 5;
                } 
                
            prevButton = curButton;
            curButton = button5;
if (curButton1 && !prevButton1 && !isGrounded) // to be able to jump in the sky//
                {
                    isGrounded = true;
                moveMove.AddForce(Vector3.up * speed * 3);
                }
                prevButton1 = curButton1;
                curButton1 = button8;
            }
              
                moveMove.linearVelocity = new Vector3(inputDir.x *hopHelp,inputDir.y,inputDir.z *hopHelp); /// speeds up the joystick movement////
        } 
 
   if (button1 || button2 || button3 || button4) /// trying to get the player to spped up once timer hits 500
        {
            curTime = timmyTimer +=2;   
            Debug.Log(timmyTimer);
            if (curTime - prevTime > 500 && !bigBoost)
            {
                hopHelp = hopHelp * 1.5f;
                bigBoost = true;
                prevTime = curTime;
            } 
    
        }         
    
    }
    Vector3 Direction() //Vector connected to a button//
    {
        Vector3 dir = Vector3.zero; 
 if (button1)
        {
        dir = dir + Vector3.back;
        }
    if (button2)
        {
         dir = dir + Vector3.forward;   
        }
        if (button3)
        {
            dir += Vector3.right;
        }
        if (button4)
        {
            dir += Vector3.left;
        }
        // dir.y = moveMove.linearVelocity.y; 
                                        
return dir;
    }
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Ground") /// assosiates "Ground with 
        {
            isGrounded = true;
        }
        
    }
    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.tag == "Ground")
        {
            isGrounded = false;
        }
    }
    
}

    
