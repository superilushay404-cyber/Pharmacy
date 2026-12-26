using System;
using System.Data;
using System.Globalization;

namespace Pharmacy;

class Program
{
    static void Main(string[] args)
    {
        List<Cure> cures = new List<Cure>();
        bool continueProgram = true;
        int idNumberCap = 1000;
        DateTime currentDate = DateTime.UtcNow.Date;
        Console.WriteLine($"Current date is {currentDate.ToShortDateString()}");

        while (continueProgram)
        {
            PrintInfo();
            bool isUserInputParseSuccess = int.TryParse(Console.ReadLine(), out int userInput);
            
            if (isUserInputParseSuccess == true)
            {
                if (userInput == 1)
                {
                    Console.WriteLine("Enter name of new cure");
                    string nameOfNewCure = Console.ReadLine();

                    if (!string.IsNullOrEmpty(nameOfNewCure))
                    {
                        Console.WriteLine("Enter a creator of this cure");
                        string nameOfCreator = Console.ReadLine();

                        if (!string.IsNullOrEmpty(nameOfCreator))
                        {
                            Console.WriteLine("Enter price of the cure");
                            bool IsParseOfPriceOfTheCureSuccess = float.TryParse(Console.ReadLine(), out float priceOfTheCure);

                            if (IsParseOfPriceOfTheCureSuccess == true)
                            {
                                bool isParseOfAmountOfAvaivabeCureSuccess = int.TryParse(Console.ReadLine(), out int amountOfAvaivableCure);

                                if (isParseOfAmountOfAvaivabeCureSuccess == true)
                                {
                                    bool isIdNotUnique = true;
                                    int finalId = 0;
                                    int tryes = 0;

                                    while (isIdNotUnique)
                                    {
                                        Random random = new Random();
                                        int id = random.Next(0, idNumberCap);
                                        Cure findedCure = GetCureById(cures, id);

                                        if (findedCure == null)
                                        {
                                            finalId = id;
                                            isIdNotUnique = false;
                                        }
                                        else
                                        {
                                            tryes++;
                                        }

                                        if (tryes > 100)
                                        {
                                            idNumberCap *= 10;
                                        }
                                    }



                                    Cure cure = new Cure(nameOfNewCure, finalId, nameOfCreator, priceOfTheCure, amountOfAvaivableCure);
                                    Console.WriteLine("Success");
                                }
                                else
                                {
                                    Console.WriteLine("Input is not a number");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Input is not a number");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Empty input");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Empty input");
                    }
                }
                else if (userInput == 2)
                {
                    if (cures.Count > 0)
                    {
                        for (int i = 0; i <= cures.Count; i++)
                        {
                            Console.WriteLine($"Name: {cures[i].Name}, id: {cures[i].ID}, price: {cures[i].Price}");
                        }
                    }
                    else
                    {
                        Console.WriteLine("There is no cures yet");
                    }
                }
                else if (userInput == 3)
                {
                    Console.WriteLine("Enter id of cure");
                    bool isParseIdOfCureSuccess = int.TryParse(Console.ReadLine(), out int idOfCure);

                    if (isParseIdOfCureSuccess == true)
                    {
                        Cure findedCure = GetCureById(cures, idOfCure);

                        if (findedCure != null)
                        {
                            Console.WriteLine($"Name: {findedCure.Name}, id: {findedCure.ID}, avaivable amount : {findedCure.AvaivableAmount}");
                        }
                        else
                        {
                            Console.WriteLine("Couldnt find cure");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Input is not a number");
                    }
                }
                else if (userInput == 4)
                {
                    Console.WriteLine("Enter 1 to change name and 2 to change creator of cure");
                    bool isParseUserChoiceInputSuccess = int.TryParse(Console.ReadLine(), out int userChoice);

                    if (isParseUserChoiceInputSuccess == true)
                    {
                        if (userChoice == 1)
                        {
                            Console.WriteLine("Enter new name of cure");
                            string newNameOfCure = Console.ReadLine();

                            if (!string.IsNullOrEmpty(newNameOfCure))
                            {
                                Console.WriteLine("Enter id of cure");
                                bool isIdParseSuccess = int.TryParse(Console.ReadLine(), out int idOfCure);

                                if (isIdParseSuccess == true)
                                {
                                    Cure findedCure = GetCureById(cures, idOfCure);

                                    if (findedCure != null)
                                    {
                                        findedCure.Name = newNameOfCure;
                                        Console.WriteLine("Success");
                                    }
                                    else
                                    {
                                        Console.WriteLine("Couldnt find a cure");
                                    }
                                }
                                else
                                {
                                    Console.WriteLine("Input is not a number");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Wrong input");
                            }
                        }
                        else if (userChoice == 2)
                        {
                            Console.WriteLine("Enter new creator of cure");
                            string newCreatorOfCure = Console.ReadLine();

                            if (!string.IsNullOrEmpty(newCreatorOfCure))
                            {
                                Console.WriteLine("Enter id of cure");
                                bool isIdParseSuccess = int.TryParse(Console.ReadLine(), out int idOfCure);

                                if (isIdParseSuccess == true)
                                {
                                    Cure findedCure = GetCureById(cures, idOfCure);

                                    if (findedCure != null)
                                    {
                                        findedCure.Creator = newCreatorOfCure;
                                        Console.WriteLine("Success");
                                    }
                                    else
                                    {
                                        Console.WriteLine("Couldnt find a cure");
                                    }
                                }
                                else
                                {
                                    Console.WriteLine("Input is not a number");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Wrong input");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Wrong input");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Input is not number");
                    }
                }
                else if (userInput == 5)
                {
                    Console.WriteLine("Enter id of cure to delete");
                    bool isIdParseSuccess = int.TryParse(Console.ReadLine(), out int idOfCure);

                    if (isIdParseSuccess == true)
                    {
                        Cure findedCure = GetCureById(cures, idOfCure);

                        if (findedCure != null)
                        {
                            cures.Remove(findedCure);
                            Console.WriteLine("Success");
                        }
                        else
                        {
                            Console.WriteLine("Coudlnt find this cure");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Input is not a number");
                    }
                }
                else if (userInput == 6)
                {
                    Console.WriteLine("Enter id of cure to sell");
                    bool isParseOfIdSuccess = int.TryParse(Console.ReadLine(), out int idOfCure);

                    if (isParseOfIdSuccess == true)
                    {
                        Cure findedCure = GetCureById(cures, idOfCure);

                        if (findedCure != null)
                        {
                            if (findedCure.AvaivableAmount > 0)
                            {
                                Console.WriteLine("Enter amount of cure");
                                bool isAmountOfCureParseSuccess = int.TryParse(Console.ReadLine(), out int amountOfCure);

                                if (isAmountOfCureParseSuccess == true)
                                {
                                    if (findedCure.AvaivableAmount <= amountOfCure)
                                    {
                                        Console.WriteLine($"Total price is {findedCure.Price * amountOfCure}. Enter yes to proceed and no to cancel");
                                        string userChoice = Console.ReadLine();

                                        if (!string.IsNullOrEmpty(userChoice))
                                        {
                                            if (userChoice == "Yes" || userChoice == "yes")
                                                findedCure.AvaivableAmount -= amountOfCure;
                                            Console.WriteLine("Sucess");
                                        }
                                        else if (userChoice == "No" || userChoice == "no")
                                        {
                                            Console.WriteLine("Canceled");
                                        }
                                    }
                                }
                                else
                                {
                                    Console.WriteLine("Input is not a number");
                                }
                            }
                            else
                            {
                                Console.WriteLine("This cure is not avaivable (all cures sold)");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Couldnt find curse by id");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Input is not a number");
                    }
                }
                else if (userInput == 7)
                {
                    Console.WriteLine("Enter id of cure to get more");
                    bool isParseOfIdSuccess = int.TryParse(Console.ReadLine(), out int idOfCure);

                    if (isParseOfIdSuccess == true)
                    {
                        Cure findedCure = GetCureById(cures, idOfCure);

                        if (findedCure != null)
                        {
                            Console.WriteLine("Enter amount of cure");
                            bool isAmountOfCureParseSuccess = int.TryParse(Console.ReadLine(), out int amountOfCure);

                            if (isAmountOfCureParseSuccess == true)
                            {
                                findedCure.AvaivableAmount += amountOfCure;
                                Console.WriteLine("Success");
                            }
                            else
                            {
                                Console.WriteLine("Input is not a number");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Couldnt find curse by id");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Input is not a number");
                    }
                }
                else if (userInput == 9)
                {
                    float totalPrice = 0;

                    foreach (Cure cure in cures)
                    {
                        totalPrice += cure.Price * cure.AvaivableAmount;
                    }

                    Console.WriteLine($"Total price of all cures is {totalPrice}");
                }
                else
                {
                    Console.WriteLine("Wrong input");
                }
            }
            else 
            {
                Console.WriteLine("Input is not a number");
            }
        }
    }
    
    public static void PrintInfo() 
    {
        Console.WriteLine("Enter 1 to add new cure");
        Console.WriteLine("Enter 2 to see all cures");
        Console.WriteLine("Enter 3 to find cure by id");
        Console.WriteLine("Enter 4 to change info about cure");
        Console.WriteLine("Enter 5 to delete a cure by id");
        Console.WriteLine("Enter 6 to sell cure");
        Console.WriteLine("Enter 7 to get more cure");
        Console.WriteLine("Enter 8 to see expired cure");
        Console.WriteLine("Enter 9 to see total price of all cures");
    }
    
    public static Cure GetCureById(List<Cure> cures, int id)
    {
        foreach (Cure cure in cures)
        {
            if (cure.ID == id)
            {
                return cure;
            }
        }
        
        return null;
    }

    public static DateTime SetExpiredDayForCure()
    {
        Console.WriteLine("Enter year");
        DateTime dt = DateTime.Now;
        string input = dt.ToString();
        //Convert.ToDateTime(dt, CultureInfo.InvariantCulture.* *);
    }
}