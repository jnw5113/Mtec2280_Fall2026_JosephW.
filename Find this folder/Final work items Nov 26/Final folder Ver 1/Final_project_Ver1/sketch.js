let port;
let baudRate = 115200
let sensors = [0,0,0,0];
let leftPin = 0;
let rightPin = 0; 
let upPin = 0; 
let downPin = 0;


function setup() 
{
fill(200);
createCanvas(500, 500);

   port = createSerial(); // make a new instance of the serial port

  // if we've connected to a serial port before, reopen it
  let used = usedSerialPorts();
  if (used.length > 0) 
  {
    port.open(used[0], baudRate);
  }
 
}

function draw() 
{
let inString = port.readUntil('\n');

  if (inString.length > 0) //if we received serial data...
  {
    inString = inString.trim(); // remove newline char at end of message

    let parts = inString.split(','); // split incoming string by comma

    if (parts.length === 4) //if we received 4 values...
    {        
      for (let i = 0; i < parts.length; i++) 
      {
        sensors[i] = Number(parts[i]); // convert every String value into Number
      }
      leftPin = sensors[0];
      rightPin = sensors[1];
      upPin = sensors[2];
      downPin = sensors[3];
    }

    port.clear(); // clear the buffer after reading
    //NOTE: VERY IMPORTANT TO CLEAR BUFFER each frame, otherwise old data will accumulate and cause lag
  }
  print(sensors); 
  print("helloWrld");
  print("Left Pin : " + leftPin);
  //  boolean(leftPin); 
  //  if (leftPin == 0)
  //  {
  //  print("Hello World");
  //  }
  //  else 
  //   {
  //     print("Nope");
  //   }
}

