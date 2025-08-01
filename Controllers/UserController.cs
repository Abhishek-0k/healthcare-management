using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HealtcareApi.Data;
using HealtcareApi.Dtos.User;
using HealtcareApi.Interfaces;
using HealtcareApi.Mappers;
using HealtcareApi.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HealtcareApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly HealthCareContext _context;
        private readonly IUserRepository _userRepo;
        public UserController(HealthCareContext context, IUserRepository userRepo)
        {
            _userRepo = userRepo;
            _context = context;
        }
        [HttpGet]
        public async Task<ActionResult> GetUsers()
        {
            var users = await _userRepo.GetAllAsync();
            var userDtos = users.Select(s => s.ToUserDto());
            return Ok(userDtos);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdateUserDtos updateDtos)
        {
            var user = await _userRepo.UpdateAsync(id, updateDtos);
            if (user == null)
            {
                return NotFound();
            }
            return Ok(user.ToUserDto());
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute]int id)
        {
            var user = await _userRepo.DeleteAsync(id);

            if (user == null)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}