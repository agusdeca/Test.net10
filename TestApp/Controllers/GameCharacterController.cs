using Microsoft.AspNetCore.Mvc;
using TestApp.Dtos;
using TestApp.Models;
using TestApp.Services;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace TestApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GameCharacterController(IGameService service) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<List<CharacterResponseDTO>>> GetCharacters()
            => Ok(await service.GetAllCharactersAsync());

        [HttpGet("{id}")]
        public async Task<ActionResult<CharacterResponseDTO>> GetCharacter(int id)
        {
            var character = await service.GetCharacterByIdAsync(id);
            return character is null ? NotFound("El id especificado no pertenece a ningun id") : Ok(character);

            //if (character is null)
            //{
            //    return NotFound("El id especificado no pertenece a ningun id");
            //}
            //return Ok(character);
        }

        [HttpPost]
        public async Task<ActionResult<CharacterResponseDTO>> AddCharacter(CreateCharacterRequest character)
        {
            var newCharacter = await service.AddCharacterAsync(character);
            return CreatedAtAction(nameof(GetCharacter), new { id = newCharacter.Id }, newCharacter);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> UpdateCharacter(int id, UpdateCharacterRequest character)
        {
            var result = await service.UpdateCharacterAsync(id, character);
            return result ? NoContent() : NotFound("El id especificado no pertenece a ningun id");
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteCharacter(int id)
        {
            var result = await service.DeleteCharacterAsync(id);
            return result ? NoContent() : NotFound("El id especificado no pertenece a ningun id");
        }
    }

}