using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UrbanMobility.Database;
public class User
{
    public int UserID { get; set; }
    public string UserName { get; set; }
    public string PasswordHash { get; set; }
    public Role Role { get; set; } // "SuperAdmin", "SystemAdmin", "ServiceEngineer"
    private string _firstName { get; set; }
    public string FirstName
    {
        get
        {
            return _firstName;
        }
        set
        {
            if (Role == Role.SuperAdmin)
            {
                _firstName = null;
            }
            else
            {
                if (value == null)
                {
                    throw new NullReferenceException();
                }
                else
                {
                    _firstName = value;
                }
            }
        }
    }
    private string _lastName;
    public string LastName
    {
        get
        {
            return _lastName;
        }
        set
        {
            if (Role == Role.SuperAdmin)
            {
                _lastName = null;
            }
            else
            {
                if (value == null)
                {
                    throw new NullReferenceException();
                }
                else
                {
                    _lastName = value;
                }
            }
        }
    }

    public User(int userID, string userName, string passwordHash, Role role, string firstName, string lastName)
    {
        UserID = userID;
        UserName = userName;
        PasswordHash = passwordHash;
        Role = role;
        FirstName = firstName;
        LastName = lastName;
    }

    public bool ChangePassword()
    {
        string newPassword;
        while (true)
        {
            Console.WriteLine("Please enter the password for the user:");
            newPassword = Console.ReadLine();
            if (IsValidPassword(newPassword))
            {
                break;
            }
            else
            {
                Console.WriteLine("Please try again\n");
            }
        }

        string hashedPassword = BCrypt.Net.BCrypt.HashPassword(newPassword);
        if (DatabaseInitializer.ChangePassword(this, hashedPassword))
        {
            return true;
        }
        return false;
    }

