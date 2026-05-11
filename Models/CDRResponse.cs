using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace CaseFunction.Models
{
    public record PartOneCDRResponse
    (
        [property: JsonProperty("topActiveCallers")] IEnumerable<CallerStat> TopActiveCallers,
        [property: JsonProperty("longestDuration")] ReceiverStat LongestDuration,
        [property: JsonProperty("uniqueNumber")] int UniqueNumbers
    );
    public record PartTwoCDRResponse
    (
        [property: JsonProperty("mostExpensiveCalls")] IEnumerable<CallerStat> MostExpensiveCalls
    );

    public record CallerStat
    (
        [property: JsonProperty("caller")] string Caller,
        [property: JsonProperty("amount")] int Amount
    );
    public record ReceiverStat
    (
        [property: JsonProperty("receiver")] string Receiver,
        [property: JsonProperty("seconds")] int Seconds
    );
}
