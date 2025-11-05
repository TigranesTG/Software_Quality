using UrbanMobility.Database;
using System.Text.RegularExpressions;
using System.Globalization;

public class Scooter
{
    public int ScooterId { get; set; }
    public string Brand { get; set; }
    public string Model { get; set; }
    public string SerialNumber { get; set; }
    public int TopSpeed { get; set; }
    public int BatteryCapacity { get; set; }
    public int StateOfCharge { get; set; } // percentage
    public int TargetStateOfCharge { get; set; } // percentage
    public string Location { get; set; } // GPS coordinates 
    public string OutOfServiceReason { get; set; } // null if not out of service
    public int Mileage { get; set; } // in kilometers
    public DateTime LastMaintenanceDate { get; set; }

    public Scooter(string brand, string model, string serialNumber, int topSpeed, int batteryCapacity, int stateOfCharge, int targetStateOfCharge, string location, string outOfServiceReason, int mileage, DateTime lastMaintenanceDate)
    {
        Brand = brand;
        Model = model;
        SerialNumber = serialNumber;
        TopSpeed = topSpeed;
        BatteryCapacity = batteryCapacity;
        StateOfCharge = stateOfCharge;
        TargetStateOfCharge = targetStateOfCharge;
        Location = location;
        OutOfServiceReason = outOfServiceReason;
        Mileage = mileage;
        LastMaintenanceDate = lastMaintenanceDate;
    }
    public override string ToString()
    {
        return $"Scooter ID: {ScooterId}\n" +
               $"Model: {Model}\n" +
               $"Serial Number: {SerialNumber}\n" +
               $"Top Speed: {TopSpeed} km/h\n" +
               $"Battery Capacity: {BatteryCapacity} Wh\n" +
               $"State of Charge: {StateOfCharge}%\n" +
               $"Target State of Charge: {TargetStateOfCharge}%\n" +
               $"Location: {Location}\n" +
               $"Out of Service Reason: {OutOfServiceReason ?? "N/A"}\n" +
               $"Mileage: {Mileage} km\n" +
               $"Last Maintenance Date: {LastMaintenanceDate.ToShortDateString()}";
    }

    public static void AddScooter(User user)
    {
        //brand
        string brand;
        while (true)
        {
            Console.WriteLine("What is the brand?");
            brand = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(brand))
            {
                break;
            }
            else
            {
                Console.WriteLine("Brand cannot be empty. Please try again.\n");
            }
        }

