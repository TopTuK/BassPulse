import logging
import os
import sys
from datetime import datetime
from dotenv import load_dotenv
from message_service import MessageService
from stem_service import StemService

# Configure logging
logging.basicConfig(
    level=logging.INFO,
    format='%(asctime)s - %(name)s - %(levelname)s - %(message)s'
)
logger = logging.getLogger(__name__)

def main():
    logger.info("=== BassLiner Stem Service Starting ===")

    # Load environment variables
    logger.info("Loading environment variables from .env file...")
    load_dotenv()

    # Get configuration from environment variables
    logger.info("Reading RabbitMQ configuration from environment variables...")
    host = os.getenv('RABBITMQ_HOST', 'localhost')
    port = int(os.getenv('RABBITMQ_PORT', 5672))
    username = os.getenv('RABBITMQ_USERNAME', 'guest')
    password = os.getenv('RABBITMQ_PASSWORD', 'guest')
    input_queue = os.getenv('RABBITMQ_INPUT_QUEUE', 'input_queue')
    output_queue = os.getenv('RABBITMQ_OUTPUT_QUEUE', 'output_queue')

    logger.info("Configuration loaded:")
    logger.info(f"  - RabbitMQ Host: {host}")
    logger.info(f"  - RabbitMQ Port: {port}")
    logger.info(f"  - RabbitMQ Username: {username}")
    logger.info(f"  - Input Queue: {input_queue}")
    logger.info(f"  - Output Queue: {output_queue}")

    # Initialize services
    logger.info("Initializing services...")
    message_service = MessageService(
        host=host,
        port=port,
        username=username,
        password=password,
        input_queue=input_queue,
        output_queue=output_queue
    )
    
    stem_service = StemService()
    
    # Load the stem processing model
    logger.info("Loading stem processing model...")
    try:
        stem_service.load_model()
        logger.info("Stem processing model loaded successfully")
    except Exception as e:
        logger.error(f"Failed to load stem processing model: {e}")
        return
    
    # Define message handler
    def handle_message(message):
        """Handle incoming messages for stem processing"""
        try:
            message = message.get('message')
            logger.info(f"Processing message: {message}")
            
            # Extract fields from ExtractBassStem message structure
            task_id = message.get('taskId')
            grain_id = message.get('grainId')
            file_name = message.get('fileName')
            file_path = message.get('filePath')
            web_root_path = message.get('webRootPath')
            
            # Validate required fields
            if not file_path:
                logger.error("No FilePath provided in message")
                return
            
            if not task_id:
                logger.error("No TaskId provided in message")
                return
            
            logger.info(f"Processing task {task_id}")
            logger.info(f"File: {file_name} at {file_path}")
            logger.info(f"Web root: {web_root_path}")
            
            # Check if file exists
            if not os.path.exists(file_path):
                logger.error(f"Audio file not found: {file_path}")
                # Send error response
                error_message = {
                    'TaskId': task_id,
                    'GrainId': grain_id,
                    'ResultCode': 2, # Original file is not found
                    'ErrorMessage': f'Original audio file is not found. FilePath={file_path}',
                    'FileName': '',
                    'FilePath': '',
                    'WebRootPath': '',
                }
                message_service.publish_message(error_message)
                return
            
            # Process audio to extract bass stem
            logger.info(f"Processing audio file: {file_path}")
            output_path, stem_filename = stem_service.process_audio(file_path)
            
            # Send result back with ExtractBassStem response structure
            result_message = {
                'TaskId': task_id,
                'GrainId': grain_id,
                'ResultCode': 1, # Success
                'ErrorMessage': '',
                'FileName': stem_filename,
                'FilePath': output_path,
                'WebRootPath': f'{web_root_path}/{stem_filename}',
            }
            
            message_service.publish_message(result_message)
            logger.info(f"Bass stem processing completed for task {task_id}: {output_path}")
            
        except Exception as e:
            logger.error(f"Error processing message: {e}")
            # Send error response with ExtractBassStem structure
            error_message = {
                'TaskId': task_id,
                'GrainId': grain_id,
                'ResultCode': 3, # Exception raised
                'ErrorMessage': str(e),
                'FileName': '',
                'FilePath': '',
                'WebRootPath': '',
            }
            message_service.publish_message(error_message)
    
    # Set message handler
    message_service.set_message_handler(handle_message)
    
    # Connect to RabbitMQ
    logger.info("Connecting to RabbitMQ...")
    if not message_service.connect():
        logger.error("Failed to connect to RabbitMQ")
        return
    
    # Start consuming messages
    logger.info("Starting message consumption...")
    if not message_service.start_consuming():
        logger.error("Failed to start consuming messages")
        return
    
    logger.info("Service is now consuming messages from RabbitMQ...")
    
    try:
        # Keep the service running
        while True:
            if not message_service.is_connected():
                logger.error("Lost connection to RabbitMQ, attempting to reconnect...")
                if message_service.connect():
                    message_service.start_consuming()
                else:
                    logger.error("Failed to reconnect, shutting down...")
                    break
            
            # Check if we should stop
            import time
            time.sleep(1)
            
    except KeyboardInterrupt:
        logger.info("Received shutdown signal...")
    except Exception as e:
        logger.error(f"Unexpected error: {e}")
    finally:
        # Cleanup
        logger.info("Shutting down services...")
        message_service.disconnect()

if __name__ == "__main__":
    main()