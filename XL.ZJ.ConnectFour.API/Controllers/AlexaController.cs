using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using XL.ZJ.ConnectFour.API.Models;

namespace XL.ZJ.ConnectFour.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AlexaController : ControllerBase
    {
        [HttpPost("connectfour")]
        public ActionResult<AlexaResponse> Post([FromBody] AlexaRequest alexaRequest)
        {
            var response = new AlexaResponse();

            switch (alexaRequest.Request.Type)
            {
                case "LaunchRequest":
                    response.Response.OutputSpeech.Text = "Say Start Game or Begin Game to play";
                    break;
                case "IntentRequest":
                    switch (alexaRequest.Request.Intent.Name)
                    {
                        case "StartGame":
                            response.Response.OutputSpeech.Text = "Player one, make your move by saying drop piece in column followed by a number 1 through 7.";
                            break;
                        case "MakeMoveIntent":
                            var columnSlot = alexaRequest.Request.Intent.Slots["column"];
                            int column;
                            if (int.TryParse(columnSlot.Value, out column))
                            {
                                response.Response.OutputSpeech.Text = $"Dropping piece in column {column}.";
                            }
                            else
                            {
                                response.Response.OutputSpeech.Text = "I didn't understand what you said. Please try again.";
                            }
                            break;
                    }
                    break;
            }

            return Ok(response);
        }
    }
}