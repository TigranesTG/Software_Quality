using UrbanMobility.Database;
using System.Text.RegularExpressions;
public class Traveller
{
    public int CustomerID { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string BirthDate { get; set; }
    public string Gender { get; set; }
    public string StreetName { get; set; }
    public string HouseNumber { get; set; }
    public string ZipCode { get; set; } // format: NNNNLL
    public City City { get; set; }
    public string Email { get; set; }
    public string PhoneNumber { get; set; } // format: +31-6-NNNNNNNN
    public string DrivingLicenseNumber { get; set; } // format: XXNNNNNNN or XNNNNNNN

    public Traveller(int customerID, string firstName, string lastName, string birthDate, string gender, string streetName, string houseNumber, string zipCode, City city, string email, string phoneNumber, string drivingLicenseNumber)
    {
        CustomerID = customerID;
        FirstName = firstName;
        LastName = lastName;
        BirthDate = birthDate;
        Gender = gender;
        StreetName = streetName;
        HouseNumber = houseNumber;
        ZipCode = zipCode;
        City = city;
        Email = email;
        PhoneNumber = phoneNumber;
        DrivingLicenseNumber = drivingLicenseNumber;
    }

    public static void AddTraveller(User user)
    {
        //firstname
        string firstname;
        while (true)
        {
            Console.WriteLine("What is their first name?");
            firstname = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(firstname))
            {
                firstname = Encryption.Encrypt(firstname);
                break;
            }
            else
            {
                Console.WriteLine("First name cannot be empty. Please try again.\n");
            }
        }

        //lastname
        string lastname;
        while (true)
        {
            Console.WriteLine("What is their last name?");
            lastname = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(lastname))
            {
                lastname = Encryption.Encrypt(lastname);
                break;
            }
            else
            {
                Console.WriteLine("Last name cannot be empty. Please try again.\n");
            }
        }

        //birthdate
        Console.WriteLine("When is their birthdate?");
        string birthdate = Encryption.Encrypt(Console.ReadLine());

        //gender
        string gender;
        while (true)
        {
            Console.WriteLine("Type in their new gender\nMale/Female");
            string checkgender = Console.ReadLine().ToLower();
            if (checkgender == "male" || checkgender == "female")
            {
                gender = checkgender;
                break;
            }
            else
            {
                Console.WriteLine("Gender should be Male or Female");
            }
        }

