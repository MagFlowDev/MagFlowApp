using MagFlow.BLL.Services;
using MagFlow.Shared.DTOs.CompanyScope;
using MagFlow.Shared.Models;
using MagFlow.Shared.Models.Enumerators;
using MagFlow.Shared.Models.FormModels;
using MagFlow.Web.Components.Dialogs;
using MagFlow.Web.Resources;
using MudBlazor;

namespace MagFlow.Web.Pages.Modules.Contractors.Contractor
{
    public partial class Contractor
    {
        private ContractorDTO? _contractor { get; set; }

        private SectionsEnums.ContractorDetailsSection _currentSection = SectionsEnums.ContractorDetailsSection.GeneralInformation;
        private bool _isMenuOpened = false;

        bool _loadingDelete = false;
        bool _loadingSave = false;
        bool _isBusy = false;

        protected override async Task OnParametersSetAsync()
        {
            if (!int.TryParse(ContractorId, out var id))
            {
                _contractor = null;
                return;
            }

            if (_contractor?.Id == id)
                return;

            var requestedId = ContractorId;
            _contractor = null;
            var contractor = await ContractorService.GetEntityAsync(id);

            if (ContractorId == requestedId)
                _contractor = contractor;
        }

        private async Task RestoreItem()
        {
            if (!HasModulePermission("Contractors", PermissionFlags.Edit))
                return;

            if (_contractor == null || _loadingDelete || _isBusy)
                return;

            try
            {
                _isBusy = true;
                _loadingDelete = true;

                var parameters = new DialogParameters<ConfirmRestoreDialog> { { x => x.ContentText, string.Format(Localizer[Langs.RestoreContractorConfirmation], _contractor?.Name) } };
                var dialog = await DialogService.ShowAsync<ConfirmRestoreDialog>(Localizer[Langs.RestoreContractorConfirmation], parameters);
                var confirmation = await dialog.Result;
                if (confirmation != null && !confirmation.Canceled)
                {
                    var result = await ContractorService.RestoreEntity(_contractor);
                    if (result == Enums.Result.Success)
                    {
                        NavigationManager.NavigateTo("/");
                        Snackbar.Add(Localizer[Langs.RestoreSuccess], Severity.Success);
                    }
                    else
                    {
                        Snackbar.Add(Localizer[Langs.RestoreFailed], Severity.Error);
                    }
                }
            }
            finally
            {
                _isBusy = false;
                _loadingDelete = false;
            }
        }

        private async Task DeleteItem()
        {
            if (!HasModulePermission("Contractors", PermissionFlags.Delete))
                return;

            if (_contractor == null || _loadingDelete || _isBusy)
                return;

            try
            {
                _isBusy = true;
                _loadingDelete = true;

                var parameters = new DialogParameters<ConfirmDeleteDialog> { { x => x.ContentText, string.Format(Localizer[Langs.DeleteContractorConfirmation], _contractor?.Name) } };
                var dialog = await DialogService.ShowAsync<ConfirmDeleteDialog>(Localizer[Langs.DeleteContractorConfirmation], parameters);
                var confirmation = await dialog.Result;
                if (confirmation != null && !confirmation.Canceled)
                {
                    var result = await ContractorService.DeleteEntity(_contractor);
                    if (result == Enums.Result.Success)
                    {
                        NavigationManager.NavigateTo("/");
                        Snackbar.Add(Localizer[Langs.DeleteSuccess], Severity.Success);
                    }
                    else
                    {
                        Snackbar.Add(Localizer[Langs.DeleteFailed], Severity.Error);
                    }
                }
            }
            finally
            {
                _isBusy = false;
                _loadingDelete = false;
            }
        }

        private async Task SaveChanges(ContractorFormModel model)
        {
            if (!HasModulePermission("Contractors", PermissionFlags.Edit))
                return;

            if (_isBusy || _contractor is not { RemovedAt: null } contractor ||
                contractor.Status == Enums.EntityStatus.Deleted)
                return;

            try
            {
                _isBusy = true;
                _loadingSave = true;

                var result = await ContractorService.UpdateGeneralInformation(contractor.Id, model);
                if (result == MagFlow.Shared.Models.Enums.Result.Success)
                {
                    var updated = await ContractorService.GetEntityAsync(contractor.Id);
                    if (updated is not null && ReferenceEquals(_contractor, contractor))
                        _contractor = updated;

                    Snackbar.Add(Localizer[Langs.ChangesSaved], MudBlazor.Severity.Success);
                }
                else
                {
                    Snackbar.Add(Localizer[Langs.ErrorOccured], MudBlazor.Severity.Error);
                }
            }
            finally
            {
                _isBusy = false;
                _loadingSave = false;
            }
        }

        private void OnSectionChanged(SectionsEnums.ContractorDetailsSection section)
        {
            if (_currentSection == section)
                return;
            _currentSection = section;
            StateHasChanged();
        }
    }
}
