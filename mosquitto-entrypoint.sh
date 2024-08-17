#!/bin/sh

# Add or update the Mosquitto user
mosquitto_passwd -b -c /mosquitto/config/passwd admin admin

# Run the original Mosquitto entrypoint
exec mosquitto -c /mosquitto/config/mosquitto.conf