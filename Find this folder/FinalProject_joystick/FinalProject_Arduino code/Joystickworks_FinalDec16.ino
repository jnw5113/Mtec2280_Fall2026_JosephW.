//////Electrical Computing/////

const int upPin = 4; /////2nd wire from ground (white)//////
const int downPin = 5;  /////3rd wire from ground (green)/////
const int leftPin = 6;  //4th wire (red)///
const int rightPin = 7; ///5th wire(blue)g///
const int yellowButton = 1;
const int blackButton = 2;
const int blackButtonTop = 42; ///(Top)
const int greenButton = 41; ////(top)
bool buttonState = 0; //UP Direction//
bool buttonState1 = 0; // Down Direction//
bool buttonState2 = 0; // Left Direction//
bool buttonState3 = 0; // Right Direction//
bool buttonState4 = 0; /// Yellow button ///
bool buttonState5 = 0; /// bottom black button ///
bool buttonState6 = 0; /// Top black button ///
bool buttonState7 = 0; /// Green Buttom ///
///// realize verifying corrects the code but your ardino wont just know to ///
///// put it on the board unless you push it, ////
///// To pick up on next is getting the joystick to work in the arduino./////

void setup() 
{
  Serial.begin(115200);
  // delay(1000);  ///unsure if needed. transfering without.

  pinMode(leftPin, INPUT_PULLUP);
  pinMode(rightPin, INPUT_PULLUP);
  pinMode(upPin, INPUT_PULLUP);
  pinMode(downPin, INPUT_PULLUP);
  pinMode (yellowButton, INPUT_PULLUP);
  pinMode (blackButton,INPUT_PULLUP);
  pinMode(blackButtonTop,INPUT_PULLUP);
  pinMode(greenButton,INPUT_PULLUP);
  analogReadResolution(16);
}

void loop() 
{
buttonState = !digitalRead(upPin);
buttonState1 = !digitalRead(downPin);
buttonState2 = !digitalRead(leftPin);
buttonState3 = !digitalRead(rightPin);
buttonState4 = !digitalRead(yellowButton);
buttonState5 = !digitalRead(blackButton);
buttonState6 = !digitalRead(blackButtonTop);
buttonState7 = !digitalRead(greenButton);
 Serial.print(buttonState);  //send 1st message
 Serial.print(',');            //send comma character
Serial.print(buttonState1);  //send 2nd message
Serial.print(',');            //send comma character
Serial.print(buttonState2);      //send 3rd message
Serial.print(',');            //send comma character
 Serial.print(buttonState3);      //send 4th message
 Serial.print(',');            //send comma character
 Serial.print(buttonState4);    //send 5th message
 Serial.print(',');            //send comma character
 Serial.print(buttonState5); // send 6th message
 Serial.print(',');            //send comma character
 Serial.print(buttonState6); // send 7th message
 Serial.print(',');            //send comma character
 Serial.print(buttonState7); // send 8th message
    Serial.print('\n');  
    delay(40); //// delay needed, and added from Chatgpt////. 
}