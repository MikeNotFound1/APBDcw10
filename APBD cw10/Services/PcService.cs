using APBD_cw10.Data;
using APBD_cw10.Models;
using APBD_cw10.Models.DTOs;
using Microsoft.EntityFrameworkCore;

namespace APBD_cw10.Services;

public interface IPcService
{
    Task<IEnumerable<PcDto>> GetAllPcsAsync();
    Task<PcWithComponentsDto?> GetPcWithComponentsAsync(int id);
    Task<PcDto> CreatePcAsync(PcCreateDto pc);
    Task<bool> UpdatePcAsync(int id, PcCreateDto pc);
    Task<bool> DeletePcAsync(int id);
}

public class PcService : IPcService
{
    private readonly AppDbContext _dbContext;

    public PcService(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }


    public async Task<IEnumerable<PcDto>> GetAllPcsAsync()
    {
        var pcs = await _dbContext.PCs.ToListAsync();
        return pcs.Select(p => new PcDto
        {
            Id = p.Id,
            Name = p.Name,
            Weight = p.Weight,
            Warranty = p.Warranty,
            CreatedAt = p.CreatedAt,
            Stock = p.Stock
        });
    }

    public async Task<PcWithComponentsDto?> GetPcWithComponentsAsync(int id)
    {
        var pc = await _dbContext.PCs
            .Include(p => p.PcComponents)
                .ThenInclude(pc => pc.Component)
                .ThenInclude(c => c.ComponentType)
            .Include(p => p.PcComponents)
                .ThenInclude(pc => pc.Component)
                .ThenInclude(c => c.ComponentManufacturer)
            .FirstOrDefaultAsync(p => p.Id == id);
        
        if (pc == null)
            return null;

        return new PcWithComponentsDto
        {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock,
            Components = pc.PcComponents.Select(c => new PcComponentDto
            {
                Amount = c.Amount,
                Component = new ComponentDto
                {
                    Code = c.Component.Code,
                    Name = c.Component.Name,
                    Description = c.Component.Description,
                    ComponentManufacturer = new ComponentManufacturerDto
                    {
                        Id = c.Component.ComponentManufacturer.Id,
                        Abbreviation = c.Component.ComponentManufacturer.Abbreviation,
                        FullName = c.Component.ComponentManufacturer.FullName,
                        FoundationDate = c.Component.ComponentManufacturer.FoundationDate
                    },
                    ComponentType = new ComponentTypeDto
                    {
                        Id = c.Component.ComponentType.Id,
                        Abbreviation = c.Component.ComponentType.Abbreviation,
                        Name = c.Component.ComponentType.Name
                    }
                }
            }).ToList()
        };
    }

    public async Task<PcDto> CreatePcAsync(PcCreateDto pc)
    {
        var newPc = new Pc
        {
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock,
        };

        _dbContext.PCs.Add(newPc);
        await _dbContext.SaveChangesAsync();

        return new PcDto
        {
            Id = newPc.Id,
            Name = newPc.Name,
            Weight = newPc.Weight,
            Warranty = newPc.Warranty,
            CreatedAt = newPc.CreatedAt,
            Stock = newPc.Stock,
        };
    }

    public async Task<bool> UpdatePcAsync(int id, PcCreateDto pc)
    {
        var updatePc = await _dbContext.PCs.FindAsync(id);
        if (updatePc == null)
            return false;

        updatePc.Name = pc.Name;
        updatePc.Weight = pc.Weight;
        updatePc.Warranty = pc.Warranty;
        updatePc.CreatedAt = pc.CreatedAt;
        updatePc.Stock = pc.Stock;

        await _dbContext.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeletePcAsync(int id)
    {
        var pc = await _dbContext.PCs.FindAsync(id);
        if (pc == null)
            return false;

        _dbContext.PCs.Remove(pc);
        await _dbContext.SaveChangesAsync();

        return true;
    }
}