using BHW.Client.Services.Interface;
using BHW.Common.DTO.TrainingDTO;
using BHW.Common.DTO.UserDTO;
using BHW.Data.Infrastructure.Entities;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using Radzen;

namespace BHW.Client.Pages.User
{
    public partial class AddUserComponent
    {
        // Services
        [Inject]
        protected IUserServices? _userServices { get; set; }
        [Inject]
        protected IJSRuntime? _jSRuntime { get; set; }
        [Inject]
        protected DialogService? _dialogService { get; set; }

        //Properties
        bool isAdmin = false;
        [Parameter]
        public int Id { get; set; }
        //Objects
        protected AdminUserDTO? adminUserDTO = new();
        protected List<UserDepartment> userDepartments = new();
        protected List<UserDesignation> userDesignations = new();
        protected List<UserGroup> userGroups = new();

        //EventCallBacks
        [Parameter]
        public EventCallback OnLoadUserList { get; set; }

        public async Task LoadUserList()
        {
            await OnLoadUserList.InvokeAsync();
            StateHasChanged();
        }
        //Functions
        protected override async Task OnInitializedAsync()
        {
            userDepartments = await _userServices.GetAllUserDepartments();
            userDesignations = await _userServices.GetAllUserDesignations();
            userGroups = await _userServices.GetAllUserGroups();

            await base.OnInitializedAsync();
            StateHasChanged();
        }
        protected async Task SaveAdminUser(AdminUserDTO data)
        {
            data.RoleId = isAdmin? 2 : 0;   
            var response = await _userServices.SaveAdminUser(data);
            if (response.Success)
            {
                adminUserDTO = new();
                await ShowSuccessAlert("Success!", response.Message);
                _dialogService.Close();
               await LoadUserList();

            }
            else
            {

                await ShowErrorAlert("Error!", response.Message);
            }
            StateHasChanged();
        }
        //Dropdown Functions
        void SelectDepartment(object value)
        {
            var drop = userDepartments.FirstOrDefault(x => x == value);
            adminUserDTO.DepartmentId = (int)drop.Id;
        }
        void SelectDesignation(object value)
        {
            var drop = userDesignations.FirstOrDefault(x => x == value);
            adminUserDTO.DesignationId = (int)drop.Id;
            StateHasChanged();
        }
        void SelectGroup(object value)
        {
            var drop = userGroups.FirstOrDefault(x => x == value);
            adminUserDTO.GroupId = (int)drop.Id;
            StateHasChanged();
        }
        // JS
        public async Task ShowSuccessAlert(string title, string message)
        {
            await _jSRuntime.InvokeVoidAsync("submitQuizSuccess", title, message);
        }
        public async Task ShowErrorAlert(string title, string message)
        {
            await _jSRuntime.InvokeVoidAsync("submitQuizError", title, message);
        }
    }
}
