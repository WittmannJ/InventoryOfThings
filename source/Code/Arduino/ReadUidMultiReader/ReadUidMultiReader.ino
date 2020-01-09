/**
   --------------------------------------------------------------------------------------------------------------------
   Example sketch/program showing how to read data from more than one PICC to serial.
   --------------------------------------------------------------------------------------------------------------------
   This is a MFRC522 library example; for further details and other examples see: https://github.com/miguelbalboa/rfid

   Example sketch/program showing how to read data from more than one PICC (that is: a RFID Tag or Card) using a
   MFRC522 based RFID Reader on the Arduino SPI interface.

   Warning: This may not work! Multiple devices at one SPI are difficult and cause many trouble!! Engineering skill
            and knowledge are required!

   @license Released into the public domain.

   Typical pin layout used:
   -----------------------------------------------------------------------------------------
               MFRC522      Arduino       Arduino   Arduino    Arduino          Arduino
               Reader/PCD   Uno/101       Mega      Nano v3    Leonardo/Micro   Pro Micro
   Signal      Pin          Pin           Pin       Pin        Pin              Pin
   -----------------------------------------------------------------------------------------
   RST/Reset   RST          9             5         D9         RESET/ICSP-5     RST
   SPI SS 1    SDA(SS)      ** custom, take a unused pin, only HIGH/LOW required *
   SPI SS 2    SDA(SS)      ** custom, take a unused pin, only HIGH/LOW required *
   SPI MOSI    MOSI         11 / ICSP-4   51        D11        ICSP-4           16
   SPI MISO    MISO         12 / ICSP-1   50        D12        ICSP-1           14
   SPI SCK     SCK          13 / ICSP-3   52        D13        ICSP-3           15

*/

#include <SPI.h>
#include <MFRC522.h>

#define RST_PIN         9          // 22 for ESP32, 9 for Arudino Uno
#define SS_1_PIN        10         // 21 for ESP32, 10 for Arduino Uno
#define SS_2_PIN        8          // Configurable, take a unused pin, only HIGH/LOW required, must be diffrent to SS 1

#define NR_OF_READERS   1

uint32_t lastScannedRfidTagId = 0;
unsigned long timeInMillisOfLastSuccessfulScan;

//byte ssPins[] = {SS_1_PIN, SS_2_PIN};

MFRC522 mfrc522 = MFRC522(SS_1_PIN, RST_PIN);   // Create MFRC522 instance.

/**
   Initialize.
*/

union ArrayToInteger {
  byte array[4];
  uint32_t integer;
};
void setup() {
  timeInMillisOfLastSuccessfulScan = millis();

  Serial.begin(115200); // Initialize serial communications with the PC
  while (!Serial);    // Do nothing if no serial port is opened (added for Arduinos based on ATMEGA32U4)

  SPI.begin();        // Init SPI bus
  //0F E8 56 8E

  //for (uint8_t reader = 0; reader < NR_OF_READERS; reader++) {
  mfrc522.PCD_Init(); // Init each MFRC522 card
  //Serial.print(F("Reader "));
  //Serial.print(reader);
  //Serial.print(F(": "));
  mfrc522.PCD_DumpVersionToSerial();
  //}
}

void sendRfidTagIdToNetCoreApp(uint32_t scannedRfidTagId){
  for(int i = 0; i < 1; i++){
    Serial.println(scannedRfidTagId);
    Serial.println();
  }  
}

void dump_byte_array(byte *buffer, byte bufferSize) {
  ArrayToInteger converter; //Create a converter
  for (byte i = 0; i < bufferSize; i++) {
    converter.array[i] = buffer[i];
  }
  uint32_t scannedRfidTagId = converter.integer;
  unsigned long currentTimeInMillis = millis();  
  // i want to check if the currentScanned Rfid has the same value as the lastScannedRfid
  // if that is the case then I want to do nothing
  // except if some time has passed (error prevention if someone was stupid enough to place the card on the scanner
  // before the system was ready
  // but i want to avoid that you have to wait for x amount of seconds for the scan to work everytime you restart the 
  // MCU
  unsigned long timeSinceLastScan = currentTimeInMillis - timeInMillisOfLastSuccessfulScan;
  if(scannedRfidTagId == lastScannedRfidTagId && timeSinceLastScan <= 1000){    
    //do noting
  } else {
    sendRfidTagIdToNetCoreApp(scannedRfidTagId);
    //Serial.println(scannedRfidTagId);
    //Serial.println();
    lastScannedRfidTagId = scannedRfidTagId;
    timeInMillisOfLastSuccessfulScan = millis();
  }  
}

/**
   Main loop.
*/
void loop() {

  //for (uint8_t reader = 0; reader < NR_OF_READERS; reader++) {
  // Look for new cards

  if (mfrc522.PICC_IsNewCardPresent() && mfrc522.PICC_ReadCardSerial()) {
    //Serial.print(F("Reader "));
    //Serial.print(reader);
    // Show some details of the PICC (that is: the tag/card)
    //Serial.print(F("Card UID:"));
    //Serial.println("this is the size of the uid in byte" + (int)mfrc522[reader].uid.size);
    dump_byte_array(mfrc522.uid.uidByte, mfrc522.uid.size);
    
    //Serial.print(F("PICC type: "));
    MFRC522::PICC_Type piccType = mfrc522.PICC_GetType(mfrc522.uid.sak);
    //Serial.println(mfrc522[reader].PICC_GetTypeName(piccType));

    // Halt PICC
    mfrc522.PICC_HaltA();
    // Stop encryption on PCD
    mfrc522.PCD_StopCrypto1();
  } //if (mfrc522[reader].PICC_IsNewC
} //for(uint8_t reader


/**
   Helper routine to dump a byte array as hex values to Serial.
*/
void dump_byte_array_old(byte *buffer, byte bufferSize) {
  for (byte i = 0; i < bufferSize; i++) {
    Serial.print(buffer[i] < 0x10 ? " 0" : " ");
    Serial.print(buffer[i], HEX);
    Serial.println(i);
    //Serial.print(buffer[i], DEC);
  }
  Serial.println();

}

void dump_byte_array_old2(byte *buffer, byte bufferSize) {
  for (byte i = 0; i < bufferSize; i++) {
    Serial.write(buffer[i]);
  }
}

void dump_byte_array_old3(byte *buffer, byte bufferSize) {
  for (byte i = 0; i < bufferSize; i++) {
    uint8_t byte2send = buffer[i];
    Serial.write(byte2send);
  }
  Serial.println();
  //Serial.write(buffer, bufferSize);
  //Serial.println(buffer);
}
