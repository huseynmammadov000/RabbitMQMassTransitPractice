using Consumer.Consumers;
using MassTransit;

string rabbitMQUri = "amqps://gzwmbsnf:Xj_okVaerlOs87p4ggJVG7VxhzYABEyK@jackal.rmq.cloudamqp.com/gzwmbsnf";


string queueName = "example-queue";

IBusControl bus = Bus.Factory.CreateUsingRabbitMq(async factory =>
{
	factory.Host(rabbitMQUri);

	factory.ReceiveEndpoint(queueName,endpoint =>
	{
		endpoint.Consumer<ExampleMessageConsumer>();
	});

});

await bus.StartAsync();

Console.Read();

