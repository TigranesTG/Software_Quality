using System;
using System.Data.SQLite;
using System.IO;
using System.Collections.Generic;
using System.Threading;

public class CreateOneTimeCode
{
    public static void Create(User user)
    {
        using (var conn = new SQLiteConnection("Data Source=Database/urbanmobility.db;Version=3;"))
        {
            conn.Open();

            string selectSql = "SELECT UserID, Username FROM Users WHERE Role = 'SystemAdmin'";
            var userList = new List<(int Id, string Username)>();

            using (var cmd = new SQLiteCommand(selectSql, conn))
            using (var reader = cmd.ExecuteReader())
            {
                int index = 1;
                Console.WriteLine("SystemAdmin users:");
                while (reader.Read())
                {
                    int id = reader.GetInt32(0);
                    string uname = Encryption.Decrypt(reader.GetString(1));
                    userList.Add((id, uname));
                    Console.WriteLine($"[{index}] {uname} (ID: {id})");
                    index++;
                }

                if (userList.Count == 0)
                {
                    Console.WriteLine("No SystemAdmin users found.");
                    return;
                }
            }

            Console.Write("\nEnter the number of the user to create a restore code for: ");
            if (!int.TryParse(Console.ReadLine(), out int selectedIndex) || selectedIndex < 1 || selectedIndex > userList.Count)
            {
                Console.WriteLine("Invalid selection.");
                return;
            }

            var selectedUser = userList[selectedIndex - 1];
            int selectedId = selectedUser.Id;
            string selectedUsername = selectedUser.Username;

            string checkSql = "SELECT RandomKey FROM Users WHERE UserID = @Id";
            using (var checkCmd = new SQLiteCommand(checkSql, conn))
            {
                checkCmd.Parameters.AddWithValue("@Id", selectedId);
                var keyObj = checkCmd.ExecuteScalar();
                if (keyObj != null && keyObj != DBNull.Value)
                {
                    Console.WriteLine("This user already has a key assigned.");
                    Logger.Log(user, "Create restore code", $"Tried for user {selectedUsername}", false, false);
                    Thread.Sleep(1000);
                    return;
                }
            }

            List<string> backupFiles = new(Directory.GetFiles("Backups", "*.zip"));
            if (backupFiles.Count == 0)
            {
                Console.WriteLine("No backup files found in the Backups folder.");
                Logger.Log(user, "Create restore code", "No backup files found", false, false);
                return;
            }

            Console.WriteLine("\nAvailable backups:");
            for (int i = 0; i < backupFiles.Count; i++)
            {
                Console.WriteLine($"[{i + 1}] {Path.GetFileName(backupFiles[i])}");
            }

            Console.Write("\nEnter the number of the backup file to link: ");
            if (!int.TryParse(Console.ReadLine(), out int backupSelection) || backupSelection < 1 || backupSelection > backupFiles.Count)
            {
                Console.WriteLine("Invalid selection.");
                Logger.Log(user, "Create restore code", "Invalid backup selection", false, false);
                return;
            }

            string backupFile = backupFiles[backupSelection - 1];
            string backupFileName = Path.GetFileName(backupFile);
            string uniqueCode = Guid.NewGuid().ToString();
            string hashedKey = SHAHasher.ComputeSha256Hash($"{uniqueCode}{backupFileName}");

            string updateSql = "UPDATE Users SET RandomKey = @RandomKey WHERE UserID = @Id";
            using (var updateCmd = new SQLiteCommand(updateSql, conn))
            {
                updateCmd.Parameters.AddWithValue("@RandomKey", hashedKey);
                updateCmd.Parameters.AddWithValue("@Id", selectedId);
                updateCmd.ExecuteNonQuery();
            }

            Console.WriteLine($"\nKey for user '{selectedUsername}' and backup '{backupFileName}' created:\n{uniqueCode}");
            Logger.Log(user, "Create restore code", $"Key created for {selectedUsername} with backup {backupFileName}", false);
            Console.WriteLine("Please note the key somewhere. Press any key to continue...");
            Console.ReadKey();
        }
    }
}