        //streetname
        string streetname;
        while (true)
        {
            Console.WriteLine("What is the name of the street where they live?");
            streetname = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(streetname))
            {
                streetname = Encryption.Encrypt(streetname);
                break;
            }
            else
            {
                Console.WriteLine("Streetname cannot be empty. Please try again.\n");
            }
        }

        //housenumber
        string housenumber;
        while (true)
        {
            Console.WriteLine("What is their housenumber?");
            housenumber = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(housenumber))
            {
                housenumber = Encryption.Encrypt(housenumber);
                break;
            }
            else
            {
                Console.WriteLine("Housenumber cannot be empty. Please try again.\n");
            }
        }

        //zipcode
        string zipcode;
        while (true)
        {
            Console.WriteLine("What is their zip code?");
            string checkzipcode = Console.ReadLine();
            if (Regex.IsMatch(checkzipcode, @"^\d{4}[A-Z]{2}$", RegexOptions.IgnoreCase))
            {
                zipcode = Encryption.Encrypt(checkzipcode);
                break;
            }
            else
            {
                Console.WriteLine("Invalid format. Use DDDDXX.");
            }
        }

        //city
        City city;
        while (true)
        {
            Console.WriteLine("Type the name of the city they live in\nBerlin, Hamburg, Munich, Cologne, Frankfurt, Stuttgart, Dusseldorf, Dortmund, Essen, Bremen");
            string input = Console.ReadLine();

            if (Enum.TryParse<City>(input, true, out City thecity))
            {
                city = thecity;
                break;
            }
            else
            {
                Console.WriteLine("Invalid city. Please try again.\n");
            }
        }

        //email
        string emailadress;
        while (true)
        {
            Console.WriteLine("What is their email adress?");
            emailadress = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(emailadress))
            {
                emailadress = Encryption.Encrypt(emailadress);
                break;
            }
            else
            {
                Console.WriteLine("Email adress cannot be empty. Please try again.\n");
            }
        }

        //phonenumber
        string phonenumber;
        while (true)
        {
            Console.WriteLine("What is their phone number?\n+31-6-...");
            string checkphonenumber = Console.ReadLine();
            if (Regex.IsMatch(checkphonenumber, @"^\d{8}$", RegexOptions.IgnoreCase))
            {
                phonenumber = Encryption.Encrypt(checkphonenumber);
                break;
            }
            else
            {
                Console.WriteLine("Invalid format. Use DDDDDDDD.");
            }
        }

        //drivinglicensenumber
        string drivinglicensenumber;
        while (true)
        {
            Console.WriteLine("What is their driving license number");
            string checkdrivinglicensenumber = Console.ReadLine();
            if (Regex.IsMatch(checkdrivinglicensenumber, @"^[A-Z]{2}\d{7}$", RegexOptions.IgnoreCase))
            {
                drivinglicensenumber = Encryption.Encrypt(checkdrivinglicensenumber);
                break;
            }
            else if (Regex.IsMatch(checkdrivinglicensenumber, @"^[A-Z]{1}\d{8}$", RegexOptions.IgnoreCase))
            {
                drivinglicensenumber = Encryption.Encrypt(checkdrivinglicensenumber);
                break;
            }
            else
            {
                Console.WriteLine("Invalid format. Use XDDDDDDDD or XXDDDDDDD.");
            }
        }

        Traveller newtraveller = new Traveller(0, firstname, lastname, birthdate, gender, streetname, housenumber, zipcode, city, emailadress, phonenumber, drivinglicensenumber);
        if (DatabaseInitializer.AddTraveller(newtraveller))
        {
            Console.WriteLine("Traveller succesfully added");
            Logger.Log(user, "Add traveller", "", false);
        }
        else
        {
            Console.WriteLine("Failed to add traveller. Please try again.");
            Logger.Log(user, "Add traveller", "", false, false);
        }
    }

    public static void UpdateTraveller(User user)
    {
        string drivinglicensenumber;
        Traveller theTraveller;
        while (true)
        {
            Console.WriteLine("What is their driving license number");
            drivinglicensenumber = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(drivinglicensenumber))
            {
                if (DatabaseInitializer.SearchTraveller(drivinglicensenumber) == null)
                {
                    Console.WriteLine("No Traveller found with that driverlicense number");
                }
                else
                {
                    theTraveller = DatabaseInitializer.SearchTraveller(drivinglicensenumber);
                    break;
                }
            }
            else
            {
                Console.WriteLine("Housenumber cannot be empty. Please try again.\n");
            }
        }
        while (true)
        {
            Console.WriteLine("What would you like to change? Type the letter or number corresponding to your choice\n[E] Commit Changes\n[1] firstname\n[2] lastname\n[3] birthday\n[4] gender\n[5] streetname\n[6] housenumber\n[7] zipcode\n[8] city\n[9] emailadress\n[10] phonenumber\n[11] driving license number\n[Q] Quit");
            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    //firstname
                    string firstname;
                    while (true)
                    {
                        Console.WriteLine("Type in their new first name");
                        firstname = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(firstname))
                        {
                            firstname = Encryption.Encrypt(firstname);
                            break;
                        }
                        else
                        {
                            Console.WriteLine("First name cannot be empty. Please try again.\n");
                        }
                    }
                    theTraveller.FirstName = firstname;
                    break;
                case "2":
                    //lastname
                    string lastname;
                    while (true)
                    {
                        Console.WriteLine("Type in their new last name");
                        lastname = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(lastname))
                        {
                            lastname = Encryption.Encrypt(lastname);
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Last name cannot be empty. Please try again.\n");
                        }
                    }
                    theTraveller.LastName = lastname;
                    break;
                case "3":
                    //birthdate
                    Console.WriteLine("Type in their new birthday");
                    string birthday = Encryption.Encrypt(Console.ReadLine());
                    theTraveller.BirthDate = birthday;
                    break;
                case "4":
                    //gender
                    while (true)
                    {
                        Console.WriteLine("Type in their new gender\nMale/Female");
                        string gender = Console.ReadLine().ToLower();
                        if (gender == "male" || gender == "female")
                        {
                            theTraveller.Gender = gender;
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Gender should be Male or Female");
                        }
                    }
                    break;
                case "5":
                    //streetname
                    string streetname;
                    while (true)
                    {
                        Console.WriteLine("Type in their new streetname");
                        streetname = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(streetname))
                        {
                            streetname = Encryption.Encrypt(streetname);
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Streetname cannot be empty. Please try again.\n");
                        }
                    }
                    theTraveller.StreetName = streetname;
                    break;
                case "6":
                    //housenumber
                    string housenumber;
                    while (true)
                    {
                        Console.WriteLine("Type in their new housenumber");
                        housenumber = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(housenumber))
                        {
                            housenumber = Encryption.Encrypt(housenumber);
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Housenumber cannot be empty. Please try again.\n");
                        }
                    }
                    theTraveller.HouseNumber = housenumber;
                    break;
                case "7":
                    //zipcode
                    while (true)
                    {
                        Console.WriteLine("What is their new zip code?");
                        string zipcode = Console.ReadLine();
                        if (Regex.IsMatch(zipcode, @"^\d{4}[A-Z]{2}$", RegexOptions.IgnoreCase))
                        {
                            theTraveller.ZipCode = Encryption.Encrypt(zipcode);
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Invalid format. Use DDDDXX.");
                        }
                    }
                    break;
                case "8":
                    //city
                    while (true)
                    {
                        Console.WriteLine("Type in the new city they live in\nBerlin, Hamburg, Munich, Cologne, Frankfurt, Stuttgart, Dusseldorf, Dortmund, Essen, Bremen");
                        string input = Console.ReadLine();

                        if (Enum.TryParse<City>(input, true, out City city))
                        {
                            theTraveller.City = city;
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Invalid city. Please try again.\n");
                        }
                    }
                    break;
                case "9":
                    //email
                    Console.WriteLine("Type in their new email");
                    string emailadress;
                    while (true)
                    {
                        Console.WriteLine("What is their email adress?");
                        emailadress = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(emailadress))
                        {
                            emailadress = Encryption.Encrypt(emailadress);
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Email adress cannot be empty. Please try again.\n");
                        }
                    }
                    theTraveller.Email = emailadress;
                    break;
                case "10":
                    //phonenumber
                    while (true)
                    {
                        Console.WriteLine("What is their new phone number?\n+31-6-...");
                        string phonenumber = Console.ReadLine();
                        if (Regex.IsMatch(phonenumber, @"^\d{8}$", RegexOptions.IgnoreCase))
                        {
                            theTraveller.PhoneNumber = Encryption.Encrypt(phonenumber);
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Invalid format. Use DDDDDDDD.");
                        }
                    }
                    break;
                case "11":

                    string newdrivinglicensenumber;
                    while (true)
                    {
                        Console.WriteLine("What is their new driving license number");
                        string checkdrivinglicensenumber = Console.ReadLine();
                        if (Regex.IsMatch(checkdrivinglicensenumber, @"^[A-Z]{2}\d{7}$", RegexOptions.IgnoreCase))
                        {
                            newdrivinglicensenumber = Encryption.Encrypt(checkdrivinglicensenumber);
                            break;
                        }
                        else if (Regex.IsMatch(checkdrivinglicensenumber, @"^[A-Z]{1}\d{8}$", RegexOptions.IgnoreCase))
                        {
                            newdrivinglicensenumber = Encryption.Encrypt(checkdrivinglicensenumber);
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Invalid format. Use XDDDDDDDD or XXDDDDDDD.");
                        }
                    }
                    theTraveller.DrivingLicenseNumber = newdrivinglicensenumber;
                    break;
                case "E":
                    if (DatabaseInitializer.UpdateTraveller(theTraveller.CustomerID, theTraveller))
                    {
                        Console.WriteLine("Traveller succesfully updated");
                        Logger.Log(user, "Update traveller", "", false);
                    }
                    else
                    {
                        Console.WriteLine("Failed to update traveller. Please try again.");
                        Logger.Log(user, "Update traveller", "", false, false);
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

    public static void DeleteTraveller(User user)
    {
        string drivingLicenseNumber;
        bool deleteTraveller;

        while (true)
        {
            Console.WriteLine("What is their driving license number");
            drivingLicenseNumber = Console.ReadLine();
            if (Regex.IsMatch(drivingLicenseNumber, @"^[A-Z]{2}\d{7}$", RegexOptions.IgnoreCase))
            {
                if (DatabaseInitializer.DeleteTraveller(DatabaseInitializer.SearchTraveller(drivingLicenseNumber).CustomerID))
                {
                    Console.WriteLine("Traveller succesfully deleted");
                    Logger.Log(user, "Delete traveller", $"Deleted driving license: {drivingLicenseNumber}", false);
                }
                else
                {
                    Console.WriteLine("Failed to delete traveller. Please try again.");
                }
                break;
            }

            if (DatabaseInitializer.DeleteTraveller(DatabaseInitializer.SearchTraveller(drivingLicenseNumber).CustomerID))
            {
                if (DatabaseInitializer.DeleteTraveller(DatabaseInitializer.SearchTraveller(drivingLicenseNumber).CustomerID))
                {
                    Console.WriteLine("Traveller succesfully deleted");
                    Logger.Log(user, "Delete traveller", $"Deleted driving license: {drivingLicenseNumber}", false);
                }
                else
                {
                    Console.WriteLine("Failed to delete traveller. Please try again.");
                }
                break;
            }
            else
            {
                Console.WriteLine("Failed to delete traveller. Please try again.");
                Logger.Log(user, "Delete traveller", $"Failed to delete driving license: {drivingLicenseNumber}", false, false);
            }

            break;
        }
    }

    public static void SearchTraveller(User user)
    {
        string searchInput;
        while (true)
        {
            Console.WriteLine("Give me the customer ID, firstname or lastname of the traveller you want to search for:");
            searchInput = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(searchInput))
            {
                var result = DatabaseInitializer.SearchTraveller(searchInput);
                if (result.ToString() == null)
                {
                    Console.WriteLine("No Traveller found with that driverlicense number");
                    Logger.Log(user, "Search traveller", $"Search input: {searchInput}", false, false);
                }
                else
                {
                    Console.WriteLine(DatabaseInitializer.SearchTraveller(searchInput).ToString());
                    Logger.Log(user, "Search traveller", $"Search input: {searchInput}", false);

                    break;
                }
            }
            else
            {
                Console.WriteLine("Customer ID, firstname or lastname cannot be empty. Please try again.\n");
            }
        }
    }


    public override string ToString()
    {
        return $"CustomerID: {CustomerID}\n" +
          $"FirstName: {FirstName}\n" +
          $"LastName: {LastName}\n" +
          $"DrivingLicenseNumber: {DrivingLicenseNumber}\n" +
          $"City: {City}\n" +
          $"Email: {Email}\n" +
          $"PhoneNumber: {PhoneNumber}\n";
    }
}

public enum City
{
    Berlin = 0,
    Hamburg = 1,
    Munich = 2,
    Cologne = 3,
    Frankfurt = 4,
    Stuttgart = 5,
    Dusseldorf = 6,
    Dortmund = 7,
    Essen = 8,
    Bremen = 9
}