using System;

namespace ITProjectSystem
{
    public static class UserSession
    {
        // 存储当前登录的用户名
        public static string CurrentUsername { get; set; }
        // 存储当前用户的角色 (Admin / User)
        public static string CurrentRole { get; set; }

        // 清除会话（退出登录时用）
        public static void Logout()
        {
            CurrentUsername = null;
            CurrentRole = null;
        }
    }
}