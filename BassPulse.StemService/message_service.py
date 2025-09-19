import pika
import json
import logging
import os
from typing import Callable, Optional, Dict, Any
import threading
import time

logger = logging.getLogger(__name__)

class MessageService:
    """
    RabbitMQ message service for consuming and publishing messages
    """
    
    def __init__(self, host: str = 'localhost', port: int = 5672, 
                 username: str = 'guest', password: str = 'guest',
                 input_queue: str = 'input_queue', output_queue: str = 'output_queue',
                 vhost: str = None):
        """
        Initialize the message service with RabbitMQ connection parameters
        
        Args:
            host: RabbitMQ server host
            port: RabbitMQ server port
            username: RabbitMQ username
            password: RabbitMQ password
            input_queue: Queue name for consuming messages
            output_queue: Queue name for publishing messages
            vhost: Virtual host (defaults to username if not specified)
        """
        self.host = host
        self.port = port
        self.username = username
        self.password = password
        self.input_queue = input_queue
        self.output_queue = output_queue
        self.vhost = vhost or username  # Use username as vhost if not specified
        
        self.connection: Optional[pika.BlockingConnection] = None
        self.channel: Optional[pika.channel.Channel] = None
        self.is_consuming = False
        self.consumer_thread: Optional[threading.Thread] = None
        
        # Message handler callback
        self.message_handler: Optional[Callable[[Dict[str, Any]], None]] = None
        
    def connect(self) -> bool:
        """
        Establish connection to RabbitMQ server
        
        Returns:
            bool: True if connection successful, False otherwise
        """
        try:
            # Create connection parameters
            credentials = pika.PlainCredentials(self.username, self.password)
            parameters = pika.ConnectionParameters(
                host=self.host,
                port=self.port,
                virtual_host=self.vhost,
                credentials=credentials,
                heartbeat=600,
                blocked_connection_timeout=300
            )
            
            # Establish connection
            self.connection = pika.BlockingConnection(parameters)
            self.channel = self.connection.channel()
            
            # Declare queues
            self.channel.queue_declare(queue=self.input_queue, durable=True)
            self.channel.queue_declare(queue=self.output_queue, durable=True)
            
            logger.info(f"Successfully connected to RabbitMQ at {self.host}:{self.port}")
            logger.info(f"Virtual host: {self.vhost}")
            logger.info(f"Input queue: {self.input_queue}")
            logger.info(f"Output queue: {self.output_queue}")
            
            return True
            
        except Exception as e:
            logger.error(f"Failed to connect to RabbitMQ: {e}")
            return False
    
    def disconnect(self):
        """Close RabbitMQ connection"""
        try:
            if self.is_consuming:
                self.stop_consuming()
            
            if self.channel and not self.channel.is_closed:
                self.channel.close()
            
            if self.connection and not self.connection.is_closed:
                self.connection.close()
                
            logger.info("Disconnected from RabbitMQ")
            
        except Exception as e:
            logger.error(f"Error disconnecting from RabbitMQ: {e}")
    
    def set_message_handler(self, handler: Callable[[Dict[str, Any]], None]):
        """
        Set the message handler function that will process incoming messages
        
        Args:
            handler: Function that takes a dictionary message and processes it
        """
        self.message_handler = handler
        logger.info("Message handler set")
    
    def _process_message(self, channel, method, properties, body):
        """
        Internal method to process incoming messages
        
        Args:
            channel: RabbitMQ channel
            method: Delivery method
            properties: Message properties
            body: Message body
        """
        try:
            # Decode message
            message_str = body.decode('utf-8')
            message = json.loads(message_str)
            
            logger.info(f"Received message: {message}")

            # Acknowledge message
            channel.basic_ack(delivery_tag=method.delivery_tag)
            logger.info("Send message acknowledged")
            
            # Process message with handler if available
            if self.message_handler:
                self.message_handler(message)
            else:
                logger.warning("No message handler set, message ignored")
            
        except json.JSONDecodeError as e:
            logger.error(f"Failed to decode JSON message: {e}")
            channel.basic_nack(delivery_tag=method.delivery_tag, requeue=False)
            
        except Exception as e:
            logger.error(f"Error processing message: {e}")
            #channel.basic_nack(delivery_tag=method.delivery_tag, requeue=True)
    
    def start_consuming(self):
        """
        Start consuming messages from the input queue
        """
        if not self.connection or self.connection.is_closed:
            logger.error("Not connected to RabbitMQ. Call connect() first.")
            return False
        
        if not self.message_handler:
            logger.error("No message handler set. Call set_message_handler() first.")
            return False
        
        try:
            # Set up consumer
            self.channel.basic_qos(prefetch_count=1)
            self.channel.basic_consume(
                queue=self.input_queue,
                on_message_callback=self._process_message
            )
            
            self.is_consuming = True
            logger.info(f"Started consuming messages from {self.input_queue}")
            
            # Start consuming in a separate thread
            self.consumer_thread = threading.Thread(target=self._consume_loop)
            self.consumer_thread.daemon = True
            self.consumer_thread.start()
            
            return True
            
        except Exception as e:
            logger.error(f"Failed to start consuming: {e}")
            return False
    
    def _consume_loop(self):
        """Internal method to run the consuming loop"""
        try:
            while self.is_consuming and not self.connection.is_closed:
                self.connection.process_data_events(time_limit=1)
                time.sleep(0.1)
        except Exception as e:
            logger.error(f"Error in consume loop: {e}")
            self.is_consuming = False
    
    def stop_consuming(self):
        """Stop consuming messages"""
        if self.is_consuming:
            self.is_consuming = False
            if self.consumer_thread and self.consumer_thread.is_alive():
                self.consumer_thread.join(timeout=5)
            logger.info("Stopped consuming messages")
    
    def publish_message(self, message: Dict[str, Any], routing_key: Optional[str] = None) -> bool:
        """
        Publish a message to the output queue
        
        Args:
            message: Dictionary containing the message data
            routing_key: Optional routing key (defaults to output_queue)
            
        Returns:
            bool: True if message published successfully, False otherwise
        """
        if not self.connection or self.connection.is_closed:
            logger.error("Not connected to RabbitMQ. Call connect() first.")
            return False
        
        try:
            # Convert message to JSON
            message_str = json.dumps(message)
            
            # Publish message
            self.channel.basic_publish(
                exchange='',
                routing_key=routing_key or self.output_queue,
                body=message_str,
                properties=pika.BasicProperties(
                    delivery_mode=2,  # Make message persistent
                    content_type='application/json'
                )
            )
            
            logger.info(f"Published message to {routing_key or self.output_queue}: {message}")
            return True
            
        except Exception as e:
            logger.error(f"Failed to publish message: {e}")
            return False
    
    def is_connected(self) -> bool:
        """
        Check if connected to RabbitMQ
        
        Returns:
            bool: True if connected, False otherwise
        """
        return (self.connection is not None and 
                not self.connection.is_closed and 
                self.channel is not None and 
                not self.channel.is_closed)
    
    def get_queue_info(self) -> Dict[str, Any]:
        """
        Get information about the queues
        
        Returns:
            dict: Queue information
        """
        if not self.is_connected():
            return {"error": "Not connected to RabbitMQ"}
        
        try:
            # Get queue info
            input_queue_info = self.channel.queue_declare(queue=self.input_queue, passive=True)
            output_queue_info = self.channel.queue_declare(queue=self.output_queue, passive=True)
            
            return {
                "input_queue": {
                    "name": self.input_queue,
                    "message_count": input_queue_info.method.message_count,
                    "consumer_count": input_queue_info.method.consumer_count
                },
                "output_queue": {
                    "name": self.output_queue,
                    "message_count": output_queue_info.method.message_count,
                    "consumer_count": output_queue_info.method.consumer_count
                }
            }
        except Exception as e:
            logger.error(f"Failed to get queue info: {e}")
            return {"error": str(e)}
