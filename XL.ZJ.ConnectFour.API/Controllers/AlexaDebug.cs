using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace XL.ZJ.ConnectFour.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AlexaDebugController : ControllerBase
    {
        [HttpPost]
        public IActionResult Post([FromBody] object data)
        {
            // Return the raw data we received
            return Ok(new
            {
                message = "Received JSON data",
                receivedData = data,
                expectedFormat = new
                {
                    alexaRequest = new
                    {
                        Request = new
                        {
                            Type = "LaunchRequest",
                            RequestId = "amzn1.echo-api.request.12345",
                            Timestamp = "2025-05-15T12:00:00Z"
                        },
                        Session = new
                        {
                            New = true,
                            SessionId = "amzn1.echo-api.session.12345"
                        }
                    }
                }
            });
        }
    }
}