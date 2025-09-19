namespace BassPulse.AudioController.Models
{
    public class RabbitMQSettings
    {
        public string HostName { get; set; } = "localhost";
        public string UserName { get; set; } = "guest";
        public string Password { get; set; } = "guest";
        public string ExtractBassStemQueueName { get; set; } = "demo-queue";
        public string ResultBassStemQueueName { get; set; } = "demo-queue";
    }
}
