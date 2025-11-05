using System;
using System.Data.SQLite;

class ViewLogs
{
    public static void View(User user)
    {
        try
        {

            using (var conn = new SQLiteConnection("Data Source=Database/urbanmobility.db;Version=3;"))
            {

                conn.Open();
                string checkSql = "SELECT * FROM Logs";

                using (var checkCmd = new SQLiteCommand(checkSql, conn))
                using (var reader = checkCmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            string columnName = reader.GetName(i);
                            object value = reader.GetValue(i);

                            if (columnName.Equals("Username") ||
                                columnName.Equals("Description") ||
                                columnName.Equals("Information") ||
                                columnName.Equals("Suspicious"))
                            {
                                string decrypted = Encryption.Decrypt(value.ToString());
                                Console.Write($"{columnName}: {decrypted} || ");

                            }
                            else
                            {
                                Console.Write($"{columnName}: {value}  ");
                            }
                        }
                        Console.WriteLine();
                    }
                }
                Logger.Log(user, "View logs", "", false);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred while viewing logs: {ex.Message}");
            Logger.Log(user, "View logs", "", false, false);
        }
    }
}
