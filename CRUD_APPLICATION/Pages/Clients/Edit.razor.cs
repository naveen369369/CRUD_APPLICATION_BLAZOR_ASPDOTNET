using CRUD_APPLICATION.Models;
using Microsoft.AspNetCore.Components;
using System.Net.Http.Json;
using System.Text.Json.Nodes;

namespace CRUD_APPLICATION.Pages.Clients
{
    public partial class Edit
    {
       
        [Parameter]
        public int Id { get; set; }
        public Client? client = null;
        public ClientDto clientData { set; get; } = new();
        public JsonNode Errors { set; get; } = new JsonObject();

        protected override async Task OnParametersSetAsync()
        {
            try
            {
                client = await Http.GetFromJsonAsync<Client>("https://localhost:3000/api/Client/" + Id);
                clientData.FirstName = client?.FirstName ?? "";
                clientData.LastName = client?.LastName ?? "";
                clientData.Email = client?.Email ?? "";
                clientData.Phone = client?.Phone ?? "";
                clientData.Address = client?.Address ?? "";
                clientData.Status = client?.Status ?? "";

            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception: " + ex.Message);
            }
        }
        private async Task SaveClient()
        {
            var response = await Http.PutAsJsonAsync("https://localhost:3000/api/Client/" + Id, clientData);

            if (response.IsSuccessStatusCode)
            {
                navManager.NavigateTo("/Clients");
            }
            else
            {
                var strResponse = await response.Content.ReadAsStringAsync();
                try
                {
                    Console.WriteLine("Json Response: \n" + strResponse);
                    JsonNode? jsonResponse = JsonNode.Parse(strResponse);

                    Errors = jsonResponse?["errors"] as JsonNode ?? new JsonObject();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Exception: " + ex.Message);
                }


            }
        }

        private void LimitPhoneLength(ChangeEventArgs e)
        {
            if (e.Value != null)
            {
                // Keep only digits
                var numbersOnly = new string(
                    e.Value.ToString()!
                    .Where(char.IsDigit)
                    .ToArray());

                // Limit to 10 digits
                if (numbersOnly.Length > 10)
                {
                    numbersOnly = numbersOnly[..10];
                }

                clientData.Phone = numbersOnly;
            }
        }
    }

}

