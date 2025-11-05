using System.Data.SQLite;
using System.IO.Compression;

public class RestoreBackup
{
    public static void Restore(User user)
    {
        List<string> fileList = new(Directory.GetFiles("Backups"));

        Console.WriteLine("Please select the number of the backup you would like to restore.");
        int count = 1;
        foreach (string file in fileList)
        {
            Console.WriteLine($"[{count}] {file}");
            count++;
        }
        string input = Console.ReadLine();
        int numberInput;
        try
        {
            numberInput = Convert.ToInt32(input);

            if (numberInput < 1 || numberInput > fileList.Count)
            {
                Console.WriteLine("There is no filepath with that number");
                Logger.Log(user, "Restore backup", "", false, false);
                Thread.Sleep(1000);
                return;
            }
        }
        catch (FormatException)
        {
            Console.WriteLine("That is not a valid number");
            Thread.Sleep(1000);
            return;
        }

        if (user.Role == Role.SuperAdmin)
        {
            Console.WriteLine("Backing up current database...");
            BackupSystem.Backup(user);
            Console.WriteLine();

            string filepath = fileList[numberInput - 1];
            string restoreTarget = Path.Combine("Database", "urbanmobility.db");

            string tempDirectory = Path.Combine("TempRestore");
            Directory.CreateDirectory(tempDirectory);

            ZipFile.ExtractToDirectory(filepath, tempDirectory, overwriteFiles: true);
            string extractedDbPath = Path.Combine(tempDirectory, "urbanmobility.db");

            Console.WriteLine("Restoring...");
            GC.Collect();
            GC.WaitForPendingFinalizers();

            File.Replace(extractedDbPath, restoreTarget, null);
            Directory.Delete(tempDirectory, recursive: true);

            Console.WriteLine("Succesfully restored backup");
            Logger.Log(user, "Restore backup", "", false);
            Thread.Sleep(2000);
            return;
        }

        Console.WriteLine("Please enter your one-time key");
        string oneTimeKey = Console.ReadLine().Trim();

        if (string.IsNullOrWhiteSpace(oneTimeKey))
        {
            Console.WriteLine("Invalid key");
        }

        string fullKey = SHAHasher.ComputeSha256Hash($"{oneTimeKey}{Path.GetFileName(fileList[numberInput - 1])}");
        bool validated = false;

        using (var conn = new SQLiteConnection("Data Source=Database/urbanmobility.db;Version=3;"))
        {
            conn.Open();

            string sql = "SELECT RandomKey, Username FROM Users";
            using (var cmd = new SQLiteCommand(sql, conn))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    string encryptedUsername = reader.GetString(1);
                    string decryptedUsername = Encryption.Decrypt(encryptedUsername);

                    if (decryptedUsername == user.UserName)
                    {
                        var keyObj = reader["RandomKey"];
                        if (keyObj != DBNull.Value && keyObj.ToString() == fullKey)
                        {
                            validated = true;
                            string removeSql = "UPDATE Users SET RandomKey = NULL WHERE Username = @Username";
                            using (var removeCmd = new SQLiteCommand(removeSql, conn))
                            {
                                removeCmd.Parameters.AddWithValue("@Username", encryptedUsername);
                                removeCmd.ExecuteNonQuery();
                            }
                            break;
                        }
                    }
                }
            }
        }

        if (validated)
        {
            Console.WriteLine("Backing up current database...");
            BackupSystem.Backup(user);
            Console.WriteLine();

            string filepath = fileList[numberInput - 1];
            string restoreTarget = Path.Combine("Database", "urbanmobility.db");

            string tempDirectory = Path.Combine("TempRestore");
            Directory.CreateDirectory(tempDirectory);

            ZipFile.ExtractToDirectory(filepath, tempDirectory, overwriteFiles: true);
            string extractedDbPath = Path.Combine(tempDirectory, "urbanmobility.db");

            Console.WriteLine("Restoring...");
            GC.Collect();
            GC.WaitForPendingFinalizers();

            File.Replace(extractedDbPath, restoreTarget, null);
            Directory.Delete(tempDirectory, recursive: true);

            Console.WriteLine("Succesfully restored backup");
            Logger.Log(user, "Restore backup", "", false);
            Thread.Sleep(2000);
            return;
        }
        else
        {
            Console.WriteLine("You are not authorized to restore this backup.");
            Logger.Log(user, "Restore backup", "", false, false);
            Thread.Sleep(2000);
            return;
        }
    }
}