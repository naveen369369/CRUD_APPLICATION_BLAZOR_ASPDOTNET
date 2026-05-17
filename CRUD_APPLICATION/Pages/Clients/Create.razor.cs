using CRUD_APPLICATION.Models;
using System.Net.Http.Json;
using System.Text.Json.Nodes;

namespace CRUD_APPLICATION.Pages.Clients
{
    public partial class Create
    {

        public ClientDto clientData { set; get; } = new();
        public JsonNode Errors { set; get; } = new JsonObject();

        private async Task SaveClient()
        {
            var response = await Http.PostAsJsonAsync("https://localhost:3000/api/Client", clientData);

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
    }
}

