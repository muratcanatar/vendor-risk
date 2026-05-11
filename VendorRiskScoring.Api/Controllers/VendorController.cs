using Microsoft.AspNetCore.Mvc;
using VendorRiskScoring.Api.Interfaces;
using VendorRiskScoring.Api.Models;

namespace VendorRiskScoring.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VendorController : ControllerBase
{
    private readonly IVendorWorkflowService _workflowService;

    public VendorController(IVendorWorkflowService workflowService)
    {
        _workflowService = workflowService;
    }

    [HttpPost]
    [Consumes("application/json")]
    [ProducesResponseType(typeof(CreateVendorRequestDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateVendor([FromBody] CreateVendorRequestDto request, CancellationToken cancellationToken)
    {
        if (request.Documents is null || request.Documents.Count == 0)
        {
            return BadRequest("Documents object is required.");
        }

        var vendor = await _workflowService.CreateVendorAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetRisk), new { id = vendor.Id }, vendor);
    }

    [HttpGet("{id}/risk")]
    [ProducesResponseType(typeof(RiskResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<RiskResponseDto>> GetRisk(int id, CancellationToken cancellationToken)
    {
        var result = await _workflowService.GetRiskAsync(id, cancellationToken);
        return result is null ? NotFound() : Ok(result);
    }

    [HttpGet("dashboard/compare")]
    [ProducesResponseType(typeof(VendorComparisonResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<VendorComparisonResponseDto>> CompareVendors(
        [FromQuery] List<int> ids,
        CancellationToken cancellationToken)
    {
        if (ids is null || ids.Count < 2)
        {
            return BadRequest("Provide at least two vendor ids for comparison.");
        }

        var response = await _workflowService.CompareVendorsAsync(ids, cancellationToken);
        return response is null ? NotFound("No vendors found for the requested ids.") : Ok(response);
    }
}
