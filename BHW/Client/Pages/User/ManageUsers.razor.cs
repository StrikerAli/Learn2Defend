using BHW.Client.Pages.TrainingVideos;
using BHW.Client.PaginationModels;
using BHW.Client.Services.Interface;
using BHW.Common.DTO.TrainingDTO;
using BHW.Common.DTO.UserDTO;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Radzen;
using Radzen.Blazor;

namespace BHW.Client.Pages.User
{
    public partial class ManageUsers
    {

        //Services 
        [Inject]
        protected IAdminQuiz? _adminQuiz { get; set; }
        [Inject]
        protected IJSRuntime? _jsRuntime { get; set; }
        [Inject]
        protected TooltipService? _tooltipService { get; set; }
        [Inject]
        protected NavigationManager? _navigationManager { get; set; }
        [Inject]
        protected IUserServices? _userServices { get; set; }
        //Properties
        bool hideUpdate = false;
        bool hideAdd = true;
        bool isLoading = false;

        //Objects
        TabPosition tabPosition = TabPosition.Top;

        //RadzenDataGrid
        RadzenDataGrid<AdminUserDTO>? dataQuestionGrid;
        Pagination? page;
        IEnumerable<AdminUserDTO>? resultData;
        AdminUserDTO adminUserDTO = new AdminUserDTO();

        //Functions
        protected void OnChange(int index)
        {

        }
        async Task FirstPage()
        {
            if (dataQuestionGrid != null)
                await dataQuestionGrid.FirstPage();
        }
        async Task TenthPage()
        {
            if (dataQuestionGrid != null)
                await dataQuestionGrid.GoToPage(9);
        }
        async Task LastPage()
        {
            if (dataQuestionGrid != null)
                await dataQuestionGrid.LastPage();
        }

        async Task OnPage(PagerEventArgs args)
        {
            page = new Pagination();
            page.index = args.PageIndex + 1;
            page.skip = args.Skip;
            page.take = args.Top;
            await GetAdminUserList(page);
            StateHasChanged();
        }
        protected override async Task OnInitializedAsync()
        {
            isLoading = true;
            //await base.OnInitializedAsync();
            page = new Pagination();
            page.index = 1;
            page.skip = 0;
            page.take = 10;
            await GetAdminUserList(page);
            isLoading = false;
            StateHasChanged();
        }
        protected async Task GetAdminUserList(Pagination page)
        {
            resultData = await _userServices.GetAllAdminUsers();
            StateHasChanged();
        }
        protected RenderFragment OpenAddAdminUserComponent => (builder) =>
        {
            builder.OpenComponent<AddUserComponent>(0);
            builder.CloseComponent();
            StateHasChanged(); 
        };

        protected async Task CancelEdit(AdminUserDTO data)
        {
            dataQuestionGrid.CancelEditRow(data);
        }
        protected async Task DeleteRow(AdminUserDTO data)
        {
            var status = await ConfirmBox("Are you sure you?", "Do you really want to delete this record? This process cannot be undo.");
            if (status)
            {
                var response = await _userServices.DeleteAdminUserById(data.Id);
                if (response.Success)
                {
                    await ShowSuccessAlert("Success!", response.Message);
                    await OnInitializedAsync();
                }
                else
                {
                    await ShowErrorAlert("Error!", response.Message);
                }
            }
            StateHasChanged();
        }
        async Task EditRow(AdminUserDTO data)
        {
            hideUpdate = false;
            hideAdd = true;
            await dataQuestionGrid.EditRow(data);
            StateHasChanged();
        }
        async Task GoToDashboard(int id)
        {
            _navigationManager.NavigateTo($"/User/UserDashboard/{id}");
        }
        async Task SaveRow(AdminUserDTO data)
        {
            var response = await _userServices.UpdateAdminUser(data);
            if (response.Success)
            {
                dataQuestionGrid.CancelEditRow(data);
            }
            StateHasChanged();
        }



        // JS
        public async Task<bool> ConfirmBox(string title, string message)
        {
            var confrim = await _jsRuntime.InvokeAsync<bool>("confirmBox", title, message);
            return confrim;
        }
        public async Task ShowSuccessAlert(string title, string message)
        {
            await _jsRuntime.InvokeVoidAsync("submitQuizSuccess", title, message);
        }
        public async Task ShowErrorAlert(string title, string message)
        {
            await _jsRuntime.InvokeVoidAsync("submitQuizError", title, message);
        }

        // Tooltip
        void ShowTooltipEdit(ElementReference elementReference, TooltipOptions options = null) => _tooltipService.Open(elementReference, "Edit User!", options);
        void ShowTooltipDelete(ElementReference elementReference, TooltipOptions options = null) => _tooltipService.Open(elementReference, "Delete User!", options);
        void ShowTooltipDashboard(ElementReference elementReference, TooltipOptions options = null) => _tooltipService.Open(elementReference, "User Dashboard!", options);
        void ShowTooltipUserDetail(ElementReference elementReference, TooltipOptions options = null) => _tooltipService.Open(elementReference, "View Detail!", options);
    }
}
