namespace AttendanceSystem.Utils
{
    public static class PasswordHasher
    {
        /// <summary>
        /// Genera un hash BCrypt de una contraseña
        /// </summary>
        public static string HashPassword(string password)
        {
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        /// <summary>
        /// Verifica una contraseña contra un hash
        /// </summary>
        public static bool VerifyPassword(string password, string hash)
        {
            return BCrypt.Net.BCrypt.Verify(password, hash);
        }
    }
}
