# https://github.com/micropython/micropython-lib

from umqtt.simple import MQTTClient
import config
import json
from machine import Pin
import time

lock = Pin(22, Pin.OUT, value=0)

mqtt = MQTTClient(
    client_id=config.MQTT_CLIENT_ID,
    server=config.MQTT_SERVER,
    port=getattr(config, "MQTT_PORT", 8883),
    user=getattr(config, "MQTT_USER", None),
    password=getattr(config, "MQTT_PASSWORD", None),
    ssl=getattr(config, "MQTT_SSL", True),
    ssl_params=getattr(config, "MQTT_SSL_PARAMS", {})
)

def _on_message(topic, msg):
    try:
        data = json.loads(msg)
        if data.get("granted") is True:
            print("lock is open")
            lock.value(1)
            time.sleep(3)
            lock.value(0)
        else:
            print("access denied")
    except ValueError:
        print("error: invalid json ", msg)

def connect_mqtt():
    try:
        mqtt.set_callback(_on_message)
        mqtt.connect()
        mqtt.subscribe(config.TOPIC_SUB)
        
        print("connected to MQTT broker")
        print("pub: ", config.TOPIC_PUB)
        print("sub: ", config.TOPIC_SUB)
        return True
    
    except Exception as e:
        print("error: ", e)
        return False
    
    
def publish_card(card_id):
    try:
        payload = json.dumps({"uid": card_id})
        mqtt.publish(
            config.TOPIC_PUB,
            payload.encode()
        )
        print("sent: ", payload)
        return True
    
    except Exception as e:
        print("error: ", e)
        return False
    
    
def check_mqtt():
    try:
        mqtt.check_msg()
        return True
    
    except Exception as e:
        print("error: ", e)
        return False

