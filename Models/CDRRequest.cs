using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace CaseFunction.Models
{
    public record CDRRequest
    (
        [property: JsonProperty("caller")] string Caller,
        [property: JsonProperty("receiver")] string Receiver,
        [property: JsonProperty("startTime")] DateTime StartTime,
        [property: JsonProperty("duration")] int Duration
    );

}
