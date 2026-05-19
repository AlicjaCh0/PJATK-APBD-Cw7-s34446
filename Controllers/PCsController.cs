using System.Collections.Generic;
using System.Threading.Tasks;
using APBD7.DTO;
using Microsoft.AspNetCore.Mvc;
using APBD7.DTO;
using APBD7.Service;

namespace APBD7.Controllers;

[ApiController]
[Route("api/pcs")]
public class PCsController : ControllerBase
{
    private readonly IPCService _pcService;

    public PCsController(IPCService pcService)
    {
        _pcService = pcService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PCResponseDto>>> GetAllPCs()
    {
        var pcs = await _pcService.GetAllPCsAsync();
        return Ok(pcs);
    }

    [HttpGet("{id}/components")]
    public async Task<ActionResult<PCDetailsResponseDto>> GetPCComponents(int id)
    {
        var pcDetails = await _pcService.GetPCDetailsWithComponentsAsync(id);
        if (pcDetails == null)
        {
            return NotFound();
        }
        return Ok(pcDetails);
    }

    [HttpPost]
    public async Task<ActionResult<PCResponseDto>> CreatePC([FromBody] PCCreateUpdateDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var createdPc = await _pcService.CreatePCAsync(dto);
        return CreatedAtAction(nameof(GetAllPCs), new { id = createdPc.Id }, createdPc);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdatePC(int id, [FromBody] PCCreateUpdateDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var success = await _pcService.UpdatePCAsync(id, dto);
        if (!success)
        {
            return NotFound();
        }

        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePC(int id)
    {
        var success = await _pcService.DeletePCAsync(id);
        if (!success)
        {
            return NotFound();
        }

        return NoContent();
    }
}