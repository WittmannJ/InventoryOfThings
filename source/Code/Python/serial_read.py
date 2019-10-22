#!/usr/bin/env python
import time
import serial

ser = serial.Serial('/dev/ttyACM0',
	baudrate=9600,
	parity=serial.PARITY_NONE,
	stopbits=serial.STOPBITS_ONE,
	bytesize=serial.EIGHTBITS,
	timeout=1	
)


while 1:
	if(ser.in_waiting > 0):
		rawbytes = ser.readline()
		stringyfied = rawbytes.decode("utf-8")
		print(stringyfied)
