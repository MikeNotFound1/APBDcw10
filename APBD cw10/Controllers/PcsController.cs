using APBD_cw10.Models;
using APBD_cw10.Models.DTOs;
using APBD_cw10.Services;
using Microsoft.AspNetCore.Mvc;

namespace APBD_cw10.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PcsController : ControllerBase
{
    private readonly IPcService _pcService;

    public PcsController(IPcService pcService)
    {
        _pcService = pcService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllPcs()
    {
        return Ok(await _pcService.GetAllPcsAsync());
    }

    [HttpGet("{id:int}/components")]
    public async Task<IActionResult> GetPcWithComponents(int id)
    {
        var res = await _pcService.GetPcWithComponentsAsync(id);
        if (res == null)
            return NotFound();

        return Ok(res);
    }
    
    [HttpPost]
    public async Task<IActionResult> CreatePcTask([FromBody] PcCreateDto pc)
    {
        if (!ModelState.IsValid)
            return BadRequest();

        var res = await _pcService.CreatePcAsync(pc);
        return CreatedAtAction(
            nameof(GetAllPcs),
            new { id = res.Id },
            res
        );
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdatePc(int id, [FromBody] PcCreateDto pc)
    {
        if (!ModelState.IsValid)
            return BadRequest();

        var res = await _pcService.UpdatePcAsync(id, pc);

        if (!res)
            return NotFound();

        return Ok(res);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeletePc(int id)
    {
        var res = await _pcService.DeletePcAsync(id);

        if (!res)
            return NotFound();

        return NoContent();
    }
}