using System.Globalization;

namespace CityBike.Core;

public class ReceiptHelper
{
    private const int SecondsPerMinute = 60;

    private const decimal StudentDiscount = 0.1m;
    private const decimal PensionerDiscount = 0.2m;
    private const decimal StaffDiscount = 0.5m;
    public string Make
        (string? customerName, 
        int seconds, 
        int bikeId, 
        CustomerType customerType, 
        string? email, 
        bool sendEmail)
    {
        string receiptText = "";

        receiptText = receiptText + GetGreeting(customerName);
        
        receiptText = receiptText + "Kvitto för cykel " + bikeId + "\n";
        
        int startedMinutes = GetStartedMinutes(seconds);
        
        decimal priceBeforeDiscount = 10 + startedMinutes * 2.5m;
        if (priceBeforeDiscount > 250)
        {
            priceBeforeDiscount = 250;
        }
        receiptText = receiptText + "Tid: " + startedMinutes + " påbörjade minuter\n";
        receiptText = receiptText + "Pris före rabatt: " +
    FormatAmount(priceBeforeDiscount) + " kr\n";
            
        decimal discountAmount = CalculateDiscount(customerType, priceBeforeDiscount);
        
        if (discountAmount > 0)
        {
            receiptText = receiptText + "Rabatt: " +
                FormatAmount(discountAmount) + " kr\n";
        }        
        decimal finalPrice = priceBeforeDiscount - discountAmount;
    receiptText = receiptText + "Att betala: " +
    FormatAmount(finalPrice) + " kr\n";    
    receiptText = receiptText + GetEmailLine(email, sendEmail);
        
        return receiptText;
    }
    private string GetGreeting(string? customerName)
    {
        if (string.IsNullOrEmpty(customerName))
        {
            return "Hej!\n";
        }

        return "Hej " + customerName + "!\n";
    }

    private int GetStartedMinutes(int seconds)
    {
        int startedMinutes = seconds / SecondsPerMinute;

        if (seconds % SecondsPerMinute != 0)
        {
            startedMinutes = startedMinutes + 1;
        }

        return startedMinutes;
    }

    private decimal CalculateDiscount(CustomerType customerType, decimal priceBeforeDiscount)
    {
        decimal discountAmount = 0;

        if (customerType == CustomerType.Student)
            {
                discountAmount = priceBeforeDiscount * StudentDiscount;
            }
            else if (customerType == CustomerType.Pensioner)
            {
                discountAmount = priceBeforeDiscount * PensionerDiscount;
            }
            else if (customerType == CustomerType.Staff)
            {
                discountAmount = priceBeforeDiscount * StaffDiscount;
            }
        return discountAmount;
    }

    private string GetEmailLine(string? email, bool sendEmail)
    {
        if (!sendEmail)
        {
            return "";
        }

        if (email != null && email.Contains("@"))
        {
            return "Skickas till " + email + "\n";
        }

        return "Ingen giltig e-postadress, kvittot skickas inte\n";
    }

    private string FormatAmount(decimal amount)
    {
        return amount.ToString("0.00", CultureInfo.InvariantCulture)
                    .Replace('.', ',');
    }
}
