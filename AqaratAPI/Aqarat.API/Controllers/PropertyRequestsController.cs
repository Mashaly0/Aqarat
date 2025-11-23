using System.Threading.Tasks;
using Aqarat.Application.DTOs;
using Aqarat.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

[Route("api/propertyrequests")]
[ApiController]
public class PropertyRequestsController : ControllerBase
{
    private readonly IPropertyRequestService _propertyRequestService;

    public PropertyRequestsController(IPropertyRequestService propertyRequestService)
    {
        _propertyRequestService = propertyRequestService;
    }

    [HttpGet("{id}/full")]
    public async Task<IActionResult> GetFullRequest(long id, [FromHeader(Name = "Accept-Language")] string language = "ar")
    {
        var result = await _propertyRequestService.GetRequestDtoByIdAsync(id, language);

        if (!result.IsSuccess)
            return NotFound(result);

        return Ok(result);
    }

    [HttpPut("edit")]
    public async Task<IActionResult> Edit([FromBody] PropertyRequestDto dto)
    {
        var result = await _propertyRequestService.EditRequestAsync(dto);

        if (!result.IsSuccess)
            return StatusCode(500, result.Message);

        return Ok(result);
    }

    [HttpGet("property-request-price")]
    public async Task<IActionResult> GetPropertyRequestPrice()
    {
        var response = await _propertyRequestService.GetPropertyRequestPriceAsync();
        return StatusCode(response.StatusCode ?? 200, response);
    }

    [HttpGet("get-rejected-property-requests-by-user")]
    public async Task<IActionResult> GetRejectedRequestsByUser(
    [FromQuery] string userId,
    [FromHeader(Name = "Accept-Language")] string language = "en")
    {
        var result = await _propertyRequestService.GetPropertyRequestsByUserAndStatusAsync(userId, 2, language);

        if (!result.IsSuccess)
            return NotFound(result);

        return Ok(result);
    }


    [HttpGet("get-approved-property-requests-by-user")]
    public async Task<IActionResult> GetApprovedRequestsByUser(
    [FromQuery] string userId,
    [FromHeader(Name = "Accept-Language")] string language = "en")
    {
        var result = await _propertyRequestService.GetPropertyRequestsByUserAndStatusAsync(userId, 1, language);

        if (!result.IsSuccess)
            return NotFound(result);

        return Ok(result);
    }


    [HttpGet("get-under-review-property-requests-by-user")]
    public async Task<IActionResult> GetUnderReviewRequestsByUser(
    [FromQuery] string userId,
    [FromHeader(Name = "Accept-Language")] string language = "en")
    {
        var result = await _propertyRequestService.GetPropertyRequestsByUserAndStatusAsync(userId, 0, language);

        if (!result.IsSuccess)
            return NotFound(result);

        return Ok(result);
    }


    [HttpGet("{requestId}/details-by-requestid")]
    public async Task<IActionResult> GetRequestDetails(long requestId, [FromHeader(Name = "Accept-Language")] string language = "ar")
    {
        var result = await _propertyRequestService.GetRequestDetailsAsync(requestId, language);
        if (!result.IsSuccess)
            return NotFound(result);

        return Ok(result);
    }


    [HttpGet("get-all-property-requests-homepage")]
    public async Task<IActionResult> GetAllHomepagePropertyRequests(
    [FromHeader(Name = "Accept-Language")] string language = "ar")
    {
        var response = await _propertyRequestService.GetAllPropertyRequestsForHomepageAsync(language);
        return StatusCode(response.StatusCode ?? 200, response);
    }

    [HttpGet("get-property-requests-homepage")]
    public async Task<IActionResult> GetHomepagePropertyRequests(
    [FromHeader(Name = "Accept-Language")] string language = "ar")
    {
        var response = await _propertyRequestService.GetPropertyRequestsForHomepageAsync(language);
        return StatusCode(response.StatusCode ?? 200, response);
    }


    [HttpPost]
    public async Task<IActionResult> CreateRequest([FromBody] CreatePropertyRequestDto requestDto)
    {
        var response = await _propertyRequestService.CreateRequestAsync(requestDto);
        return StatusCode(response.StatusCode ?? 201, response);
    }

    [HttpGet("user/{userId}")]
    public async Task<IActionResult> GetUserRequests(string userId, [FromHeader(Name = "Accept-Language")] string language = "en")
    {
        var response = await _propertyRequestService.GetUserRequestsAsync(userId, language);
        return StatusCode(response.StatusCode ?? 200, response);
    }

    [HttpPost("response")]
    public async Task<IActionResult> CreateResponse([FromBody] CreateResponseDto responseDto)
    {
        var response = await _propertyRequestService.CreateResponseAsync(responseDto);
        return StatusCode(response.StatusCode ?? 201, response);
    }

    [HttpGet("{requestId}/responses")]
    public async Task<IActionResult> GetRequestResponses(long requestId, [FromHeader(Name = "Accept-Language")] string language = "en")
    {
        var response = await _propertyRequestService.GetRequestResponsesAsync(requestId, language);
        return StatusCode(response.StatusCode ?? 200, response);
    }

    /// <summary>
    /// Get all property requests
    /// </summary>
    [HttpGet("property-requests/all")]
    public async Task<IActionResult> GetAllRequests([FromHeader(Name = "Accept-Language")] string language = "en")
    {
        var response = await _propertyRequestService.GetAllRequestsAsync(language);
        return StatusCode(response.StatusCode ?? 200, response);
    }


    [HttpGet("property-requests-summary")]
    public async Task<IActionResult> GetPropertyRequestsSummary([FromHeader(Name = "Accept-Language")] string language = "en")
    {
        var result = await _propertyRequestService.GetPropertyRequestsSummaryAsync(language);
        if (!result.IsSuccess)
            return NotFound(result);

        return Ok(result);
    }



}