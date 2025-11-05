using System;
using System.Data;
using System.Data.SQLite;
using System.IO;
using BCrypt.Net;

namespace UrbanMobility.Database
{
    public class DatabaseInitializer
    {
        private const string DbFileName = "Database/urbanmobility.db";
        private const string ConnectionString = "Data Source=" + DbFileName + ";Version=3;";

        public static void Initialize()
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(DbFileName));
                bool dbExists = File.Exists(DbFileName);

                Console.WriteLine($"Database file path: {Path.GetFullPath(DbFileName)}");

                if (!dbExists)
                {
                    SQLiteConnection.CreateFile(DbFileName);
                }

                using (var connection = new SQLiteConnection(ConnectionString))
                {
                    connection.Open();

                    CreateUsersTable(connection);
                    CreateTravellersTable(connection);
                    CreateScootersTable(connection);
                    CreateLogsTable(connection);


                    connection.Close();
                }
                exampledata();
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred while initializing the database: " + ex.Message);
            }
        }

        // public static void DropUsersTable()
        // {
        //     using (var conn = new SQLiteConnection("Data Source=urbanmobility.db;Version=3;"))
        //     {
        //         conn.Open();
        //         string sql = "DROP TABLE IF EXISTS Users;";
        //         using (var cmd = new SQLiteCommand(sql, conn))
        //         {
        //             cmd.ExecuteNonQuery();
        //         }
        //     }
        // }
        private static void CreateUsersTable(SQLiteConnection conn)
        {
            string sql = @"
                CREATE TABLE IF NOT EXISTS Users (
                    UserID INTEGER PRIMARY KEY AUTOINCREMENT,
                    Username TEXT,
                    PasswordHash TEXT NOT NULL,
                    Role TEXT NOT NULL,
                    FirstName TEXT,
                    LastName TEXT,
                    RegistrationDate TEXT,
                    RandomKey TEXT
                );";
            new SQLiteCommand(sql, conn).ExecuteNonQuery();
        }

        private static void CreateTravellersTable(SQLiteConnection conn)
        {
            string sql = @"
                CREATE TABLE IF NOT EXISTS Travellers (
                    CustomerID INTEGER PRIMARY KEY AUTOINCREMENT,
                    FirstName TEXT NOT NULL,
                    LastName TEXT NOT NULL,
                    BirthDate TEXT NOT NULL,
                    Gender TEXT NOT NULL,
                    StreetName TEXT NOT NULL,
                    HouseNumber TEXT NOT NULL,
                    ZipCode TEXT NOT NULL,
                    City TEXT NOT NULL,
                    Email TEXT NOT NULL,
                    PhoneNumber TEXT NOT NULL,
                    DrivingLicenseNumber TEXT NOT NULL,
                    RegistrationDate TEXT NOT NULL
                );";
            new SQLiteCommand(sql, conn).ExecuteNonQuery();
        }
        private static void CreateScootersTable(SQLiteConnection conn)
        {
            string sql = @"
                CREATE TABLE IF NOT EXISTS Scooters (
                    ScooterID INTEGER PRIMARY KEY AUTOINCREMENT,
                    Brand TEXT NOT NULL,
                    Model TEXT NOT NULL,
                    SerialNumber TEXT NOT NULL UNIQUE,
                    TopSpeed INTEGER NOT NULL,
                    BatteryCapacity INTEGER NOT NULL,
                    StateOfCharge INTEGER NOT NULL,
                    TargetStateOfCharge INTEGER NOT NULL,
                    Location TEXT NOT NULL,
                    OutOfServiceReason TEXT,
                    Mileage INTEGER NOT NULL,
                    LastMaintenanceDate TEXT NOT NULL,
                    InServiceDate TEXT NOT NULL
                );";
            new SQLiteCommand(sql, conn).ExecuteNonQuery();
        }
        private static void CreateLogsTable(SQLiteConnection conn)
        {
            string sql = @"
                CREATE TABLE IF NOT EXISTS Logs (
                    LogID INTEGER PRIMARY KEY AUTOINCREMENT,
                    Date TEXT NOT NULL,
                    Time TEXT NOT NULL,
                    Username TEXT,
                    Description TEXT NOT NULL,
                    Information TEXT,
                    Suspicious TEXT NOT NULL,
                    ActionCorrectlyExecuted TEXT NOT NULL
                );";
            new SQLiteCommand(sql, conn).ExecuteNonQuery();
        }

        public static bool ChangePassword(User user, string password)
        {
            try
            {
                using (var conn = new SQLiteConnection("Data Source=Database/urbanmobility.db;Version=3;"))
                {
                    conn.Open();
                    string sql = "UPDATE Users SET PasswordHash = @NewPasswordHash WHERE Username = @Username";
                    using (var cmd = new SQLiteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@NewPasswordHash", password);
                        cmd.Parameters.AddWithValue("@Username", user.UserName);
                        cmd.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("An error occurred while changing the password: " + ex.Message);
                return false;
            }
        }

        private static void exampledata()
        {
            using (var conn = new SQLiteConnection("Data Source=Database/urbanmobility.db;Version=3;"))
            {
                conn.Open();

                // --- SCOOTERS ---
                string scooterSql = @"INSERT OR IGNORE INTO Scooters 
                    (Model, SerialNumber, TopSpeed, BatteryCapacity, StateOfCharge, TargetStateOfCharge, Location, OutOfServiceReason, Mileage, LastMaintenanceDate)
                    VALUES (@Model, @SerialNumber, @TopSpeed, @BatteryCapacity, @StateOfCharge, @TargetStateOfCharge, @Location, @OutOfServiceReason, @Mileage, @LastMaintenanceDate);";

                using (var cmd = new SQLiteCommand(scooterSql, conn))
                {
                    // Scooter 1
                    cmd.Parameters.AddWithValue("@Model", "UrbanX1");
                    cmd.Parameters.AddWithValue("@SerialNumber", "UX1001");
                    cmd.Parameters.AddWithValue("@TopSpeed", 25);
                    cmd.Parameters.AddWithValue("@BatteryCapacity", 500);
                    cmd.Parameters.AddWithValue("@StateOfCharge", 80);
                    cmd.Parameters.AddWithValue("@TargetStateOfCharge", 100);
                    cmd.Parameters.AddWithValue("@Location", "Berlin");
                    cmd.Parameters.AddWithValue("@OutOfServiceReason", DBNull.Value);
                    cmd.Parameters.AddWithValue("@Mileage", 1200);
                    cmd.Parameters.AddWithValue("@LastMaintenanceDate", DateTime.Now.AddDays(-10).ToString("yyyy-MM-dd"));
                    cmd.ExecuteNonQuery();

                    // Scooter 2
                    cmd.Parameters["@Model"].Value = "Speedster";
                    cmd.Parameters["@SerialNumber"].Value = "SP2002";
                    cmd.Parameters["@TopSpeed"].Value = 30;
                    cmd.Parameters["@BatteryCapacity"].Value = 600;
                    cmd.Parameters["@StateOfCharge"].Value = 60;
                    cmd.Parameters["@TargetStateOfCharge"].Value = 90;
                    cmd.Parameters["@Location"].Value = "Hamburg";
                    cmd.Parameters["@OutOfServiceReason"].Value = DBNull.Value;
                    cmd.Parameters["@Mileage"].Value = 800;
                    cmd.Parameters["@LastMaintenanceDate"].Value = DateTime.Now.AddDays(-20).ToString("yyyy-MM-dd");
                    cmd.ExecuteNonQuery();

                    // Scooter 3
                    cmd.Parameters["@Model"].Value = "EcoRide";
                    cmd.Parameters["@SerialNumber"].Value = "ER3003";
                    cmd.Parameters["@TopSpeed"].Value = 22;
                    cmd.Parameters["@BatteryCapacity"].Value = 450;
                    cmd.Parameters["@StateOfCharge"].Value = 95;
                    cmd.Parameters["@TargetStateOfCharge"].Value = 100;
                    cmd.Parameters["@Location"].Value = "Munich";
                    cmd.Parameters["@OutOfServiceReason"].Value = "Battery issue";
                    cmd.Parameters["@Mileage"].Value = 1500;
                    cmd.Parameters["@LastMaintenanceDate"].Value = DateTime.Now.AddDays(-5).ToString("yyyy-MM-dd");
                    cmd.ExecuteNonQuery();

                    // Scooter 4
                    cmd.Parameters["@Model"].Value = "CityRunner";
                    cmd.Parameters["@SerialNumber"].Value = "CR4004";
                    cmd.Parameters["@TopSpeed"].Value = 28;
                    cmd.Parameters["@BatteryCapacity"].Value = 550;
                    cmd.Parameters["@StateOfCharge"].Value = 70;
                    cmd.Parameters["@TargetStateOfCharge"].Value = 100;
                    cmd.Parameters["@Location"].Value = "Cologne";
                    cmd.Parameters["@OutOfServiceReason"].Value = DBNull.Value;
                    cmd.Parameters["@Mileage"].Value = 950;
                    cmd.Parameters["@LastMaintenanceDate"].Value = DateTime.Now.AddDays(-15).ToString("yyyy-MM-dd");
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static User LoginDB(string username, string password)
        {
            using (var conn = new SQLiteConnection("Data Source=Database/urbanmobility.db;Version=3;"))
            {
                conn.Open();
                string sql = "SELECT * FROM Users";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            if (Encryption.Decrypt(reader.GetString(1)).Contains(username))
                            {
                                string storedHash = reader["PasswordHash"].ToString();
                                // Use BCrypt to verify the password
                                if (BCrypt.Net.BCrypt.Verify(password, storedHash))
                                {
                                    // Create and return the User object
                                    return new User(
                                        reader.GetInt32(0),
                                        Encryption.Decrypt(reader["Username"].ToString()),
                                        storedHash,
                                        Enum.Parse<Role>(reader["Role"].ToString()),
                                        reader["FirstName"] == DBNull.Value ? null : Encryption.Decrypt(reader["FirstName"].ToString()),
                                        reader["LastName"] == DBNull.Value ? null : Encryption.Decrypt(reader["LastName"].ToString())
                                    );
                                }
                            }
                        }
                    }
                }
                return null;
            }
        }

        public static void DisplayAllUsersAndRoles(User user)
        {
            using (var conn = new SQLiteConnection("Data Source=Database/urbanmobility.db;Version=3;"))
            {
                conn.Open();
                string sql = "SELECT Username, Role FROM Users";
                using (var cmd = new SQLiteCommand(sql, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    Console.WriteLine("Username\tRole");
                    Console.WriteLine("-------------------------");
                    while (reader.Read())
                    {
                        string username = Encryption.Decrypt(reader["Username"].ToString());
                        string role = reader["Role"].ToString();
                        Console.WriteLine($"{username}\t{role}");
                    }
                }
            }
            Logger.Log(user, "List all users", "", false);
        }

        public static bool DeleteUserByID(int userID, Role roletodelete)
        {
            using (var conn = new SQLiteConnection("Data Source=Database/urbanmobility.db;Version=3;"))
            {
                conn.Open();

                // First, check if the user exists and is a ServiceEngineer
                string checkSql = "SELECT Role FROM Users WHERE UserID = @UserID";
                using (var checkCmd = new SQLiteCommand(checkSql, conn))
                {
                    checkCmd.Parameters.AddWithValue("@Role", roletodelete);
                    checkCmd.Parameters.AddWithValue("@UserID", userID);
                    var roleObj = checkCmd.ExecuteScalar();
                    if (roleObj == null)
                    {
                        Console.WriteLine("User not found.");
                        return false;
                    }
                    if (roleObj.ToString() != roletodelete.ToString())
                    {
                        // If the user is not a Service Engineer, return false
                        {
                            Console.WriteLine("User is not a Service Engineer.");
                            return false;
                        }
                    }

                    // If check passed, delete the user
                    string deleteSql = "DELETE FROM Users WHERE UserID = @UserID";
                    using (var deleteCmd = new SQLiteCommand(deleteSql, conn))
                    {
                        deleteCmd.Parameters.AddWithValue("@UserID", userID);
                        int rows = deleteCmd.ExecuteNonQuery();
                        if (rows > 0)
                        {
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                }
            }
        }

        public static bool AddUser(User user)
        {
            using (var conn = new SQLiteConnection("Data Source=Database/urbanmobility.db;Version=3;"))
            {
                conn.Open();
                string sql = @"INSERT OR IGNORE INTO Users 
                    (Username, PasswordHash, Role, FirstName, LastName, RegistrationDate) 
                    VALUES (@Username, @PasswordHash, @Role, @FirstName, @LastName, @RegistrationDate);";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Username", user.UserName);
                    cmd.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);
                    cmd.Parameters.AddWithValue("@Role", user.Role.ToString());

                    cmd.Parameters.AddWithValue("@FirstName", user.FirstName ?? "");
                    cmd.Parameters.AddWithValue("@LastName", user.LastName ?? "");
                    cmd.Parameters.AddWithValue("@RegistrationDate", DateTime.Now);

                    try
                    {
                        cmd.ExecuteNonQuery();
                        Console.WriteLine("User added successfully.");
                        return true;
                    }
                    catch (SQLiteException ex)
                    {
                        Console.WriteLine("Failed to add User: " + ex.Message);
                        return false;
                    }
                }
            }
        }

        public static User DecryptSearchUser(string usernamePart, Role role)
        {
            using (var conn = new SQLiteConnection("Data Source=Database/urbanmobility.db;Version=3;"))
            {
                conn.Open();
                string sql = @"SELECT * FROM Users";
                using (var cmd = new SQLiteCommand(sql, conn))
                {

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            if (Encryption.Decrypt(reader.GetString(1)).Contains(usernamePart) && (Role)Enum.Parse(typeof(Role), reader.GetString(3)) == role)
                            {
                                return new User(reader.GetInt32(0), reader.GetString(1), reader.GetString(2), (Role)Enum.Parse(typeof(Role), reader.GetString(3)), reader.GetString(4), reader.GetString(5));
                            }
                        }
                    }
                }
            }
            return null;
        }

        public static bool UpdateUser(int userID, User updatedUser)
        {
            using (var conn = new SQLiteConnection("Data Source=Database/urbanmobility.db;Version=3;"))
            {
                conn.Open();
                string sql = @"
                    UPDATE Users 
                    SET Username = @NewUsername, 
                        PasswordHash = @NewPasswordHash, 
                        FirstName = @NewFirstName, 
                        LastName = @NewLastName
                    WHERE UserID = @UserID";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@UserID", userID);
                    cmd.Parameters.AddWithValue("@NewUsername", updatedUser.UserName);
                    cmd.Parameters.AddWithValue("@NewPasswordHash", updatedUser.PasswordHash);
                    cmd.Parameters.AddWithValue("@NewFirstName", updatedUser.FirstName);
                    cmd.Parameters.AddWithValue("@NewLastName", updatedUser.LastName);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
            }
        }


        public static bool AddTraveller(Traveller newTraveller)
        {
            using (var conn = new SQLiteConnection("Data Source=Database/urbanmobility.db;Version=3;"))
            {
                conn.Open();
                string sql = @"INSERT OR IGNORE INTO Travellers 
                    (FirstName, LastName, BirthDate, Gender, StreetName, HouseNumber, ZipCode, City, Email, PhoneNumber, DrivingLicenseNumber, RegistrationDate) 
                    VALUES (@FirstName, @LastName, @BirthDate, @Gender, @StreetName, @HouseNumber, @ZipCode, @City, @Email, @PhoneNumber, @DrivingLicenseNumber, @RegistrationDate);";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@FirstName", newTraveller.FirstName);
                    cmd.Parameters.AddWithValue("@LastName", newTraveller.LastName);
                    cmd.Parameters.AddWithValue("@BirthDate", newTraveller.BirthDate);
                    cmd.Parameters.AddWithValue("@Gender", newTraveller.Gender);
                    cmd.Parameters.AddWithValue("@StreetName", newTraveller.StreetName);
                    cmd.Parameters.AddWithValue("@HouseNumber", newTraveller.HouseNumber);
                    cmd.Parameters.AddWithValue("@ZipCode", newTraveller.ZipCode);
                    cmd.Parameters.AddWithValue("@City", newTraveller.City);
                    cmd.Parameters.AddWithValue("@Email", newTraveller.Email);
                    cmd.Parameters.AddWithValue("@PhoneNumber", newTraveller.PhoneNumber);
                    cmd.Parameters.AddWithValue("@DrivingLicenseNumber", newTraveller.DrivingLicenseNumber);
                    cmd.Parameters.AddWithValue("@RegistrationDate", DateTime.Now);
                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        return true;
                    }
                    else
                    {
                        Console.WriteLine("No traveller found with that driving license number.");
                        return false;
                    }
                }
            }
        }

        public static bool UpdateTraveller(int CustomerID, Traveller updateTraveller)
        {
            using (var conn = new SQLiteConnection("Data Source=Database/urbanmobility.db;Version=3;"))
            {
                conn.Open();
                string sql = @"
                    UPDATE Travellers
                    SET 
                        FirstName = @FirstName,
                        LastName = @LastName,
                        BirthDate = @BirthDate,
                        Gender = @Gender,
                        StreetName = @StreetName,
                        HouseNumber = @HouseNumber,
                        ZipCode = @ZipCode,
                        City = @City,
                        Email = @Email,
                        PhoneNumber = @PhoneNumber,
                        DrivingLicenseNumber = @DrivingLicenseNumber
                    WHERE CustomerID = @CustomerID;";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("CustomerID", CustomerID);
                    cmd.Parameters.AddWithValue("@FirstName", updateTraveller.FirstName);
                    cmd.Parameters.AddWithValue("@LastName", updateTraveller.LastName);
                    cmd.Parameters.AddWithValue("@BirthDate", updateTraveller.BirthDate);
                    cmd.Parameters.AddWithValue("@Gender", updateTraveller.Gender);
                    cmd.Parameters.AddWithValue("@StreetName", updateTraveller.StreetName);
                    cmd.Parameters.AddWithValue("@HouseNumber", updateTraveller.HouseNumber);
                    cmd.Parameters.AddWithValue("@ZipCode", updateTraveller.ZipCode);
                    cmd.Parameters.AddWithValue("@City", updateTraveller.City);
                    cmd.Parameters.AddWithValue("@Email", updateTraveller.Email);
                    cmd.Parameters.AddWithValue("@PhoneNumber", updateTraveller.PhoneNumber);
                    cmd.Parameters.AddWithValue("@DrivingLicenseNumber", updateTraveller.DrivingLicenseNumber);
                    cmd.ExecuteNonQuery();
                }

                return true;
            }
        }

        // ...existing code...
        public static Traveller SearchTraveller(string input)
        {
            using (var conn = new SQLiteConnection("Data Source=Database/urbanmobility.db;Version=3;"))
            {
                conn.Open();
                string sql = "SELECT * FROM Travellers";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int intinput;
                            if (int.TryParse(input, out intinput))
                            {
                                if (reader.GetInt32(0) == intinput)
                                {
                                    return new Traveller(reader.GetInt32(0), reader.GetString(1), reader.GetString(2), reader.GetString(3), reader.GetString(4), reader.GetString(5), reader.GetString(6), reader.GetString(7), (City)Enum.Parse(typeof(City), reader.GetString(8), true), reader.GetString(9), reader.GetString(10), reader.GetString(11));
                                }
                            }
                            else if (Encryption.Decrypt(reader.GetString(1)).Contains(input) || Encryption.Decrypt(reader.GetString(2)).Contains(input) || Encryption.Decrypt(reader.GetString(11)).Contains(input))
                            {
                                return new Traveller(reader.GetInt32(0), reader.GetString(1), reader.GetString(2), reader.GetString(3), reader.GetString(4), reader.GetString(5), reader.GetString(6), reader.GetString(7), (City)Enum.Parse(typeof(City), reader.GetString(8), true), reader.GetString(9), reader.GetString(10), reader.GetString(11));
                            }
                        }
                    }
                }
            }
            Console.WriteLine("No Traveller found with that driverlicense number");
            return null;
        }

        public static bool DeleteTraveller(int CustomerID)
        {
            using (var conn = new SQLiteConnection("Data Source=Database/urbanmobility.db;Version=3;"))
            {
                conn.Open();

                // Check if the traveller exists
                string checkSql = "SELECT * FROM Travellers WHERE CustomerID = @CustomerID";
                using (var checkCmd = new SQLiteCommand(checkSql, conn))
                {
                    checkCmd.Parameters.AddWithValue("@CustomerID", CustomerID);
                    var drivingLicenseNumberObj = checkCmd.ExecuteScalar();
                    if (drivingLicenseNumberObj == null)
                    {
                        Console.WriteLine("Traveller not found.");
                        return false;
                    }
                }

                // If check passed, delete the traveller
                string deleteSql = "DELETE FROM Travellers WHERE CustomerID = @CustomerID";
                using (var deleteCmd = new SQLiteCommand(deleteSql, conn))
                {
                    deleteCmd.Parameters.AddWithValue("@CustomerID", CustomerID);
                    int rows = deleteCmd.ExecuteNonQuery();
                    if (rows > 0)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
            }
        }

        public static bool AddScooter(Scooter newScooter)
        {
            using (var conn = new SQLiteConnection("Data Source=Database/urbanmobility.db;Version=3;"))
            {
                conn.Open();
                string sql = @"INSERT OR IGNORE INTO Scooters 
                    (Brand, Model, SerialNumber, TopSpeed, BatteryCapacity, StateOfCharge, TargetStateOfCharge, Location, OutOfServiceReason, Mileage, LastMaintenanceDate, InServiceDate)
                    VALUES (@Brand, @Model, @SerialNumber, @TopSpeed, @BatteryCapacity, @StateOfCharge, @TargetStateOfCharge, @Location, @OutOfServiceReason, @Mileage, @LastMaintenanceDate, @InServiceDate);";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Brand", newScooter.Brand);
                    cmd.Parameters.AddWithValue("@Model", newScooter.Model);
                    cmd.Parameters.AddWithValue("@SerialNumber", newScooter.SerialNumber);
                    cmd.Parameters.AddWithValue("@TopSpeed", newScooter.TopSpeed);
                    cmd.Parameters.AddWithValue("@BatteryCapacity", newScooter.BatteryCapacity);
                    cmd.Parameters.AddWithValue("@StateOfCharge", newScooter.StateOfCharge);
                    cmd.Parameters.AddWithValue("@TargetStateOfCharge", newScooter.TargetStateOfCharge);
                    cmd.Parameters.AddWithValue("@Location", newScooter.Location);
                    cmd.Parameters.AddWithValue("@OutOfServiceReason", newScooter.OutOfServiceReason);
                    cmd.Parameters.AddWithValue("@Mileage", newScooter.Mileage);
                    cmd.Parameters.AddWithValue("@LastMaintenanceDate", newScooter.LastMaintenanceDate);
                    cmd.Parameters.AddWithValue("@InServiceDate", DateTime.Now);
                    cmd.ExecuteNonQuery();
                }

                return true;
            }
        }

        public static bool UpdateScooter(string oldSerialNumber, Scooter updateScooter)
        {
            using (var conn = new SQLiteConnection("Data Source=Database/urbanmobility.db;Version=3;"))
            {
                conn.Open();
                string sql = @"
                    UPDATE Scooters 
                    SET Brand = @Brand,
                        Model = @Model, 
                        SerialNumber = @NewSerialNumber, 
                        TopSpeed = @TopSpeed, 
                        BatteryCapacity = @BatteryCapacity, 
                        StateOfCharge = @StateOfCharge, 
                        TargetStateOfCharge = @TargetStateOfCharge, 
                        Location = @Location, 
                        OutOfServiceReason = @OutOfServiceReason, 
                        Mileage = @Mileage, 
                        LastMaintenanceDate = @LastMaintenanceDate 
                    WHERE SerialNumber = @OldSerialNumber;";

                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@Brand", updateScooter.Brand);
                    cmd.Parameters.AddWithValue("@Model", updateScooter.Model);
                    cmd.Parameters.AddWithValue("@NewSerialNumber", updateScooter.SerialNumber);
                    cmd.Parameters.AddWithValue("@TopSpeed", updateScooter.TopSpeed);
                    cmd.Parameters.AddWithValue("@BatteryCapacity", updateScooter.BatteryCapacity);
                    cmd.Parameters.AddWithValue("@StateOfCharge", updateScooter.StateOfCharge);
                    cmd.Parameters.AddWithValue("@TargetStateOfCharge", updateScooter.TargetStateOfCharge);
                    cmd.Parameters.AddWithValue("@Location", updateScooter.Location);
                    cmd.Parameters.AddWithValue("@OutOfServiceReason", updateScooter.OutOfServiceReason);
                    cmd.Parameters.AddWithValue("@Mileage", updateScooter.Mileage);
                    cmd.Parameters.AddWithValue("@LastMaintenanceDate", updateScooter.LastMaintenanceDate);
                    cmd.Parameters.AddWithValue("@OldSerialNumber", oldSerialNumber);
                    cmd.ExecuteNonQuery();
                }

                return true;
            }
        }

        public static Scooter SearchScooter(string serialNumber)
        {
            using (var conn = new SQLiteConnection("Data Source=Database/urbanmobility.db;Version=3;"))
            {
                conn.Open();
                string sql = "SELECT ScooterID, Brand, Model, SerialNumber, TopSpeed, BatteryCapacity, StateOfCharge, TargetStateOfCharge, Location, OutOfServiceReason, Mileage, LastMaintenanceDate FROM Scooters WHERE SerialNumber = @SerialNumber";
                using (var cmd = new SQLiteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@SerialNumber", serialNumber);

                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Scooter(reader.GetString(1), reader.GetString(2), reader.GetString(3), reader.GetInt32(4), reader.GetInt32(5), reader.GetInt32(6), reader.GetInt32(7), reader.GetString(8), reader.GetString(9), reader.GetInt32(10), reader.GetDateTime(11));
                        }
                    }
                }
            }
            return null;
        }

        public static bool DeleteScooter(string serialNumber)
        {
            using (var conn = new SQLiteConnection("Data Source=Database/urbanmobility.db;Version=3;"))
            {
                conn.Open();

                // Check if the scooter exists
                string checkSql = "SELECT SerialNumber FROM Scooters WHERE SerialNumber = @SerialNumber";
                using (var checkCmd = new SQLiteCommand(checkSql, conn))
                {
                    checkCmd.Parameters.AddWithValue("@SerialNumber", serialNumber);
                    var serialNumberObj = checkCmd.ExecuteScalar();
                    if (serialNumberObj == null)
                    {
                        Console.WriteLine("Scooter not found.");
                        return false;
                    }
                }

                // If check passed, delete the scooter
                string deleteSql = "DELETE FROM Scooters WHERE SerialNumber = @SerialNumber";
                using (var deleteCmd = new SQLiteCommand(deleteSql, conn))
                {
                    deleteCmd.Parameters.AddWithValue("@SerialNumber", serialNumber);
                    int rows = deleteCmd.ExecuteNonQuery();
                    if (rows > 0)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
            }
        }
    }
}
