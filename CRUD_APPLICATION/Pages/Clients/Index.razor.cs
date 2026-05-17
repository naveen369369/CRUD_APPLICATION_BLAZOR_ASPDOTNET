using CRUD_APPLICATION.Models;
using System.Net.Http.Json;

namespace CRUD_APPLICATION.Pages.Clients
{
    public partial class Index
    {

        private List<Client>? clients;

        protected override async Task OnInitializedAsync()
        {
            clients = await Http.GetFromJsonAsync<List<Client>>("https://localhost:3000/api/Client");

        }
    }
}
