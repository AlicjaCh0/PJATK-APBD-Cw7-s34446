using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using APBD7.DTO;
using APBD7.Infrastructure;
using APBD7.Models;
using Microsoft.EntityFrameworkCore;
using APBD7.DTO;
using APBD7.Infrastructure;
using APBD7.Service;

namespace APBD7Service;

public class PCService : IPCService
{
    private readonly DatabaseContext _context;

    public PCService(DatabaseContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<PCResponseDto>> GetAllPCsAsync()
    {
        return await _context.PCs
            .Select(p => new PCResponseDto
            {
                Id = p.Id,
                Name = p.Name,
                Weight = p.Weight,
                Warranty = p.Warranty,
                CreatedAt = p.CreatedAt,
                Stock = p.Stock
            }).ToListAsync();
    }

    public async Task<PCDetailsResponseDto?> GetPCDetailsWithComponentsAsync(int pcId)
    {
        var pc = await _context.PCs
            .Include(p => p.PCComponents)
                .ThenInclude(pcc => pcc.Component)
                    .ThenInclude(c => c.ComponentManufacturer)
            .Include(p => p.PCComponents)
                .ThenInclude(pcc => pcc.Component)
                    .ThenInclude(c => c.ComponentType)
            .FirstOrDefaultAsync(p => p.Id == pcId);

        if (pc == null) return null;

        return new PCDetailsResponseDto
        {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock,
            Components = pc.PCComponents.Select(pcc => new PCComponentInnerDto
            {
                Amount = pcc.Amount,
                Component = new ComponentDetailsDto
                {
                    Code = pcc.Component.Code,
                    Name = pcc.Component.Name,
                    Description = pcc.Component.Description,
                    Manufacturer = new ManufacturerDto
                    {
                        Id = pcc.Component.ComponentManufacturer.Id,
                        Abbreviation = pcc.Component.ComponentManufacturer.Abbreviation,
                        FullName = pcc.Component.ComponentManufacturer.FullName,
                        FoundationDate = pcc.Component.ComponentManufacturer.FoundationDate
                    },
                    Type = new TypeDto
                    {
                        Id = pcc.Component.ComponentType.Id,
                        Abbreviation = pcc.Component.ComponentType.Abbreviation,
                        Name = pcc.Component.ComponentType.Name
                    }
                }
            }).ToList()
        };
    }

    public async Task<PCResponseDto> CreatePCAsync(PCCreateUpdateDto dto)
    {
        var pc = new PC
        {
            Name = dto.Name,
            Weight = dto.Weight,
            Warranty = dto.Warranty,
            CreatedAt = dto.CreatedAt,
            Stock = dto.Stock
        };

        _context.PCs.Add(pc);
        await _context.SaveChangesAsync();

        return new PCResponseDto
        {
            Id = pc.Id,
            Name = pc.Name,
            Weight = pc.Weight,
            Warranty = pc.Warranty,
            CreatedAt = pc.CreatedAt,
            Stock = pc.Stock
        };
    }

    public async Task<bool> UpdatePCAsync(int id, PCCreateUpdateDto dto)
    {
        var pc = await _context.PCs.FindAsync(id);
        if (pc == null) return false;

        pc.Name = dto.Name;
        pc.Weight = dto.Weight;
        pc.Warranty = dto.Warranty;
        pc.CreatedAt = dto.CreatedAt;
        pc.Stock = dto.Stock;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeletePCAsync(int id)
    {
        var pc = await _context.PCs.FindAsync(id);
        if (pc == null) return false;

        _context.PCs.Remove(pc);
        await _context.SaveChangesAsync();
        return true;
    }
}