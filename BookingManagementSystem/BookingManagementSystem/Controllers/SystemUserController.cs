using BookingManagementSystem.Application.DTOs.Requests.SystemUserRequest;
using BookingManagementSystem.Application.Interfaces.Managers;
using Microsoft.AspNetCore.Mvc;

namespace BookingManagementSystem.WebApi.Controllers
{
    [Route("users")]
    public class SystemUserController : Controller
    {
        private readonly ISystemUserManager _systemUserManager;
        public SystemUserController(ISystemUserManager systemUserManager)
        {
            _systemUserManager = systemUserManager;
        }


        [HttpPost]
        public async Task<IActionResult> AddUser([FromBody]SystemUserRequestDto user)
        {
            await _systemUserManager.AddNewUserAsync(user);

            return Ok(new
            {
                User = user,
                Message = "Başarılı şekilde oluşturuldu."
            });
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetUserById([FromRoute]int id)
        {
            var user = await _systemUserManager.GetSystemUserByIdAsync(id);

            return Ok(new
            {
                User = user,
                Message = "Kullanıcı başarılı şekilde getirildi."
            });
        }

        [HttpGet]
        public async Task<IActionResult> GetFilteredUsers([FromQuery]SystemUserFilterRequestDto filter)
        {
            var users = await _systemUserManager.GetFilteredSystemUsersAsync(filter);

            return Ok(new
            {
                Users = users,
                Message = "Filtrelenmiş kullanıcılar başarılı şekilde getirildi."
            });
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateUser([FromRoute]int id, [FromBody]SystemUserRequestDto user)
        {
            await _systemUserManager.UpdateSystemUserAsync(id, user);

            return Ok(new
            {
                User = user,
                Message = "Başarılı şekilde güncellendi."
            });
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> RemoveUser([FromRoute]int id)
        {
            await _systemUserManager.RemoveSystemUserAsync(id);

            return Ok(new
            {
                Id = id,
                Message = "Kullanıcı başarılı şekilde silindi."
            });
        }
    }
}
