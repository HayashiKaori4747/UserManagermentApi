using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UserManagementApi.Data;
using UserManagementApi.DTOs;
using UserManagementApi.Helpers;
using UserManagementApi.Models;

// namespace UserManagementApi.Controllers
// {
//     [ApiController]
//     [Route("api/[controller]")]
//     public class UsersController : ControllerBase
//     {
//         private readonly AppDbContext _context;

//         public UsersController(AppDbContext context)
//         {
//             _context = context;
//         }

//         // GET: api/users
//         [HttpGet]
//         public async Task<ActionResult<IEnumerable<User>>> GetUsers()
//         {
//             return await _context.Users.Where(u => !u.Deleted).ToListAsync();
//         }

//         // GET: api/users/5
//         [HttpGet("{id}")]
//         public async Task<ActionResult<User>> GetUser(int id)
//         {
//             var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == id && !u.Deleted);
//             if (user == null) return NotFound();
//             return user;
//         }

//         // POST: api/users
//         [HttpPost]
//         public async Task<ActionResult<User>> CreateUser(UserRequestDto dto)
//         {
//             var user = new User
//             {
//                 Name = dto.Name,
//                 Email = dto.Email,
//                 Description = dto.Description,
//                 Age = dto.Age,
//                 CreatedAt = DateTime.UtcNow,
//                 UpdatedAt = DateTime.UtcNow,
//                 Deleted = false
//             };

//             _context.Users.Add(user);
//             await _context.SaveChangesAsync();

//             return CreatedAtAction(nameof(GetUser), new { id = user.Id }, user);
//         }

//         // PUT: api/users/5
//         [HttpPut("{id}")]
//         public async Task<IActionResult> UpdateUser(int id, UserRequestDto dto)
//         {
//             var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == id && !u.Deleted);
//             if (user == null) return NotFound();

//             user.Name = dto.Name;
//             user.Email = dto.Email;
//             user.Description = dto.Description;
//             user.Age = dto.Age;
//             user.UpdatedAt = DateTime.UtcNow;

//             await _context.SaveChangesAsync();
//             return NoContent();
//         }

//         // DELETE: api/users/5 (soft delete)
//         [HttpDelete("{id}")]
//         public async Task<IActionResult> DeleteUser(int id)
//         {
//             var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == id && !u.Deleted);
//             if (user == null) return NotFound();

//             user.Deleted = true;
//             user.UpdatedAt = DateTime.UtcNow;
//             await _context.SaveChangesAsync();
//             return NoContent();
//         }
//     }
// }

namespace UserManagementApi.Controllers{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UserController (AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllUsers(
            [FromQuery] int pageIndex = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? keyword = null,
            [FromQuery] string sortBy = "Id",
            [FromQuery] bool isDesc = false
        )
        {
            if (pageIndex < 1) pageIndex = 1;
            if (pageSize < 1) pageSize = 10;
            if (pageSize > 100) pageSize = 100;

            var query = _context.Users.Where(u => u.Deleted == false);

            if (!string.IsNullOrEmpty(keyword))
            {
                query = query.Where(u => u.Name.Contains(keyword));
            }

            query = sortBy.ToLower() switch
            {
                "name" => isDesc ? query.OrderByDescending(u => u.Name)
                                 : query.OrderBy(u => u.Name),
                "createdat" => isDesc ? query.OrderByDescending(u => u.CreatedAt)
                                      : query.OrderBy(u => u.CreatedAt),
                _ => isDesc ? query.OrderByDescending(u => u.Id)
                            : query.OrderBy(u => u.Id),
            };

            var totalItems = await query.CountAsync();
            var totalPages = (int)Math.Ceiling((double)totalItems / pageSize);
            var users = await query.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToListAsync();

            return Ok (ApiResponse.Success(new {
                TotalItems = totalItems,
                TotalPages = totalPages,
                PageIndex = pageIndex,
                PageSize = pageSize,
                Data = users
            }));       
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == id && u.Deleted == false);
            if (user == null)
            {
                return NotFound(ApiResponse.Error(404,$"Không tìm thấy người dùng có id = {id}"));
            }
            return Ok(ApiResponse.Success(user));
        }

        [HttpPost]
        public async Task<IActionResult> CreateUser([FromBody] UserRequestDto userDto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                             .SelectMany(v => v.Errors)
                             .Select(e => e.ErrorMessage)
                             .ToList();
                return BadRequest(ApiResponse.Error(400, string.Join(",", errors)));
            }

            var newUser = new User {
                Name = userDto.Name,
                Email = userDto.Email,
                Description = userDto.Description,
                Age = userDto.Age,
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now,
                Deleted = false
            };

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();

            return Ok(ApiResponse.Success(newUser, "Tạo người dùng thành công"));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateUser(int id, [FromBody] UserRequestDto userDto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                             .SelectMany(v => v.Errors)
                             .Select(e => e.ErrorMessage)
                             .ToList();
                return BadRequest(ApiResponse.Error(400, string.Join(",", errors)));
            }

            var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Id == id && u.Deleted == false);
            if (existingUser == null)
            {
                return NotFound(ApiResponse.Error(404, $"Không tìm thấy người dùng có id = {id}"));
            }

            existingUser.Name = userDto.Name;
            existingUser.Email = userDto.Email;
            existingUser.Description = userDto.Description;
            existingUser.Age = userDto.Age;
            existingUser.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            return Ok(ApiResponse.Success(existingUser, "Cập nhật người dùng thành công"));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete (int id)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == id && u.Deleted == false);

            if (user == null)
            {
                return NotFound(ApiResponse.Error(404, $"Không tìm thấy user có Id = {id}"));
            }

            user.Deleted = true;
            user.UpdatedAt = DateTime.Now;
            await _context.SaveChangesAsync();

            return Ok(ApiResponse.Success(user, "Xóa người dùng thành công"));
        }


    }
}