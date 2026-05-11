using CaseFunction.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace CaseFunction.Contracts
{
    public interface IHandleMessage
    {
        public PartOneCDRResponse PartOne(List<CDRRequest> Cdrs);
        public PartTwoCDRResponse PartTwo(List<CDRRequest> Cdrs);
    }
}
