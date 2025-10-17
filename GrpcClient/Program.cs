using Grpc.Net.Client;
using GrpcServer;

namespace GrpcClient
{
    internal class Program
    {
        static void Main(string[] args)
        {

            using var channel = GrpcChannel.ForAddress(" https://localhost:7274");

            var client1 = new Greeter.GreeterClient(channel);
            var client2 = new Caller.CallerClient(channel);


            Console.WriteLine("Enter your name and i will call service to return hello + your name");
            string name = Console.ReadLine()!;
            var replyFromGreeter = client1.SayHello(new HelloRequest { Name = name });
            Console.WriteLine($"Server response: {replyFromGreeter.Message}");
            

            Console.WriteLine("Enter your phone and i will call another service to return hello + your phone");
            string phone = Console.ReadLine()!;
            var replyFromCaller = client2.CallMe(new CallMeRequest { Phone = phone });
            Console.WriteLine($"Server response: {replyFromCaller.Message}");



            Console.ReadKey();

        }
    }
}
