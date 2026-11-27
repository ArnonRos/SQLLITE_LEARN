using PlaylistApp.Models;

namespace PlaylistApp.Services;

// משתנה סטטי גלובלי - שומר את המשתמש המחובר
public static class UserSession
{
    public static User CurrentUser { get; set; }
    public static bool IsAdmin => CurrentUser?.UserRole == "Admin";
}
