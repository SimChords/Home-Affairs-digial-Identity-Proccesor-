using System;
public class CitizenProfile
{
    public string FullName { get; set; }
    public string IDNumber { get; set; }
    public int Age { get; set; }
    public string CitizenName { get; set; }

    public CitizenProfile(string fullName, string idNumber, string citizenName)
    {
        FullName = fullName;
        IDNumber = idNumber;
        CitizenName = citizenName;


        if (!string.IsNullOrEmpty(idNumber) && idNumber.Length >= 6)
        {
            Age = CalculateAge(idNumber);
        }
        else 
        {
            Age = 0;
        }
    }
    // Age Calculation
    private int CalculateAge(string idNumber)
    {
        if (idNumber.Length < 6)
            return 0;

        string dob = idNumber.Substring(0, 6);

        int year = int.Parse(dob.Substring(0, 2));
        int month = int.Parse(dob.Substring(2, 2));
        int day = int.Parse(dob.Substring(4, 2));

        int fullYear = (year > DateTime.Now.Year % 100)
            ? 1900 + year
            : 2000 + year;

        DateTime birthDate = new DateTime(fullYear, month, day);

        int age = DateTime.Now.Year - birthDate.Year;

        if (DateTime.Now < birthDate.AddYears(age))
            age--;
        return age;
    }
    // Validation
    public string ValidateID()
    {
            if (string.IsNullOrEmpty(IDNumber))
                return "Invalid ID: ID Number cannot be empty.";

        if (IDNumber.Length != 13)
                return "Invalid ID: ID Number must be 13 digits long.";
            if (!long.TryParse(IDNumber, out _))
                return "Invalid ID: ID Number must contain only digits.";
        if (Age < 0 || Age > 120)
                return "Invalid ID: Ivalid age ";
                return "Valid ID";

        }
    // Profile
    public string GetProfileSummary()
    {
        return
        "== Citizen Profile Summary ==\r\n" +


        "Full Name   :" + FullName + "\r\n" +
        "ID Number   : " + IDNumber + "\r\n" +
        "Citizenship : " + CitizenName + "\r\n" +
        "Age  : " + Age + "\r\n\r\n" +


        "Status: " + ValidateID();

            }




    }