    public static void AddUser(User user, Role role)
    {
        //Username
        string userName;
        while (true)
        {
            Console.WriteLine("Please enter the username for the user:");
            userName = Console.ReadLine();
            if (IsValidUsername(userName) && !string.IsNullOrWhiteSpace(userName))
            {
                userName = Encryption.Encrypt(userName);
                break;
            }
            else
            {
                Console.WriteLine("Please try again\n");
            }
        }

        //Password
        string newPassword;
        while (true)
        {
            Console.WriteLine("Please enter the password for the user:");
            newPassword = Console.ReadLine();
            if (IsValidPassword(newPassword))
            {
                break;
            }
            else
            {
                Console.WriteLine("Please try again\n");
            }
        }

        //firstname
        string newFirstName;
        while (true)
        {
            Console.WriteLine("Please enter the first name of the user:");
            newFirstName = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newFirstName))
            {
                newFirstName = Encryption.Encrypt(newFirstName);
                break;
            }
            else
            {
                Console.WriteLine("First name cannot be empty. Please try again.");
            }
        }

        //lastname
        string newLastName;
        while (true)
        {
            Console.WriteLine("Please enter the last name of the user:");
            newLastName = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(newLastName))
            {
                newLastName = Encryption.Encrypt(newLastName);
                break;
            }
            else
            {
                Console.WriteLine("Last name cannot be empty. Please try again.");
            }
        }

        string hashedPassword = BCrypt.Net.BCrypt.HashPassword(newPassword);

        User newUser = new User(0, userName, hashedPassword, role, newFirstName, newLastName);
        DatabaseInitializer.AddUser(newUser);
        Logger.Log(user, "Add service engineer", $"Username: {newUser.UserName}", false);
    }



    public static void UpdateUserByRole(User user, Role role)
    {
        Console.WriteLine("Please enter the username of the user you want to update:");
        string usernameToUpdate = Console.ReadLine();
        if (DatabaseInitializer.DecryptSearchUser(usernameToUpdate, role) != null)
        {
            User theUser = DatabaseInitializer.DecryptSearchUser(usernameToUpdate, role);
            while (true)
            {
                Console.WriteLine("What would you like to change?\n[E] Commit Changes\n[1] username\n[2] password\n[3] firstname\n[4] lastname\n[Q] Quit");
                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        //Username
                        string userName;
                        while (true)
                        {
                            Console.WriteLine("Please enter the new username for the user:");
                            userName = Console.ReadLine();
                            if (IsValidUsername(userName) && !string.IsNullOrWhiteSpace(userName))
                            {
                                userName = Encryption.Encrypt(userName);
                                break;
                            }
                            else
                            {
                                Console.WriteLine("Please try again\n");
                            }
                        }
                        theUser.UserName = userName;
                        break;
                    case "2":
                        //Password
                        string newPassword;
                        while (true)
                        {
                            Console.WriteLine("Please enter the new password for the user:");
                            newPassword = Console.ReadLine();
                            if (IsValidPassword(newPassword))
                            {
                                newPassword = BCrypt.Net.BCrypt.HashPassword(newPassword);
                                break;
                            }
                            else
                            {
                                Console.WriteLine("Please try again\n");
                            }
                        }
                        theUser.PasswordHash = newPassword;
                        break;
                    case "3":
                        string newFirstName;
                        while (true)
                        {
                            Console.WriteLine("Please enter the new first name of the user:");
                            newFirstName = Console.ReadLine();
                            if (!string.IsNullOrWhiteSpace(newFirstName))
                            {
                                newFirstName = Encryption.Encrypt(newFirstName);
                                break;
                            }
                            else
                            {
                                Console.WriteLine("First name cannot be empty. Please try again.");
                            }
                        }
                        theUser.FirstName = newFirstName;
                        break;
                    case "4":
                        string newLastName;
                        while (true)
                        {
                            Console.WriteLine("Please enter the new last name of the user:");
                            newLastName = Console.ReadLine();
                            if (!string.IsNullOrWhiteSpace(newLastName))
                            {
                                newLastName = Encryption.Encrypt(newLastName);
                                break;
                            }
                            else
                            {
                                Console.WriteLine("Last name cannot be empty. Please try again.");
                            }
                        }
                        theUser.LastName = newLastName;
                        break;
                    case "E":
                        if (DatabaseInitializer.UpdateUser(theUser.UserID, theUser) == false)
                        {
                            Console.WriteLine("Failed to update User. Please try again.");
                            Logger.Log(user, "Update service engineer", "", false, false);
                        }
                        else
                        {
                            Console.WriteLine("User updated successfully.");
                            Logger.Log(user, "Update service engineer", "", false);
                        }
                        return; //Exit
                    case "Q":
                        return; //Exit
                    default:
                        Console.WriteLine("invalid choice. please fill in the letter or number of the choice.");
                        break;
                }
            }
        }
        else
        {
            Console.WriteLine("No user with that name found.");
        }
    }

    public void UpdateUser()
    {
        if (DatabaseInitializer.DecryptSearchUser(this.UserName, Role.SystemAdmin) != null)
        {
            User theUser = DatabaseInitializer.DecryptSearchUser(this.UserName, Role.SystemAdmin);
            while (true)
            {
                Console.WriteLine("What would you like to change?\n[E] Commit Changes\n[1] Username\n[2] Password\n[3] Firstname\n[4] Lastname\n[Q] Quit");
                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        //Username
                        string userName;
                        while (true)
                        {
                            Console.WriteLine("Please enter the new username for the user:");
                            userName = Console.ReadLine();
                            if (IsValidUsername(userName) && !string.IsNullOrWhiteSpace(userName))
                            {
                                userName = Encryption.Encrypt(userName);
                                break;
                            }
                            else
                            {
                                Console.WriteLine("Please try again\n");
                            }
                        }
                        theUser.UserName = userName;
                        break;
                    case "2":
                        //Password
                        string newPassword;
                        while (true)
                        {
                            Console.WriteLine("Please enter the new password for the user:");
                            newPassword = Console.ReadLine();
                            if (IsValidPassword(newPassword))
                            {
                                newPassword = BCrypt.Net.BCrypt.HashPassword(newPassword);
                                break;
                            }
                            else
                            {
                                Console.WriteLine("Please try again\n");
                            }
                        }
                        theUser.PasswordHash = newPassword;
                        break;
                    case "3":
                        string newFirstName;
                        while (true)
                        {
                            Console.WriteLine("Please enter the new first name of the user:");
                            newFirstName = Console.ReadLine();
                            if (!string.IsNullOrWhiteSpace(newFirstName))
                            {
                                newFirstName = Encryption.Encrypt(newFirstName);
                                break;
                            }
                            else
                            {
                                Console.WriteLine("First name cannot be empty. Please try again.");
                            }
                        }
                        theUser.FirstName = newFirstName;
                        break;
                    case "4":
                        string newLastName;
                        while (true)
                        {
                            Console.WriteLine("Please enter the new last name of the user:");
                            newLastName = Console.ReadLine();
                            if (!string.IsNullOrWhiteSpace(newLastName))
                            {
                                newLastName = Encryption.Encrypt(newLastName);
                                break;
                            }
                            else
                            {
                                Console.WriteLine("Last name cannot be empty. Please try again.");
                            }
                        }
                        theUser.LastName = newLastName;
                        break;
                    case "E":
                        if (DatabaseInitializer.UpdateUser(this.UserID, theUser))
                        {
                            Console.WriteLine("User updated successfully.");
                            Logger.Log(this, "Create restore code", "", false);
                        }
                        else
                        {
                            Console.WriteLine("Failed to update user. Please try again.");
                            Logger.Log(this, "Create restore code", "", false, false);
                        }
                        return; //Exit
                    case "Q":
                        return; //Exit
                    default:
                        Console.WriteLine("invalid choice. please fill in the letter or number of the choice.");
                        break;
                }
            }
        }
        else
        {
            Console.WriteLine("No user with that name found.");
        }
    }

    public static void DeleteUser(User user, Role role)
    {
        while (true)
        {
            Console.WriteLine("Please enter the username of the user you want to delete:");
            string usernameToDelete = Console.ReadLine();
            if (DatabaseInitializer.DecryptSearchUser(usernameToDelete, role) is User)
            {
                if (DatabaseInitializer.DeleteUserByID(DatabaseInitializer.DecryptSearchUser(usernameToDelete, role).UserID, role))
                {
                    Console.WriteLine("User deleted successfully.");
                    Logger.Log(user, "Deleted user", $"Username: {usernameToDelete}", false);
                    return;
                }
                else
                {
                    Console.WriteLine("Failed to delete User. Please check the username and try again.");
                    Logger.Log(user, "Delete service engineer", $"", false, false);
                }
            }
            else
            {
                Console.WriteLine("No user found with that username");
            }
        }
        ;
    }

    public static bool IsValidUsername(string username)
    {
        if (string.IsNullOrWhiteSpace(username))
        {
            return false;
        }

        if (username.Length < 8 || username.Length > 10)
        {
            Console.WriteLine("Your username must have between 8 and 10 characters");
            return false;
        }

        if (!Regex.IsMatch(username, @"^[a-zA-Z_][a-zA-Z0-9_'._]{7,9}$", RegexOptions.IgnoreCase))
        {
            Console.WriteLine("Your username can only contain  letters (a-z), numbers (0-9), underscores (_), apostrophes ('), and periods (.)");
            return false;
        }

        if (DatabaseInitializer.DecryptSearchUser(username, Role.ServiceEngineer) is User)
        {
            Console.WriteLine("This username is already taken");
            return false;
        }

        if (DatabaseInitializer.DecryptSearchUser(username, Role.SystemAdmin) is User)
        {
            Console.WriteLine("This username is already taken");
            return false;
        }

        if (DatabaseInitializer.DecryptSearchUser(username, Role.SuperAdmin) is User)
        {
            Console.WriteLine("This username is already taken");
            return false;
        }

        return true;
    }

    public static bool IsValidPassword(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
        {
            Console.WriteLine("Failed to delete User. Please check the username and try again.");
            return false;
        }

        if (password.Length < 12 || password.Length > 30)
        {
            Console.WriteLine("Your password must have a length between 12 and 30 characters");
            return false;
        }

        // At least one lowercase letter
        if (!Regex.IsMatch(password, @"[a-z]"))
        {
            Console.WriteLine("Your password must contain at least one lowercase letter");
            return false;
        }

        // At least one uppercase letter
        if (!Regex.IsMatch(password, @"[A-Z]"))
        {
            Console.WriteLine("Your password must contain at least one uppercase letter");
            return false;
        }

        // At least one digit
        if (!Regex.IsMatch(password, @"\d"))
        {
            Console.WriteLine("Your password must contain at least one digit");
            return false;
        }

        // At least one special character from the allowed set
        if (!Regex.IsMatch(password, @"[~!@#$%&_+=`\|(){}\[\]:;'<>,.?/]"))
        {
            Console.WriteLine("Your password must contain at least one special character");
            return false;
        }

        return true;
    }

    public void DeleteUser()
    {
        if (DatabaseInitializer.DecryptSearchUser(this.UserName, Role.ServiceEngineer) is User)
        {
            Console.WriteLine("User deleted successfully.");
            Logger.Log(this, "Create restore code", "", false);
        }
        else
        {
            Console.WriteLine("Failed to delete User. Please check the username and try again.");
            Logger.Log(this, "Create restore code", "", false, false);
        }
    }

    public static void UpdatePassword(User user, Role role)
    {
        Console.WriteLine("Please enter the username of the user you want to update:");
        string usernameToUpdate = Console.ReadLine();
        if (DatabaseInitializer.DecryptSearchUser(usernameToUpdate, role) != null)
        {
            User theUser = DatabaseInitializer.DecryptSearchUser(usernameToUpdate, role);
            while (true)
            {

                //Password
                string newPassword;
                while (true)
                {
                    Console.WriteLine("Please enter the new password for the user:");
                    newPassword = Console.ReadLine();
                    if (IsValidPassword(newPassword))
                    {
                        newPassword = BCrypt.Net.BCrypt.HashPassword(newPassword);
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Please try again\n");
                    }
                }
                theUser.PasswordHash = newPassword;

                if (DatabaseInitializer.UpdateUser(theUser.UserID, theUser) == false)
                {
                    Console.WriteLine("Failed to update User. Please try again.");
                    Logger.Log(user, "Update service engineer", "", false, false);
                }
                else
                {
                    Console.WriteLine("User updated successfully.");
                    Logger.Log(user, "Update service engineer", "", false);
                    break;
                }
            }
        }
        else
        {
            Console.WriteLine("No user with that name found.");
        }
    }


}
