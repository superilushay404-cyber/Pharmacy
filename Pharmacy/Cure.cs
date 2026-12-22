using System;

namespace Pharmacy;

public class Cure
{
    public Cure(string name, int id, string creator, float price, int avaivableAmount)
    {
        Name = name;
        ID = id;
        Creator = creator;
        Price = price;
        AvaivableAmount = avaivableAmount;
    }
    
    public string Name {get; set;}
    
    public int ID {get; set;}
    
    public string Creator {get; set;}
    
    public float Price {get; set;}
    
    public int AvaivableAmount {get; set;}
    
    public DateTime ExpirationDate {get; set;}
    
}