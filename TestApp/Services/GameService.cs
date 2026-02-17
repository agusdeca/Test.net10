using Microsoft.EntityFrameworkCore;
using TestApp.Data;
using TestApp.Dtos;
using TestApp.Models;

namespace TestApp.Services
{
    public class GameService(AppDbContext context) : IGameService
    {
        public async Task<CharacterResponseDTO> AddCharacterAsync(CreateCharacterRequest character)
        {
            var newCharacter = new Character
            {
                Name = character.Name,
                Game = character.Game,
                Role = character.Role,
            };
            context.Characters.Add(newCharacter);
            await context.SaveChangesAsync();

            return new CharacterResponseDTO
            {
                Id = newCharacter.Id,
                Name = newCharacter.Name,
                Game = newCharacter.Game,
                Role = newCharacter.Role,
            };
        }

        public async Task<bool> DeleteCharacterAsync(int id)
        {
            var existingCharacter = await context.Characters.FindAsync(id);
            if (existingCharacter is null) return false;

            context.Characters.Remove(existingCharacter);
            await context.SaveChangesAsync();
            return true;
        }

        public async Task<List<CharacterResponseDTO>> GetAllCharactersAsync()
            => await context.Characters.Select(c => new CharacterResponseDTO
            {
                Id = c.Id,
                Name = c.Name,
                Game = c.Game,
                Role = c.Role,
            }).ToListAsync();


        public async Task<CharacterResponseDTO?> GetCharacterByIdAsync(int id)
        {
            var result = await context.Characters.Where(c => c.Id == id).Select(c => new CharacterResponseDTO
            {
                Id = c.Id,
                Name = c.Name,
                Game = c.Game,
                Role = c.Role,
            }).FirstOrDefaultAsync();
            return result;
        }

        public async Task<bool> UpdateCharacterAsync(int id, UpdateCharacterRequest character)
        {
            var existingCharacter = await context.Characters.FindAsync(id);
            if (existingCharacter is null) return false;

            existingCharacter.Name = character.Name;
            existingCharacter.Game = character.Game;
            existingCharacter.Role = character.Role;

            await context.SaveChangesAsync();
            return true;

        }
    }
}
