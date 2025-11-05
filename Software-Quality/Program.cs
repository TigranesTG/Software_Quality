using System.Data.Entity;
using System.Security.Cryptography.X509Certificates;
using UrbanMobility.Database;
using System.Security.Cryptography;
using System.Text;
using System.Configuration;
using System.Data.SQLite;

public class Program
{

    public static User SuperAdmin = new User(
        0,
        "super_admin",
        "Admin_123?",
        Role.SuperAdmin,
        null,
        null
    );
    public static void Main(string[] args)
    {
        DatabaseInitializer.Initialize();
        User loggedin = null;
        string Username;

        while (true)
        {
            Console.WriteLine("Fill in your username: ...");
            Username = Console.ReadLine();
            Console.WriteLine("Fill in your password: ...");
            string Password = Console.ReadLine();
            if (Login(Username, Password) is User)
            {
                loggedin = Login(Username, Password);
                break;
            }
        }
        Thread.Sleep(1500);
        if (loggedin == null)
        {
            Console.WriteLine("Login failed. Please check your username and password.");
            Logger.Log(null, "Login failed", $"{Username} tried to log in, but had a wrong password or username", false);
            return;
        }
        else
        {
            switch (loggedin.Role)
            {
                case Role.SuperAdmin:
                    Console.WriteLine("Login succesful. (SuperAdmin)");
                    Logger.Log(loggedin, "Login", "", false);
                    MenuSuperAdmin(loggedin);
                    break;
                case Role.SystemAdmin:
                    Console.WriteLine("Login successful. (SystemAdmin)");
                    Logger.Log(loggedin, "Login", "", false);
                    MenuSystemAdmin(loggedin);
                    break;
                case Role.ServiceEngineer:
                    Console.WriteLine("Login successful. (ServiceEngineer)");
                    Logger.Log(loggedin, "Login", "", false);
                    MenuServiceEngineer(loggedin);
                    break;
                default:
                    Console.WriteLine("Login failed.");
                    break;
            }
        }
    }

    public static User Login(string username, string password)
    {
        if (username == "super_admin" && password == "Admin_123?")
        {
            return SuperAdmin;
        }
        else if (DatabaseInitializer.LoginDB(username, password) != null)
        {
            return DatabaseInitializer.LoginDB(username, password);
        }
        else
        {
            Console.WriteLine("Wrong username or password, please try again");
            return null;
        }
    }

    public static void MenuSuperAdmin(User user)
    {
        while (true)
        {
            Thread.Sleep(1500);
            Console.WriteLine("What would you like to do? Type the letter or number corresponding to your choice");
            Console.WriteLine("\n[1] Add Traveller\n[2] Search Traveller\n[3] Update Traveller\n[4] Delete Traveller\n[5] Add Scooter\n[6] Search Scooter\n[7] Update Scooter\n[8] Delete Scooter\n[9] Add Service Engineer\n[10] Update Service Engineer\n[11] Reset Service Engineer password\n[12] Delete Service Engineer\n[13] Add System Administrator\n[14] Update System Administrator\n[15] Reset System Administrator password\n[16] Delete System Administrator\n[17] List users and roles\n[18] View logs\n[19] Backup system\n[20] Restore system\n[21] Assign restore-code\n[22] Revoke restore-code\n[Q] Quit");
            string choice = Console.ReadLine();
            switch (choice.Trim())
            {
                case "1":
                    // Add Traveller
                    Traveller.AddTraveller(user);
                    break;
                case "2":
                    // Search Traveller
                    Traveller.SearchTraveller(user);
                    break;
                case "3":
                    // Update Traveller
                    Traveller.UpdateTraveller(user);
                    break;
                case "4":
                    // Delete Traveller
                    Traveller.DeleteTraveller(user);
                    break;
                case "5":
                    // Add Scooter
                    Scooter.AddScooter(user);
                    break;
                case "6":
                    // Search Scooter
                    Scooter.SearchScooter(user);
                    break;
                case "7":
                    // Update Scooter
                    Scooter.UpdateScooter(user);
                    break;
                case "8":
                    // Delete Scooter
                    Scooter.DeleteScooter(user);
                    break;
                case "9":
                    // Add Service Engineer
                    User.AddUser(user, Role.ServiceEngineer);
                    break;
                case "10":
                    // Update Service Engineer
                    User.UpdateUserByRole(user, Role.ServiceEngineer);
                    break;
                case "11":
                    // Reset Service Engineer password (temporary password)
                    User.UpdatePassword(user, Role.ServiceEngineer);
                    break;
                case "12":
                    // Delete Service Engineer
                    User.DeleteUser(user, Role.ServiceEngineer);
                    break;
                case "13":
                    // Add System Administrator
                    User.AddUser(user, Role.SystemAdmin);
                    break;
                case "14":
                    // Update System Administrator
                    User.UpdateUserByRole(user, Role.SystemAdmin);
                    break;
                case "15":
                    // Reset System Administrator password (temporary password)
                    User.UpdatePassword(user, Role.SystemAdmin);
                    break;
                case "16":
                    // Delete System Administrator
                    User.DeleteUser(user, Role.SystemAdmin);
                    break;
                case "17":
                    // List users and roles 
                    DatabaseInitializer.DisplayAllUsersAndRoles(user);
                    break;
                case "18":
                    // View logs
                    ViewLogs.View(user);
                    break;
                case "19":
                    // Backup system
                    BackupSystem.Backup(user);
                    break;
                case "20":
                    // Restore system
                    RestoreBackup.Restore(user);
                    break;
                case "21":
                    // Assign restore-code (SuperAdmin generates a restore-code for a specific backup and System Admin)
                    CreateOneTimeCode.Create(user);
                    break;
                case "22":
                    // Revoke restore-code for a System Administrator
                    RevokeCode.Revoke(user);
                    break;
                case "Q":
                    break; //Exit
                default:
                    Console.WriteLine("invalid choice. please fill in the letter of the choice.");
                    MenuSuperAdmin(user); //re-display the menu
                    break;
            }
        }
    }

