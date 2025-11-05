using System;
using System.Data.SQLite;
using System.IO;
using System.IO.Compression;
using System.Threading;

public class BackupSystem
{
    public static void Backup(User user)
    {
        try
        {
            string zipFilepath = $"Backups/urbanmobility-BACKUP-{DateTime.Now:yyyy-MM-dd_HH-mm-ss}.zip";
            string file = "Database/urbanmobility.db";

            Directory.CreateDirectory("Backups");

            string tempDirectory = Path.Combine("TempRestore");
            Directory.CreateDirectory(tempDirectory);

            string tempCopyFile = Path.Combine(tempDirectory, "urbanmobility.db");
            File.Copy(file, tempCopyFile, overwrite: true);

            using (ZipArchive zip = ZipFile.Open(zipFilepath, ZipArchiveMode.Create))
            {
                zip.CreateEntryFromFile(tempCopyFile, "urbanmobility.db");
            }

            File.Delete(tempCopyFile);
            Directory.Delete(tempDirectory, recursive: true);

            Console.WriteLine("Back up successful");
            Logger.Log(user, "Back up system", "", false);
            Thread.Sleep(2000);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Backup failed: {ex.Message}");
            Logger.Log(user, "Back up system", $"Exception: {ex.Message}", false, false);
        }
    }
}