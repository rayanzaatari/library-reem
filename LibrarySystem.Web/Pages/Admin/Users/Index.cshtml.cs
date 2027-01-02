using LibrarySystem.Web;
using Microsoft.Extensions.Localization;
using System.Security.Claims;
using LibrarySystem.Infrastructure.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace LibrarySystem.Web.Pages.Admin.Users;

[Authorize(Roles = AppRoles.Admin)]
public class IndexModel : PageModel
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IStringLocalizer<SharedResource> _localizer;

    public IndexModel(UserManager<ApplicationUser> userManager, IStringLocalizer<SharedResource> localizer)
    {
        _userManager = userManager;
        _localizer = localizer;
    }

    public List<UserRow> Users { get; set; } = [];
    public string[] Roles { get; } = AppRoles.All;
    public string? CurrentUserId { get; private set; }

    [TempData]
    public string? StatusMessage { get; set; }

    [TempData]
    public string? ErrorMessage { get; set; }

    public async Task OnGetAsync()
    {
        CurrentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var users = await _userManager.Users
            .OrderBy(u => u.Email)
            .ToListAsync();

        var rows = new List<UserRow>(users.Count);
        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            rows.Add(new UserRow
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email ?? string.Empty,
                Role = roles.FirstOrDefault() ?? AppRoles.Borrower,
                IsActive = user.IsActive,
                IsCurrentUser = user.Id == CurrentUserId
            });
        }

        Users = rows;
    }

    public async Task<IActionResult> OnPostChangeRoleAsync(string userId, string newRole)
    {
        if (!ModelState.IsValid || string.IsNullOrWhiteSpace(userId))
        {
            ErrorMessage = "User not found.";
            return RedirectToPage();
        }

        CurrentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!AppRoles.All.Contains(newRole))
        {
            ErrorMessage = "Invalid role selected.";
            return RedirectToPage();
        }

        var user = await _userManager.FindByIdAsync(userId);
        if (user is null)
        {
            ErrorMessage = "User not found.";
            return RedirectToPage();
        }

        if (user.Id == CurrentUserId && newRole != AppRoles.Admin)
        {
            ErrorMessage = "You cannot demote your own Admin account.";
            return RedirectToPage();
        }

        var currentRoles = await _userManager.GetRolesAsync(user);
        if (currentRoles.Any())
        {
            var removeResult = await _userManager.RemoveFromRolesAsync(user, currentRoles);
            if (!removeResult.Succeeded)
            {
                ErrorMessage = "Failed to remove existing roles.";
                return RedirectToPage();
            }
        }

        var addResult = await _userManager.AddToRoleAsync(user, newRole);
        if (!addResult.Succeeded)
        {
            ErrorMessage = "Failed to assign the new role.";
            return RedirectToPage();
        }

        await _userManager.UpdateSecurityStampAsync(user);
        StatusMessage = $"Updated role for {user.Email} to {newRole}.";
        return RedirectToPage();
    }

    public async Task<IActionResult> OnPostToggleActiveAsync(string userId)
    {
        if (!ModelState.IsValid || string.IsNullOrWhiteSpace(userId))
        {
            ErrorMessage = "User not found.";
            return RedirectToPage();
        }

        CurrentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        var user = await _userManager.FindByIdAsync(userId);
        if (user is null)
        {
            ErrorMessage = "User not found.";
            return RedirectToPage();
        }

        if (user.Id == CurrentUserId && user.IsActive)
        {
            ErrorMessage = _localizer["Admin_CannotDeactivateSelf"].Value;
            return RedirectToPage();
        }

        user.IsActive = !user.IsActive;
        user.LockoutEnd = user.IsActive ? null : DateTimeOffset.MaxValue;

        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            ErrorMessage = _localizer["Admin_UserStatusUpdateFailed"].Value;
            return RedirectToPage();
        }

        if (!user.IsActive)
        {
            await _userManager.UpdateSecurityStampAsync(user);
        }

        StatusMessage = user.IsActive
            ? $"Activated {user.Email}."
            : $"Deactivated {user.Email}.";
        return RedirectToPage();
    }

    public sealed class UserRow
    {
        public string Id { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public bool IsCurrentUser { get; set; }
    }
}
