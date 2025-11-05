using System.Data.SQLite;

public class ResetUserPassword
{
    public static bool ResetPassword(User olduser, Role role)
    {
        Console.WriteLine($"Please enter the username of the {role} which password is to be changed:");
        string? user = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(user))
        {
            Console.WriteLine("Username cannot be empty.");
            return false;
        }

        string encryptedUser = Encryption.Encrypt(user); // compare hashes because this is a last minute fix, good enough for deterministic encryption

        using (var conn = new SQLiteConnection("Data Source=Database/urbanmobility.db;Version=3;"))
        {
            conn.Open();
            string checkSql = "SELECT Role FROM Users WHERE Username = @Username";

            using (var checkCmd = new SQLiteCommand(checkSql, conn))
            {
                checkCmd.Parameters.AddWithValue("@Username", encryptedUser);
                var roleObj = checkCmd.ExecuteScalar();
                if (roleObj == null || roleObj.ToString() != role.ToString())
                {
                    Console.WriteLine($"User is not a known {role}");
                    Logger.Log(olduser, "Reset service engineer password", "", false, false);
                    return false;
                }
            }

            Console.WriteLine($"Please enter a new temporary password for {role} {user}");
            string? password = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(password))
            {
                Console.WriteLine("Password cannot be empty.");
                return false;
            }

            string updateSql = "UPDATE Users SET PasswordHash = @NewPasswordHash WHERE Username = @Username";
            using (var updateCmd = new SQLiteCommand(updateSql, conn))
            {
                updateCmd.Parameters.AddWithValue("@NewPasswordHash", BCrypt.Net.BCrypt.HashPassword(password));
                updateCmd.Parameters.AddWithValue("@Username", encryptedUser);
                updateCmd.ExecuteNonQuery();
            }

            Console.WriteLine($"Password of {role} {user} changed");
            Logger.Log(olduser, "Reset service engineer password", "", false);
            return true;
        }
    }
}
