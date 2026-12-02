using System.Globalization;

namespace CityBike.Core;

public class ReceiptHelper
{
    public string Make(string? customerName, int seconds, int bikeId, int customerType, string? email, bool sendEmail)
    {
        string receiptText = "";
        if (customerName != null)
        {
            if (customerName.Length > 0)
            {
                receiptText = receiptText + "Hej " + customerName + "!\n";
            }
            else
            {
                receiptText = receiptText + "Hej!\n";
            }
        }
        else
        {
            receiptText = receiptText + "Hej!\n";
        }
        receiptText = receiptText + "Kvitto för cykel " + bikeId + "\n";
        int startedMinutes = seconds / 60;
        if (seconds % 60 != 0)
        {
            startedMinutes = startedMinutes + 1;
        }
        decimal priceBeforeDiscount = 10 + startedMinutes * 2.5m;
        if (priceBeforeDiscount > 250)
        {
            priceBeforeDiscount = 250;
        }
        receiptText = receiptText + "Tid: " + startedMinutes + " påbörjade minuter\n";
        receiptText = receiptText + "Pris före rabatt: " + priceBeforeDiscount.ToString("0.00", CultureInfo.InvariantCulture).Replace('.', ',') + " kr\n";
        decimal discountAmount = 0;
        if (customerType == 1)
        {
            discountAmount = priceBeforeDiscount * 0.1m;
        }
        else if (customerType == 2)
        {
            discountAmount = priceBeforeDiscount * 0.2m;
        }
        else if (customerType == 3)
        {
            discountAmount = priceBeforeDiscount * 0.5m;
        }
        if (discountAmount > 0)
        {
            receiptText = receiptText + "Rabatt: " + discountAmount.ToString("0.00", CultureInfo.InvariantCulture).Replace('.', ',') + " kr\n";
        }
        decimal finalPrice = priceBeforeDiscount - discountAmount;
        receiptText = receiptText + "Att betala: " + finalPrice.ToString("0.00", CultureInfo.InvariantCulture).Replace('.', ',') + " kr\n";
        if (sendEmail)
        {
            if (email != null && email.Contains("@"))
            {
                receiptText = receiptText + "Skickas till " + email + "\n";
            }
            else
            {
                receiptText = receiptText + "Ingen giltig e-postadress, kvittot skickas inte\n";
            }
        }
        return receiptText;
    }
}
