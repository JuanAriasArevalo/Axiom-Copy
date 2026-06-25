using Microsoft.AspNetCore.Components;
using Radzen;

namespace Axiom.Web.Classes;

/// <summary>
/// Shared base component for AXIOM pages/components.
/// Provides common loading-state handling, dialogs and notification helpers.
/// </summary>
public abstract class AxiomBaseComponent : ComponentBase
{
    [Inject] protected NotificationService NotificationService { get; set; } = null!;
    [Inject] protected DialogService DialogSvc { get; set; } = null!;

    protected bool IsLoading { get; private set; }

    protected DialogOptions DialogOptions { get; set; } = new()
    {
        AutoFocusFirstElement = true,
        CloseDialogOnEsc = false,
        ShowClose = true,
        Draggable = true,
        Resizable = false
    };

    protected async Task ExecuteWithLoadingAsync(Func<Task> action)
    {
        ArgumentNullException.ThrowIfNull(action);

        try
        {
            IsLoading = true;
            await InvokeAsync(StateHasChanged);

            await action();
        }
        catch (Exception ex)
        {
            NotifyChangeFailed(ex);
        }
        finally
        {
            IsLoading = false;
            await InvokeAsync(StateHasChanged);
        }
    }

    protected async Task<T> ExecuteWithLoadingAsync<T>(Func<Task<T>> action)
    {
        ArgumentNullException.ThrowIfNull(action);

        try
        {
            IsLoading = true;
            await InvokeAsync(StateHasChanged);

            return await action();
        }
        catch (Exception ex)
        {
            NotifyChangeFailed(ex);
            return default!;
        }
        finally
        {
            IsLoading = false;
            await InvokeAsync(StateHasChanged);
        }
    }

    protected async Task<bool> ConfirmAsync(string message, string title = "Confirm", string okButtonText = "Yes",
        string cancelButtonText = "No")
    {
        var result = await DialogSvc.Confirm(
            message,
            title,
            new ConfirmOptions
            {
                OkButtonText = okButtonText,
                CancelButtonText = cancelButtonText
            });

        return result == true;
    }

    #region Notifications

    protected void NotifyChangeSaved(string message = "Changes saved.")
    {
        NotificationService.Notify(NotificationSeverity.Info, message, duration: 5000, closeOnClick: true);
    }

    protected void NotifyChangeFailed(string message = "Changes failed.")
    {
        NotificationService.Notify(NotificationSeverity.Error, message, duration: 5000, closeOnClick: true);
    }

    protected void NotifyChangeFailed(Exception ex)
    {
        NotificationService.Notify(NotificationSeverity.Error, ex.Message, duration: 5000, closeOnClick: true);
    }

    protected void NotifyError(string message)
    {
        NotificationService.Notify(NotificationSeverity.Error, message, duration: 5000, closeOnClick: true);
    }

    protected void NotifyWarning(string message)
    {
        NotificationService.Notify(NotificationSeverity.Warning, message, duration: 5000, closeOnClick: true);
    }

    protected void NotifySuccess(string message)
    {
        NotificationService.Notify(NotificationSeverity.Success, message, duration: 5000, closeOnClick: true);
    }

    protected void NotifyInfo(string message)
    {
        NotificationService.Notify(NotificationSeverity.Info, message, duration: 5000, closeOnClick: true);
    }

    #endregion
}