using TestApp.Dtos;
using TestApp.Models;

namespace TestApp.Services
{
    public interface IGameService
    {
        Task<List<CharacterResponseDTO>> GetAllCharactersAsync();

        Task<CharacterResponseDTO?> GetCharacterByIdAsync(int id);
        Task<CharacterResponseDTO> AddCharacterAsync(CreateCharacterRequest character);
        Task<bool> UpdateCharacterAsync(int id, UpdateCharacterRequest character);
        Task<bool> DeleteCharacterAsync(int id);
        
    }
}
