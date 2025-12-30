using metiers.DTO;
using API_2.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace API_2.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly IConfiguration _configuration;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            IConfiguration configuration)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _configuration = configuration;
        }

        // ---------------------- REGISTER ----------------------
        [HttpPost("Register")]
        [AllowAnonymous]
        public async Task<IActionResult> Register([FromBody] NewUserDTO newUserDTO)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            if (await _userManager.FindByNameAsync(newUserDTO.Username) != null)
                return BadRequest("User already exists!");

            var applicationUser = new ApplicationUser
            {
                Email = newUserDTO.Email,
                UserName = newUserDTO.Username,
                FullName = newUserDTO.FullName
            };

            var result = await _userManager.CreateAsync(applicationUser, newUserDTO.Password);
            if (!result.Succeeded) return BadRequest(result.Errors);

            string role = string.IsNullOrEmpty(newUserDTO.Role) ? "User" : newUserDTO.Role;
            if (!await _roleManager.RoleExistsAsync(role))
            {
                await _roleManager.CreateAsync(new IdentityRole(role));
            }
            await _userManager.AddToRoleAsync(applicationUser, role);

            return Ok(new { message = "User created successfully", role });
        }

        // ---------------------- LOGIN ----------------------
        [HttpPost("Login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login([FromBody] LoginDTO loginDTO)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var appUser = await _userManager.FindByNameAsync(loginDTO.Username);
            if (appUser == null) return Unauthorized("Invalid credentials");

            if (!await _userManager.CheckPasswordAsync(appUser, loginDTO.Password))
                return Unauthorized("Invalid credentials");

            var roles = await _userManager.GetRolesAsync(appUser);

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, appUser.UserName),
                new Claim(ClaimTypes.NameIdentifier, appUser.Id),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
            };

            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JWT:SecretKey"]));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _configuration["JWT:Issuer"],
                audience: _configuration["JWT:Audience"],
                claims: claims,
                expires: DateTime.Now.AddHours(1),
                signingCredentials: creds
            );

            return Ok(new
            {
                token = new JwtSecurityTokenHandler().WriteToken(token),
                expiration = token.ValidTo,
                username = appUser.UserName,
                roles
            });
        }

        // ---------------------- ADMIN: GET USERS ----------------------
        [HttpGet("users")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetUsers()
        {
            var users = _userManager.Users.ToList();
            var userDtos = new List<UserDto>();

            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                userDtos.Add(new UserDto
                {
                    Id = user.Id,
                    Name = user.FullName,
                    Email = user.Email,
                    Role = roles.FirstOrDefault() ?? "User"
                });
            }

            return Ok(userDtos);
        }

        // ---------------------- GET SINGLE USER ----------------------
        [HttpGet("users/{id}")]
        [Authorize]
        public async Task<IActionResult> GetUser(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            var roles = await _userManager.GetRolesAsync(user);
            return Ok(new UserDto
            {
                Id = user.Id,
                Name = user.FullName,
                Email = user.Email,
                Role = roles.FirstOrDefault() ?? "User"
            });
        }

        // ---------------------- ADMIN: DELETE USER ----------------------
        [HttpDelete("users/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteUser(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            var result = await _userManager.DeleteAsync(user);
            if (!result.Succeeded) return BadRequest(result.Errors);

            return NoContent();
        }

        // ---------------------- UPDATE USER (ADMIN) ----------------------
        [HttpPut("users/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateUser(string id, [FromBody] UserDto dto)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            // ONLY update allowed fields
            user.FullName = dto.Name;

            if (user.Email != dto.Email)
            {
                user.Email = dto.Email;
                user.NormalizedEmail = _userManager.NormalizeEmail(dto.Email);
            }

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded) return BadRequest(result.Errors);

            var currentRoles = await _userManager.GetRolesAsync(user);

            if (!string.IsNullOrEmpty(dto.Role) && !currentRoles.Contains(dto.Role))
            {
                await _userManager.RemoveFromRolesAsync(user, currentRoles);

                if (!await _roleManager.RoleExistsAsync(dto.Role))
                    await _roleManager.CreateAsync(new IdentityRole(dto.Role));

                await _userManager.AddToRoleAsync(user, dto.Role);
            }

            return NoContent();
        }

        // ---------------------- UPDATE PROFILE (USER) ----------------------
        [HttpPut("profile/{id}")]
        [Authorize]
        public async Task<IActionResult> UpdateProfile(string id, [FromBody] UserDto dto)
        {
            // User can only update themselves
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (currentUserId != id) return Forbid();

            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            user.FullName = dto.Name;

            if (user.Email != dto.Email)
            {
                user.Email = dto.Email;
                user.NormalizedEmail = _userManager.NormalizeEmail(dto.Email);
            }

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded) return BadRequest(result.Errors);

            return NoContent();
        }

        // ---------------------- CHANGE PASSWORD ----------------------
        [HttpPost("change-password/{id}")]
        [Authorize]
        public async Task<IActionResult> ChangePassword(string id, [FromBody] ChangePasswordDTO dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            // User can only change their own password
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (currentUserId != id) return Forbid();

            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            // Verify current password
            if (!await _userManager.CheckPasswordAsync(user, dto.CurrentPassword))
                return BadRequest("Current password is incorrect");

            // Change password
            var result = await _userManager.ChangePasswordAsync(user, dto.CurrentPassword, dto.NewPassword);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return BadRequest(errors);
            }

            return Ok(new { message = "Password changed successfully" });
        }

        // ---------------------- CHANGE EMAIL (WITH CONFIRMATION) ----------------------
        [HttpPost("change-email/{id}")]
        [Authorize]
        public async Task<IActionResult> ChangeEmail(string id, [FromBody] ChangeEmailDTO dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            // User can only change their own email
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (currentUserId != id) return Forbid();

            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            // Verify password for confirmation
            if (!await _userManager.CheckPasswordAsync(user, dto.Password))
                return BadRequest("Password is incorrect");

            // Check if email is already taken
            var existingUser = await _userManager.FindByEmailAsync(dto.NewEmail);
            if (existingUser != null && existingUser.Id != user.Id)
                return BadRequest("Email is already in use");

            // Update email
            var token = await _userManager.GenerateChangeEmailTokenAsync(user, dto.NewEmail);
            var result = await _userManager.ChangeEmailAsync(user, dto.NewEmail, token);
            
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return BadRequest(errors);
            }

            // Update normalized email
            user.NormalizedEmail = _userManager.NormalizeEmail(dto.NewEmail);
            await _userManager.UpdateAsync(user);

            return Ok(new { message = "Email changed successfully" });
        }

        // ---------------------- CHANGE USERNAME ----------------------
        [HttpPost("change-username/{id}")]
        [Authorize]
        public async Task<IActionResult> ChangeUsername(string id, [FromBody] ChangeUsernameDTO dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            // User can only change their own username
            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (currentUserId != id) return Forbid();

            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            // Check if username is already taken
            var existingUser = await _userManager.FindByNameAsync(dto.NewUsername);
            if (existingUser != null && existingUser.Id != user.Id)
                return BadRequest("Username is already taken");

            // Update username
            user.UserName = dto.NewUsername;
            user.NormalizedUserName = _userManager.NormalizeName(dto.NewUsername);
            
            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return BadRequest(errors);
            }

            return Ok(new { message = "Username changed successfully", username = dto.NewUsername });
        }

    }
}