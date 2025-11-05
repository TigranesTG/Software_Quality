using System;
using System.Data.SQLite;

public class Logger
{
    public static void Log(User user, string desc, string info, bool? suspicious, bool ActionCorrectlyExecuted = true)
    {
        if (suspicious == null)
        {
            suspicious = Detective(info);
            if (suspicious == true)
            {
                info = $"{info} [There were multiple login attempts]";
            }
        }

        using (var conn = new SQLiteConnection("Data Source=Database/urbanmobility.db;Version=3;"))
        {
            conn.Open();
            string insertSql = "INSERT INTO Logs (Username, Description, Information, Suspicious, Date, Time, ActionCorrectlyExecuted) VALUES (@Username, @Description, @Information, @Suspicious, @Date, @Time, @ActionCorrectlyExecuted)";

            using (var insertCmd = new SQLiteCommand(insertSql, conn))
            {
                insertCmd.Parameters.AddWithValue("@Username", Encryption.Encrypt(user.UserName));
                insertCmd.Parameters.AddWithValue("@Description", Encryption.Encrypt(desc));
                insertCmd.Parameters.AddWithValue("@Information", Encryption.Encrypt(info));
                insertCmd.Parameters.AddWithValue("@Suspicious", Encryption.Encrypt((bool)suspicious ? "Yes" : "No"));
                insertCmd.Parameters.AddWithValue("@Date", DateTime.UtcNow.Date.ToString("yyyy-MM-dd"));
                insertCmd.Parameters.AddWithValue("@Time", DateTime.UtcNow.ToString("HH:mm:ss") + "Z");
                insertCmd.Parameters.AddWithValue("@ActionCorrectlyExecuted", ActionCorrectlyExecuted ? "Yes" : "No");

                insertCmd.ExecuteNonQuery();
            }
        }
    }

    private static bool Detective(string info)
    {
        string connectionString = "Data Source=Database/urbanmobility.db;Version=3;";
        using (var conn = new SQLiteConnection(connectionString))
        {
            conn.Open();
            string searchQuery = "SELECT Information FROM Logs";

            using (var cmd = new SQLiteCommand(searchQuery, conn))
            using (var reader = cmd.ExecuteReader())
            {
                int count = 0;
                while (reader.Read())
                {
                    string decrypted = Encryption.Decrypt(reader["Information"].ToString());
                    if (decrypted == info)
                    {
                        count++;
                        if (count >= 3)
                            return true;
                    }
                }
                return false;
            }
        }
    }

    public static void CheckSuspiciousActivity()
    {
        using (var conn = new SQLiteConnection("Data Source=Database/urbanmobility.db;Version=3;"))
        {
            conn.Open();
            string selectSql = "SELECT * FROM Logs";

            using (var selectCmd = new SQLiteCommand(selectSql, conn))
            using (var reader = selectCmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    string suspicious = Encryption.Decrypt(reader["Suspicious"].ToString());
                    if (suspicious != "Yes")
                        continue;

                    string id = reader["LogID"].ToString();
                    string date = reader["Date"].ToString();
                    string time = reader["Time"].ToString();
                    string username = Encryption.Decrypt(reader["Username"].ToString());
                    string description = Encryption.Decrypt(reader["Description"].ToString());
                    string info = Encryption.Decrypt(reader["Information"].ToString());

                    Console.WriteLine($"\x1b[31;1m[Suspicious log with ID {id}] {date} {time} - {username}: {description} | {info}\x1b[0m");
                }
            }
        }
    }
}
