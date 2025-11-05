using System;
using System.Data.SQLite;

public class RevokeCode
{
    public static void Revoke(User user)
    {
        Console.WriteLine("These users currently have a restore code:");
        string username = null;

        using (var conn = new SQLiteConnection("Data Source=Database/urbanmobility.db;Version=3;"))
        {
            conn.Open();
            string searchQuery = "SELECT UserID, Username FROM Users WHERE RandomKey IS NOT NULL";
            using (var cmd = new SQLiteCommand(searchQuery, conn))
            using (var reader = cmd.ExecuteReader())
            {
                int count = 0;
                while (reader.Read())
                {
                    int id = reader.GetInt32(0);
                    username = Encryption.Decrypt(reader.GetString(1));

                    Console.WriteLine($"{id}: {username}");
                    count++;
                }

                if (count == 0)
                {
                    Console.WriteLine("No users with a restore code found.");
                    return;
                }
            }

            Console.Write("\nEnter the ID of the user to revoke the restore code from: ");
            string input = Console.ReadLine();

            if (int.TryParse(input, out int userId))
            {
                string updateQuery = "UPDATE Users SET RandomKey = NULL WHERE UserID = @id";
                using (var updateCmd = new SQLiteCommand(updateQuery, conn))
                {
                    updateCmd.Parameters.AddWithValue("@id", userId);
                    int rowsAffected = updateCmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        Console.WriteLine("Restore code successfully revoked.");
                        Logger.Log(user, "Revoke restore key", $"Revoked restore key of {username}", false, true);
                    }
                    else
                        Console.WriteLine("No user found with that ID or code already revoked.");
                }
            }
            else
            {
                Console.WriteLine("Invalid ID entered.");
            }
        }
    }
}
