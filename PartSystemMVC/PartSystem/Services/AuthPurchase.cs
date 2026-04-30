using PartSystem.DTOs;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace PartSystem.Services
{
    public class AuthPurchase
    {
        private HttpClient httpClient;

        public AuthPurchase(HttpClient HttpClient)
        {
            httpClient = HttpClient;
        }

        public async Task<int> HandlePurchase(PurchaseInfoDto purchaseInfo, string[] errors)
        {
            using StringContent jsonContent = new(JsonSerializer.Serialize(new 
            {
                vendor = purchaseInfo.VendorId,
                trans = purchaseInfo.TransactionId,
                cc = purchaseInfo.CreditCardNum.ToString(),
<<<<<<< HEAD
                name = purchaseInfo.CardName,
=======
                name = purchaseInfo.Name,
>>>>>>> 967b1f6587cb3407fa7b9a51e045643e22c4f382
                exp = purchaseInfo.ExpMonth.ToString() + "/" + purchaseInfo.ExpYear.ToString(),
                amount = purchaseInfo.Amount.ToString()
            }),Encoding.UTF8,
            "application/json");

            using HttpResponseMessage response = await httpClient.PostAsync("", jsonContent);
            var jsonResponse = await response.Content.ReadFromJsonAsync<CreditCardResponseDto>();

<<<<<<< HEAD
            errors = jsonResponse.Errors;
            return jsonResponse.Authorization;

            //if (jsonResponse.Errors == null)
            //{
            //    errors = jsonResponse.Errors;
            //    return -1;
            //}

            //else
            //{
            //    return jsonResponse.Authorization;
            //}
=======
            if (jsonResponse.Errors.Length > 0)
            {
                errors = jsonResponse.Errors;
                return 0;
            }

            else
            {
                return jsonResponse.Authorization;
            }
>>>>>>> 967b1f6587cb3407fa7b9a51e045643e22c4f382
        }

        // Randomly generates a Transaction ID for this transaction.
        public string GenerateTransactionId()
        {
            Random rand = new Random();

            string transId = "907 - ";
            string suffix = " - 296";

            for (int i = 1; i < 10; i++)
            {
                int randomInt = rand.Next(0, 10);
                string randomIntToString = randomInt.ToString();

                transId += randomIntToString;
            }

            transId += suffix;

            return transId;
        }
    }
}
