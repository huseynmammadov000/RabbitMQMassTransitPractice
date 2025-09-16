using MassTransit;
using Shared;
using Shared.MessageTypes;

string rabbitMQUri = "amqps://gzwmbsnf:Xj_okVaerlOs87p4ggJVG7VxhzYABEyK@jackal.rmq.cloudamqp.com/gzwmbsnf";

string queueName = "example-queue";

IBusControl bus = Bus.Factory.CreateUsingRabbitMq(factory =>
{
	factory.Host(rabbitMQUri);
});


ISendEndpoint sendEndpoint  = await bus.GetSendEndpoint(new($"{rabbitMQUri}/{queueName}"));


Console.Write("Message : ");

string message  = Console.ReadLine();

await sendEndpoint.Send<IMessage>(new ExampleMessage()
{
	Text = message
});

Console.Read();