        //model
        string model;
        while (true)
        {
            Console.WriteLine("What is the model?");
            model = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(model))
            {
                break;
            }
            else
            {
                Console.WriteLine("Model cannot be empty. Please try again.\n");
            }
        }

        //serialnumber
        string serialNumber;
        while (true)
        {
            Console.WriteLine("What is the serialNumber?");
            string checkserialNumber = Console.ReadLine();
            if (Regex.IsMatch(checkserialNumber, @"^[a-zA-Z0-9]{10,17}$"))
            {
                serialNumber = checkserialNumber;
                break;
            }
            else
            {
                Console.WriteLine("The serial number should have between 10 to 17 characters");
            }
        }

        //topspeed
        int topSpeed;
        while (true)
        {
            Console.WriteLine("What is the topSpeed? (in km/h)");
            if (int.TryParse(Console.ReadLine(), out topSpeed))
            {
                break;
            }
            else
            {
                Console.WriteLine("Invalid input for top speed. Please enter a valid number.");
            }
        }

        //batterycapacity
        int batteryCapacity;
        while (true)
        {
            Console.WriteLine("What is the battery capacity? (in Wh)");
            if (int.TryParse(Console.ReadLine(), out batteryCapacity))
            {
                break;
            }
            else
            {
                Console.WriteLine("Invalid input for battery capacity. Please enter a valid number.");
            }
        }

        //state of charge
        int stateOfCharge;
        while (true)
        {
            Console.WriteLine("What is the state of charge?");
            if (int.TryParse(Console.ReadLine(), out stateOfCharge))
            {
                if (stateOfCharge <= 100 && stateOfCharge >= 0)
                {
                    break;
                }
                else
                {
                    Console.WriteLine("State of charge must be a number between 0 and 100");
                }
            }
            else
            {
                Console.WriteLine("Invalid input for state of charge. Please enter a valid number.");
            }
        }

        //target state of charge
        int targetStateOfCharge;
        while (true)
        {
            Console.WriteLine("What is the target state of charge? (in %)");
            if (int.TryParse(Console.ReadLine(), out targetStateOfCharge))
            {
                if (targetStateOfCharge <= 100 && targetStateOfCharge >= 0)
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Target state of charge must be a number between 0 and 100");
                }
            }
            else
            {
                Console.WriteLine("Invalid input for target state of charge. Please enter a valid number.");
            }
        }

        //location
        string location;
        while (true)
        {
            Console.WriteLine("What is the latitude?(GPS coordinates)");
            string latitudeinput = Console.ReadLine();
            Console.WriteLine("What is the longitude?(GPS coordinates)");
            string longitudeinput = Console.ReadLine();

            if (GpsChecker(latitudeinput, longitudeinput))
            {
                location = $"{latitudeinput}, {longitudeinput}";
                break;
            }
            else
            {
                Console.WriteLine("Please try again");
            }
        }

        //out of service reason
        Console.WriteLine("What is the out of service reason?\nLeave empty if not out of service");
        string outOfServiceReason = Console.ReadLine();

        //mileage
        int mileage;
        while (true)
        {
            Console.WriteLine("What is the mileage?");
            if (int.TryParse(Console.ReadLine(), out mileage))
            {
                break;
            }
            else
            {
                Console.WriteLine("Invalid input for mileage. Please enter a valid number.");
            }
        }
        

        //last maintenance date
        DateTime lastMaintenanceDate;
        while (true)
        {
            Console.WriteLine("What is the last maintenance date?\nYYYY-MM-DD");
            string lastMaintenanceDateinput = Console.ReadLine();

            if (DateTime.TryParseExact(lastMaintenanceDateinput, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
            {
                lastMaintenanceDate = date;
                break;
            }
            else
            {
                Console.WriteLine("Error: Invalid date format. Use the format YYYY-MM-DD (For example. 2025-06-18).");
            }
        }

        Scooter newScooter = new Scooter(brand, model, serialNumber, topSpeed, batteryCapacity, stateOfCharge, targetStateOfCharge, location, outOfServiceReason, mileage, lastMaintenanceDate);
        if (DatabaseInitializer.AddScooter(newScooter))
        {
            Console.WriteLine("Scooter succesfully added");
            Logger.Log(user, "Add scooter", "", false);

        }
        else
        {
            Console.WriteLine("Failed to add scooter. Please try again.");
            Logger.Log(user, "Add scooter", "", false, false);
        }

    }

    public static void UpdateScooter(User user)
    {
        Console.WriteLine("What is the serial number");
        string serialNumber = Console.ReadLine();
        Scooter theScooter = DatabaseInitializer.SearchScooter(serialNumber);
        while (true)
        {
            Console.WriteLine("What would you like to change?\n[E] Commit Changes\n[1] brand\n[2] model\n[3] serial number\n[4] topSpeed\n[5] battery capacity\n[6] state of charge\n[7] target state of charge\n[8] location\n[9] out of service reason\n[10] mileage\n[11] last maintenance date\n[Q] Quit");
            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    //brand
                    string brand;
                    while (true)
                    {
                        Console.WriteLine("What is the new brand?");
                        brand = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(brand))
                        {
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Brand cannot be empty. Please try again.\n");
                        }
                    }
                    theScooter.Brand = brand;
                    break;
                case "2":
                    //model
                    string model;
                    while (true)
                    {
                        Console.WriteLine("What is the new model?");
                        model = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(model))
                        {
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Model cannot be empty. Please try again.\n");
                        }
                    }
                    theScooter.Model = model;
                    break;
                case "3":
                    //serialnumber
                    string newserialNumber;
                    while (true)
                    {
                        Console.WriteLine("What is the new serialNumber?");
                        string checkserialNumber = Console.ReadLine();
                        if (Regex.IsMatch(checkserialNumber, @"^[a-zA-Z0-9]{10,17}$"))
                        {
                            newserialNumber = checkserialNumber;
                            break;
                        }
                        else
                        {
                            Console.WriteLine("The serial number should have between 10 to 17 characters");
                        }
                    }
                    theScooter.SerialNumber = newserialNumber;
                    break;
                case "4":
                    //topspeed
                    int topSpeed;
                    while (true)
                    {
                        Console.WriteLine("What is the new topSpeed? (in km/h)");
                        if (int.TryParse(Console.ReadLine(), out topSpeed))
                        {
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Invalid input for top speed. Please enter a valid number.");
                        }
                    }
                    theScooter.TopSpeed = topSpeed;
                    break;
                case "5":
                    //battery capacity
                    int batteryCapacity;
                    while (true)
                    {
                        Console.WriteLine("What is the new battery capacity? (in Wh)");
                        if (int.TryParse(Console.ReadLine(), out batteryCapacity))
                        {
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Invalid input for battery capacity. Please enter a valid number.");
                        }
                    }
                    theScooter.BatteryCapacity = batteryCapacity;
                    break;
                case "6":
                    //state of charge
                    int stateOfCharge;
                    while (true)
                    {
                        Console.WriteLine("What is the new state of charge?");
                        if (int.TryParse(Console.ReadLine(), out stateOfCharge))
                        {
                            if (stateOfCharge <= 100 && stateOfCharge >= 0)
                            {
                                break;
                            }
                            else
                            {
                                Console.WriteLine("State of charge must be a number between 0 and 100");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Invalid input for state of charge. Please enter a valid number.");
                        }
                    }
                    theScooter.StateOfCharge = stateOfCharge;
                    break;
                case "7":
                    //target state of change
                    int targetStateOfCharge;
                    while (true)
                    {
                        Console.WriteLine("What is the target state of charge? (in %)");
                        if (int.TryParse(Console.ReadLine(), out targetStateOfCharge))
                        {
                            if (targetStateOfCharge <= 100 && targetStateOfCharge >= 0)
                            {
                                break;
                            }
                            else
                            {
                                Console.WriteLine("Target state of charge must be a number between 0 and 100");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Invalid input for target state of charge. Please enter a valid number.");
                        }
                    }
                    theScooter.TargetStateOfCharge = targetStateOfCharge;
                    break;
                case "8":
                    //location
                    string location;
                    while (true)
                    {
                        Console.WriteLine("What is the latitude?(GPS coordinates)");
                        string latitudeinput = Console.ReadLine();
                        Console.WriteLine("What is the longitude?(GPS coordinates)");
                        string longitudeinput = Console.ReadLine();

                        if (GpsChecker(latitudeinput, longitudeinput))
                        {
                            location = $"{latitudeinput}, {longitudeinput}";
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Please try again");
                        }
                    }
                    theScooter.Location = location;
                    break;
                case "9":
                    //out of service reason
                    Console.WriteLine("Please enter the new out of service reason (leave empty if not out of service):");
                    string outOfServiceReason = Console.ReadLine();
                    theScooter.OutOfServiceReason = outOfServiceReason;
                    break;
                case "10":
                    //mileage
                    int mileage;
                    while (true)
                    {
                        Console.WriteLine("What is the new mileage?");
                        if (int.TryParse(Console.ReadLine(), out mileage))
                        {
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Invalid input for mileage. Please enter a valid number.");
                        }
                    }
                    theScooter.Mileage = mileage;
                    break;
                case "11":
                    //last maintenance date
                    DateTime lastMaintenanceDate;
                    while (true)
                    {
                        Console.WriteLine("What is the last maintenance date?\nYYYY-MM-DD");
                        string lastMaintenanceDateinput = Console.ReadLine();

                        if (DateTime.TryParseExact(lastMaintenanceDateinput, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
                        {
                            lastMaintenanceDate = date;
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Error: Invalid date format. Use the format YYYY-MM-DD (For example. 2025-06-18).");
                        }
                    }
                    theScooter.LastMaintenanceDate = lastMaintenanceDate;
                    break;
                case "E":
                    if (DatabaseInitializer.UpdateScooter(serialNumber, theScooter))
                    {
                        Console.WriteLine("Scooter updated successfully.");
                        Logger.Log(user, "Update Scooter", $"Serial number {theScooter.SerialNumber}", false);
                        return;
                    }
                    else
                    {
                        Console.WriteLine("Failed to update scooter. Please try again.");
                        Logger.Log(user, "Update Scooter", $"", false, false);
                    }
                    return; //Exit
                case "Q":
                    Logger.Log(user, "Update Scooter", $"", false, false);
                    return; //Exit
                default:
                    Console.WriteLine("invalid choice. please fill in the letter or number of the choice.");
                    break;
            }
        }
    }

    public static void UpdateScooterServiceEngineer(User user)
    {
        Console.WriteLine("What is the serial number");
        string serialNumber = Console.ReadLine();
        Scooter theScooter = DatabaseInitializer.SearchScooter(serialNumber);
        while (true)
        {
            Console.WriteLine("What would you like to change?\n[E] Commit Changes\n[1] state of charge\n[2] target state of charge\n[3] location\n[4] out of service reason\n[5] mileage\n[6] last maintenance date\n[Q] Quit");
            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    //state of charge
                    int stateOfCharge;
                    while (true)
                    {
                        if (int.TryParse(Console.ReadLine(), out stateOfCharge))
                        {
                            if (stateOfCharge < 100 && stateOfCharge > 0)
                            {
                                break;
                            }
                            else
                            {
                                Console.WriteLine("State of charge must be a number between 0 and 100");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Invalid input for state of charge. Please enter a valid number.");
                        }
                    }
                    theScooter.StateOfCharge = stateOfCharge;
                    break;
                case "2":
                    //target state of change
                    int targetStateOfCharge;
                    while (true)
                    {
                        Console.WriteLine("What is the target state of charge? (in %)");
                        if (int.TryParse(Console.ReadLine(), out targetStateOfCharge))
                        {
                            if (targetStateOfCharge < 100 && targetStateOfCharge > 0)
                            {
                                break;
                            }
                            else
                            {
                                Console.WriteLine("Target state of charge must be a number between 0 and 100");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Invalid input for target state of charge. Please enter a valid number.");
                        }
                    }
                    theScooter.TargetStateOfCharge = targetStateOfCharge;
                    break;
                case "3":
                    //location
                    string location;
                    while (true)
                    {
                        Console.WriteLine("What is the latitude?(GPS coordinates)");
                        string latitudeinput = Console.ReadLine();
                        Console.WriteLine("What is the longitude?(GPS coordinates)");
                        string longitudeinput = Console.ReadLine();

                        if (GpsChecker(latitudeinput, longitudeinput))
                        {
                            location = $"{latitudeinput}, {longitudeinput}";
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Please try again");
                        }
                    }
                    theScooter.Location = location;
                    break;
                case "4":
                    //out of service reason
                    Console.WriteLine("Please enter the new out of service reason (leave empty if not out of service):");
                    string outOfServiceReason = Console.ReadLine();
                    theScooter.OutOfServiceReason = outOfServiceReason;
                    break;
                case "5":
                    //mileage
                    int mileage;
                    while (true)
                    {
                        Console.WriteLine("What is the new mileage?");
                        if (int.TryParse(Console.ReadLine(), out mileage))
                        {
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Invalid input for mileage. Please enter a valid number.");
                        }
                    }
                    theScooter.Mileage = mileage;
                    break;
                case "6":
                    //last maintenance date
                    DateTime lastMaintenanceDate;
                    while (true)
                    {
                        Console.WriteLine("What is the last maintenance date?\nYYYY-MM-DD");
                        string lastMaintenanceDateinput = Console.ReadLine();

                        if (DateTime.TryParseExact(lastMaintenanceDateinput, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
                        {
                            lastMaintenanceDate = date;
                            break;
                        }
                        else
                        {
                            Console.WriteLine("Error: Invalid date format. Use the format YYYY-MM-DD (For example. 2025-06-18).");
                        }
                    }
                    theScooter.LastMaintenanceDate = lastMaintenanceDate;
                    break;
                case "E":
                    if (DatabaseInitializer.UpdateScooter(serialNumber, theScooter))
                    {
                        Console.WriteLine("Scooter updated successfully.");
                    }
                    else
                    {
                        Console.WriteLine("Failed to update scooter. Please try again.");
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


    public static void DeleteScooter(User user)
    {
        string serialNumber;
        while (true)
        {
            bool deleteScooter;
            Console.WriteLine("What is the serial number");
            serialNumber = Console.ReadLine();
            if (Regex.IsMatch(serialNumber, @"^[a-zA-Z0-9]{10,17}$"))
            {
                deleteScooter = DatabaseInitializer.DeleteScooter(serialNumber);
                if (deleteScooter)
                {
                    Console.WriteLine("Scooter succesfully deleted");
                }
                else
                {
                    Console.WriteLine("Failed to delete Scooter. Please try again.");
                }
                break;
            }
            else
            {
                Console.WriteLine("The serial number should have between 10 to 17 characters");
            }
        }
    }

    public static void SearchScooter(User user)
    {
        string serialNumber;
        while (true)
        {
            Console.WriteLine("Please enter the scooter serial number to search:");
            serialNumber = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(serialNumber))
            {
                if (DatabaseInitializer.SearchScooter(serialNumber) == null)
                {
                    Console.WriteLine("Scooter not found.");
                }
                else
                {
                    Console.WriteLine(DatabaseInitializer.SearchScooter(serialNumber).ToString());
                    break;
                }
            }
            else
            {
                Console.WriteLine("Serial number cannot be empty. Please try again.\n");
            }
        }
    }

    public static bool GpsChecker(string latitudeinput, string longitudeinput)
    {
        if (!double.TryParse(latitudeinput, NumberStyles.Float, CultureInfo.InvariantCulture, out double latitude))
        {
            Console.WriteLine("Error: Invalid input for latitude. Please enter a decimal number with a period (For example. 51.92250).");
            return false;
        }

        if (!double.TryParse(longitudeinput, NumberStyles.Float, CultureInfo.InvariantCulture, out double longitude))
        {
            Console.WriteLine("Error: Invalid input for longitude. Please enter a decimal number with a period (For example. 4.47917).");
            return false;
        }

        bool hasFiveDecimals(double value)
        {
            string[] parts = value.ToString("G", CultureInfo.InvariantCulture).Split('.');
            return parts.Length == 2 && parts[1].Length >= 5;
        }

        if (!hasFiveDecimals(latitude) || !hasFiveDecimals(longitude))
        {
            Console.WriteLine("Latitude and longitude must have at least 5 decimal places.");
            return false;
        }

        bool isWithinRotterdam = latitude >= 51.85 && latitude <= 52.00 && longitude >= 4.35 && longitude <= 4.60;

        if (!isWithinRotterdam)
        {
            Console.WriteLine("Coordinates must be within the Rotterdam region.\nBetween 51.85 and 52.00 latitude and 4.35 and 4.60 longitude");
            return false;
        }

        return true;
    }
}