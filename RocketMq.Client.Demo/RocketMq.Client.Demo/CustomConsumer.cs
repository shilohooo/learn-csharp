using System.Text;
using Org.Apache.Rocketmq;

namespace RocketMq.Client.Demo;

public class CustomListener : IMessageListener
{
    public ConsumeResult Consume(MessageView messageView)
    {
        // Handle the received message and return consume result.
        Console.WriteLine($"Consume message={messageView}");
        Console.WriteLine($"Message Body={Encoding.UTF8.GetString(messageView.Body)}");
        return ConsumeResult.SUCCESS;
    }
}