using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace CampusRooms.Controllers
{
    public class UserRow
    {
        public string Id { get; set; } = "";
        public string Email { get; set; } = "";
        public bool IsStaff { get; set; }
        public bool IsAdmin { get; set; }
    }

    [Authorize(Roles = "Admin")]
    public class UsersController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;

        public UsersController(UserManager<IdentityUser> userManager)
        {
            _userManager = userManager;
        }

        [HttpGet("users")]
        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = "Users";
            List<IdentityUser> users = _userManager.Users.OrderBy(u => u.Email).ToList();

            List<UserRow> rows = new List<UserRow>();
            foreach (IdentityUser user in users)
            {
                rows.Add(new UserRow
                {
                    Id = user.Id,
                    Email = user.Email ?? user.UserName ?? "",
                    IsStaff = await _userManager.IsInRoleAsync(user, "Staff"),
                    IsAdmin = await _userManager.IsInRoleAsync(user, "Admin")
                });
            }
            return View(rows);
        }

        [HttpPost("users/make-staff/{id}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MakeStaff(string id)
        {
            IdentityUser? user = await _userManager.FindByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            if (await _userManager.IsInRoleAsync(user, "Staff"))
            {
                TempData["Message"] = $"{user.Email} is already Staff";
            }
            else
            {
                IdentityResult result = await _userManager.AddToRoleAsync(user, "Staff");
                TempData["Message"] = result.Succeeded
                    ? $"{user.Email} is now Staff. They must log out and in again to get the new role."
                    : $"Could not make {user.Email} Staff";
            }
            return RedirectToAction("Index");
        }
    }
}
