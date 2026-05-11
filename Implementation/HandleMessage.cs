using CaseFunction.Contracts;
using CaseFunction.Models;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace CaseFunction.Implementation
{
    public class HandleMessage : IHandleMessage
    {
        private ILogger<HandleMessage> _logger;
        public HandleMessage(ILogger<HandleMessage> logger)
        {
            _logger = logger;
        }

        public PartOneCDRResponse PartOne(List<CDRRequest> Cdrs)
        {
            Dictionary<string, int> mostActiveCallers = new Dictionary<string, int>();
            Dictionary<string, int> receiverDuration = new Dictionary<string, int>();
            List<string> uniqueNumbers = new List<string>();

            foreach (var cdr in Cdrs)
            {
                var caller = cdr.Caller;
                var receiver = cdr.Receiver;
                //Most Active
                if (mostActiveCallers.TryGetValue(caller, out int currentCount))
                {
                    currentCount++;
                    mostActiveCallers[caller] = currentCount;
                }
                else
                {
                    mostActiveCallers.Add(caller, 1);
                }

                //Total Duration
                if (receiverDuration.TryGetValue(receiver, out int currentDuration))
                {
                    currentDuration += cdr.Duration;
                    receiverDuration[receiver] = currentDuration;
                }
                else
                {
                    receiverDuration.Add(receiver, cdr.Duration);
                }

                //Unique Numbers
                if (!uniqueNumbers.Contains(caller)) uniqueNumbers.Add(caller);
                if (!uniqueNumbers.Contains(receiver)) uniqueNumbers.Add(receiver);


            }
            var longestDuration = receiverDuration.OrderByDescending(c => c.Value)
                .Select(c => new ReceiverStat(c.Key, c.Value))
                .First();
                
            var top3ActiveCallers = mostActiveCallers.OrderByDescending(c => c.Value)
                .Take(3)
                .Select(c => new CallerStat(c.Key, c.Value));
            Console.WriteLine("Top 3 Most Active Callers:");
            foreach (var caller in top3ActiveCallers)
            {
                Console.WriteLine($"{caller.Caller}: {caller.Amount} calls");
            }
            Console.WriteLine($"Total Duration of Calls to {longestDuration.Receiver}: {longestDuration.Seconds} seconds");
            Console.WriteLine($"Total Unique Phone Numbers: {uniqueNumbers.Count}");
            return new PartOneCDRResponse(top3ActiveCallers, longestDuration, uniqueNumbers.Count);
        }

        public PartTwoCDRResponse PartTwo(List<CDRRequest> Cdrs)
        {
            const int domesticPrice = 1;
            const int internationalPrice = 3;
            Dictionary<string, int> callerAndPrice = new Dictionary<string, int>();

            foreach (CDRRequest cdr in Cdrs)
            {
                var caller = cdr.Caller;
                var isInternational = IsInternational(caller);
                var price = (isInternational ? internationalPrice : domesticPrice) * cdr.Duration;

                if (callerAndPrice.TryGetValue(caller, out int currentTotal))
                {
                    currentTotal += price;
                    callerAndPrice[caller] = currentTotal;
                }
                else
                {
                    callerAndPrice.Add(caller, price);
                }
            }
            var top3MostExpensive = callerAndPrice.OrderByDescending(c => c.Value)
                .Take(3)
                .Select(c => new CallerStat(c.Key, c.Value));
            Console.WriteLine("Top 3 Most Expensive Calls:\n");
            foreach (var caller in top3MostExpensive)
            {
                Console.WriteLine($"{caller.Caller} cost: {caller.Amount}");
            }
            return new PartTwoCDRResponse(top3MostExpensive);
        }

        private bool IsInternational(string number)
        {
            if (number.StartsWith("+47") || number.StartsWith("0047") || number.Length == 8)
                return false;
            return true;
        }
    }
}
