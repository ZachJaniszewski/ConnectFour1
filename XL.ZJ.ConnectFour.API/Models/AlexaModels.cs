using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace XL.ZJ.ConnectFour.API.Models
{
    //create a class for alexa requests
    public class AlexaRequest
    {
        [JsonPropertyName("request")]
        //the request the uswr asks alexa to make
        public AlexaRequestData Request { get; set; }

        [JsonPropertyName("session")]
 
        public Session Session { get; set; }
    }

    //class about the current session between the user and alexa
    public class Session
    {
        [JsonPropertyName("new")]
        //set up the new conversation between alwna and the user
        public bool New { get; set; }

        [JsonPropertyName("sessionId")]

        //create a session ID number for the new convesation
        public string SessionId { get; set; }

        //have alexa store what is happening in the game
        [JsonPropertyName("attributes")]
        public Dictionary<string, string> Attributes { get; set; }
    }

    public class AlexaRequestData
    {
        [JsonPropertyName("type")]

        //identify the type of request from the user..start, make move, etc...
        public string Type { get; set; }

        //create a session ID for the new request
        [JsonPropertyName("requestId")]
        public string RequestId { get; set; }

        [JsonPropertyName("intent")]
        //identify what thr user wants to do 
        public Intent Intent { get; set; }

        [JsonPropertyName("timestamp")]
        public string Timestamp { get; set; }
    }

    public class Intent
    {
        [JsonPropertyName("name")]

        //what is the action?
        public string Name { get; set; }

        //slots made for columns on the gameboard
        [JsonPropertyName("slots")]
        public Dictionary<string, Slot> Slots { get; set; }
    }

    public class Slot
    {
        [JsonPropertyName("name")]

        //name for the column 
        public string Name { get; set; }

        [JsonPropertyName("value")]

        //value for the column 
        public string Value { get; set; }
    }

    public class AlexaResponse
    {
        public AlexaResponse()
        {
            Version = "1.0";
            Response = new Response();
            Response.OutputSpeech = new OutputSpeech();
            Response.OutputSpeech.Type = "PlainText";
            Response.ShouldEndSession = false;
        }

        [JsonPropertyName("version")]
        public string Version { get; set; }

        [JsonPropertyName("response")]
        public Response Response { get; set; }

        [JsonPropertyName("sessionAttributes")]
        public Dictionary<string, object> SessionAttributes { get; set; }
    }

    public class Response
    {
        [JsonPropertyName("outputSpeech")]
        public OutputSpeech OutputSpeech { get; set; }

        [JsonPropertyName("shouldEndSession")]
        public bool ShouldEndSession { get; set; }

        [JsonPropertyName("card")]
        public Card Card { get; set; }
    }

    public class OutputSpeech
    {
        [JsonPropertyName("type")]
        public string Type { get; set; }

        [JsonPropertyName("text")]
        public string Text { get; set; }
    }

    public class Card
    {
        public Card()
        {
            Type = "Simple";
        }

        [JsonPropertyName("type")]
        public string Type { get; set; }

        [JsonPropertyName("title")]
        public string Title { get; set; }

        [JsonPropertyName("content")]
        public string Content { get; set; }
    }
}