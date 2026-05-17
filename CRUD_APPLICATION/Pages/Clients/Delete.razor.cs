using Microsoft.AspNetCore.Components;

namespace CRUD_APPLICATION.Pages.Clients
{
    public partial class Delete
    {
        
        [Parameter]
        public int Id { get; set; }

        private async Task DeleteClient()
        {


            var response = await Http.DeleteAsync("https://localhost:3000/api/Client/" + Id);

            navManager.NavigateTo("/Clients"); //NAvigations


        }
    }

}
