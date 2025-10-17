using Grpc.Core;
using GrpcServer;
namespace GrpcServer.Services
{
    public class CallerService : Caller.CallerBase
    {
        private readonly ILogger<CallerService> _logger;

        public CallerService(ILogger<CallerService> logger)
        {
            _logger = logger;
        }

        public override Task<CallMeReply> CallMe(CallMeRequest request, ServerCallContext context)
        {
            _logger.LogInformation("Received CallMe request with phone: {Phone}", request.Phone);

            return Task.FromResult(new CallMeReply
            {
                Message = "You called me with: " + request.Phone
            });
        }

    }
}
