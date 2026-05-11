using CaseFunction.Contracts;
using CaseFunction.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

using Microsoft.Extensions.Logging;
using System.Net;
using System.Text.Json;

namespace CaseFunction;

[Route("api")]
public class CaseController : ControllerBase
{
    private readonly IHandleMessage _handleMessage;

    public CaseController( IHandleMessage handleMessage)
    {
        _handleMessage = handleMessage;
    }

    [HttpPost]
    [Route("Case1")]
    public async Task<IActionResult> Case1([FromBody] List<CDRRequest> requestBody)
    {

        if (requestBody == null || requestBody.Count == 0)
        {
            return BadRequest();
        }

        var cdrResponse = _handleMessage.PartOne(requestBody);
        return Ok(cdrResponse);
    }
    [HttpPost]
    [Route("Case2")]
    public async Task<IActionResult> Case2([FromBody] List<CDRRequest> requestBody)
    {
        if (requestBody == null || requestBody.Count == 0)
        {
            return BadRequest();
        }
        var cdrResponse = _handleMessage.PartTwo(requestBody);
        return Ok(cdrResponse);
    }
}