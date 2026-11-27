const int leftPin = 5;
const int upPin = 4;
const int rightPin = 6;
const int downPin = 7;
bool buttonState = 0;
bool buttonState1 = 0;
bool buttonState2 = 0;
bool buttonState3 = 0;
///// realize verifying corrects the code but your ardino wont just know to 
///// put it on the board unless you push it, 
///// To pick up on next is getting the joystick to work in the arduino.
void setup() {
  Serial.begin(115200);
  // delay(1000);  ///unsure if needed. transfering without.

  pinMode(leftPin, INPUT_PULLUP);
  pinMode(rightPin, INPUT_PULLUP);
  pinMode(upPin, INPUT_PULLUP);
  pinMode(downPin, INPUT_PULLUP);
  analogReadResolution(16);
}

void loop() 
{
buttonState = !digitalRead(leftPin);
buttonState1 = !digitalRead(rightPin);
buttonState2 = !digitalRead(upPin);
buttonState3 = !digitalRead(downPin);
Serial.println(buttonState);
Serial.println(buttonState1);
Serial.println(buttonState2);
Serial.println(buttonState3);
//  Serial.print(buttonState);  //send 1st message
//     Serial.print(',');            //send comma character
//     Serial.print(buttonState1);  //send 2nd message
//     Serial.print(',');            //send comma character
//     Serial.print(buttonState2);      //send 3rd message
//     Serial.print(',');            //send comma character
//     Serial.print(buttonState3);      //send 4th message
//     Serial.print('\n');  
}