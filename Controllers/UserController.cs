using Microsoft.AspNetCore.Mvc;
using PFIII_ApiRest.DTOs.Users;
using PFIII_ApiRest.Services.Interfaces;

namespace PFIII_ApiRest.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        // GET
        [HttpGet]
        public async Task<ActionResult<List<UserResponseDto>>> GetAll()
        {
            var users = await _userService.GetAllUsersAsync();
            return Ok(users);
        }

        // GETID
        [HttpGet("{id}")]
        public async Task<ActionResult<UserResponseDto>> GetById(int id)
        {
            var user = await _userService.GetUserByIdAsync(id);

            if (user == null)
                return NotFound(new { message = "User not found" });

            return Ok(user);
        }

        // GETIDDETAIL
        [HttpGet("detail/{id}")]
        public async Task<ActionResult<UserResponseDto>> GetDetailById(int id)
        {
            var user = await _userService.GetUserDetailsByIdAsync(id);

            if (user == null)
                return NotFound(new { message = "User not found" });

            return Ok(user);
        }

        // POST
        [HttpPost]
        public async Task<ActionResult<UserResponseDto>> Create(UserCreateDto dto)
        {
            var created = await _userService.CreateUserAsync(dto);

            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        // POST LOGIN
        [HttpPost("login")]
        public async Task<ActionResult<UserResponseDto>>Login(UserLoginDto dto)
        {
            var result = await _userService.LoginAsync(dto);
            if (result == null)
                return Unauthorized(new { message = "Email o contraseña incorrectos" });
            return Ok(result);
        }
        // PUT
        [HttpPut("{id}")]
        public async Task<ActionResult<UserResponseDto>> Update(int id, UserUpdateDto dto)
        {
            var updated = await _userService.UpdateUserAsync(id, dto);

            if (updated == null)
                return NotFound(new { message = "User not found" });

            return Ok(updated);
        }

        // DELETE
        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var deleted = await _userService.DeleteUserAsync(id);

            if (!deleted)
                return NotFound(new { message = "User not found" });

            return NoContent();
        }
    }
}
