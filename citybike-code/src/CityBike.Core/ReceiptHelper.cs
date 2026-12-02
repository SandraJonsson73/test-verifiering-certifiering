using System.Globalization;

namespace CityBike.Core;

public class ReceiptHelper
{
    public string Make(string? customerName, int seconds, int bikeId, int customerType, string? email, bool sendEmail)
    {
        string r = "";
        if (customerName != null)
        {
            if (customerName.Length > 0)
            {
                r = r + "Hej " + customerName + "!\n";
            }
            else
            {
                r = r + "Hej!\n";
            }
        }
        else
        {
            r = r + "Hej!\n";
        }
        r = r + "Kvitto för cykel " + bikeId + "\n";
        int m = seconds / 60;
        if (seconds % 60 != 0)
        {
            m = m + 1;
        }
        decimal p = 10 + m * 2.5m;
        if (p > 250)
        {
            p = 250;
        }
        r = r + "Tid: " + m + " påbörjade minuter\n";
        r = r + "Pris före rabatt: " + p.ToString("0.00", CultureInfo.InvariantCulture).Replace('.', ',') + " kr\n";
        decimal d = 0;
        if (customerType == 1)
        {
            d = p * 0.1m;
        }
        else if (customerType == 2)
        {
            d = p * 0.2m;
        }
        else if (customerType == 3)
        {
            d = p * 0.5m;
        }
        if (d > 0)
        {
            r = r + "Rabatt: " + d.ToString("0.00", CultureInfo.InvariantCulture).Replace('.', ',') + " kr\n";
        }
        decimal f = p - d;
        r = r + "Att betala: " + f.ToString("0.00", CultureInfo.InvariantCulture).Replace('.', ',') + " kr\n";
        if (sendEmail)
        {
            if (email != null && email.Contains("@"))
            {
                r = r + "Skickas till " + email + "\n";
            }
            else
            {
                r = r + "Ingen giltig e-postadress, kvittot skickas inte\n";
            }
        }
        return r;
    }
}
