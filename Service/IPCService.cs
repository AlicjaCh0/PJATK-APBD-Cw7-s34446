using System.Collections.Generic;
using System.Threading.Tasks;
using APBD7.DTO;

namespace APBD7.Service;

public interface IPCService
{
    Task<IEnumerable<PCResponseDto>> GetAllPCsAsync();
    Task<PCDetailsResponseDto?> GetPCDetailsWithComponentsAsync(int pcId);
    Task<PCResponseDto> CreatePCAsync(PCCreateUpdateDto dto);
    Task<bool> UpdatePCAsync(int id, PCCreateUpdateDto dto);
    Task<bool> DeletePCAsync(int id);
}