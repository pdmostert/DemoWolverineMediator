using Microsoft.AspNetCore.Mvc;
using Wolverine;
using DemoWolverineMediator_Api.Features;

namespace DemoWolverineMediator_Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PingController : ControllerBase
    {
        private readonly IMessageBus _messageBus;

        public PingController(IMessageBus messageBus)
        {
            _messageBus = messageBus;
        }

        [HttpPost]
        public async Task<IActionResult> SendPing([FromBody] string message)
        {
            var ping = new Ping(message);
            var pong = await _messageBus.InvokeAsync<Pong>(ping);
            
            // Explicitly send the Pong to trigger PongHandler
            await _messageBus.InvokeAsync(pong);
            
            return Ok(new 
            { 
                SentMessage = ping.Message,
                ReceivedMessage = pong.Message
            });
        }

        [HttpGet]
        public async Task<IActionResult> SendPingDefault()
        {
            var ping = new Ping("Hello from API!");
            var pong = await _messageBus.InvokeAsync<Pong>(ping);
            
            // Explicitly send the Pong to trigger PongHandler
            await _messageBus.InvokeAsync(pong);
            
            return Ok(new 
            { 
                SentMessage = ping.Message,
                ReceivedMessage = pong.Message
            });
        }
    }
}