    public static void MenuSystemAdmin(User user)
    {
        while (true)
        {
            Thread.Sleep(1500);
            Console.WriteLine("What would you like to do? Type the letter or number corresponding to your choice");
            Console.WriteLine("\n[1] Add Traveller\n[2] Search Traveller\n[3] Update Traveller\n[4] Delete Traveller\n[5] Add Scooter\n[6] Search Scooter\n[7] Update Scooter\n[8] Delete Scooter\n[9] Add Service Engineer\n[10] Update Service Engineer\n[11] Reset Service Engineer password\n[12] Delete Service Engineer\n[13] Update your account\n[14] Reset your password\n[15] Delete your account\n[16] List users and roles\n[17] View logs\n[18] Backup system\n[19] Restore system\n[Q] Quit");
            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    // Add Traveller
                    Traveller.AddTraveller(user);
                    break;
                case "2":
                    // Search Traveller
                    Traveller.SearchTraveller(user);
                    break;
                case "3":
                    // Update Traveller
                    Traveller.UpdateTraveller(user);
                    break;
                case "4":
                    // Delete Traveller
                    Traveller.DeleteTraveller(user);
                    break;
                case "5":
                    // Add Scooter
                    Scooter.AddScooter(user);
                    break;
                case "6":
                    // Search Scooter
                    Scooter.SearchScooter(user);
                    break;
                case "7":
                    // Update Scooter
                    Scooter.UpdateScooter(user);
                    break;
                case "8":
                    // Delete Scooter
                    Scooter.DeleteScooter(user);
                    break;
                case "9":
                    // Add Service Engineer
                    User.AddUser(user, Role.ServiceEngineer);
                    break;
                case "10":
                    // Update Service Engineer
                    User.UpdateUserByRole(user, Role.ServiceEngineer);
                    break;
                case "11":
                    // Reset Service Engineer password (temporary password)
                    User.UpdatePassword(user, Role.ServiceEngineer);
                    break;
                case "12":
                    // Delete Service Engineer
                    User.DeleteUser(user, Role.ServiceEngineer);
                    break;
                case "13":
                    // Update own account
                    user.UpdateUser();
                    break;
                case "14":
                    // Reset own password (temporary password)
                    user.ChangePassword();
                    break;
                case "15":
                    // Delete own account
                    user.DeleteUser();
                    break;
                case "16":
                    // List users and roles 
                    DatabaseInitializer.DisplayAllUsersAndRoles(user);
                    break;
                case "17":
                    // View logs
                    ViewLogs.View(user);
                    break;
                case "18":
                    // Backup system
                    BackupSystem.Backup(user);
                    break;
                case "19":
                    // Restore system
                    RestoreBackup.Restore(user);
                    break;
                case "Q":
                    break; //Exit
                default:
                    Console.WriteLine("invalid choice. please fill in the letter of the choice.");
                    MenuSystemAdmin(user); //re-display the menu
                    break;
            }
        }
    }

    public static void MenuServiceEngineer(User user)
    {
        while (true)
        {

            Thread.Sleep(1500);
            Console.WriteLine("What would you like to do? Type the letter or number corresponding to your choice");
            Console.WriteLine("[1] Change your password\n[2] Update scooter attributes\n[3] Search scooter information");
            string choice = Console.ReadLine().ToUpper();
            switch (choice)
            {
                case "1":
                    user.ChangePassword();
                    break;
                case "2":
                    //update scooter info logic
                    Scooter.UpdateScooterServiceEngineer(user);
                    break;
                case "3":
                    //Search scooter information
                    Scooter.SearchScooter(user);
                    break;
                case "Q":
                    break; //Exit
                default:
                    Console.WriteLine("invalid choice. please fill in the letter or number of the choice.");
                    MenuServiceEngineer(user); //re-display the menu
                    break;
            }
        }
    }
}