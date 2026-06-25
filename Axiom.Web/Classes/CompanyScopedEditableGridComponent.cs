using Axiom.Shared.Extensions;
using Axiom.Shared.Models;
using Axiom.Web.Components;
using Axiom.Web.Services;
using Microsoft.AspNetCore.Components;

namespace Axiom.Web.Classes;

public abstract class CompanyScopedEditableGridComponent<TDto> : AxiomBaseComponent, IDisposable
    where TDto : BaseDto, ICompanyScopedDto
{
    [Inject] protected Cache Cache { get; set; } = null!;

    protected AxiomDataGrid<TDto> Grid = null!;
    protected List<TDto> Items { get; private set; } = [];
    protected TDto? OriginalItem { get; private set; }
    protected long CompanyId { get; private set; }
    protected bool IsEditing { get; private set; }

    protected virtual string CreateSuccessMessage => "Item created.";
    protected virtual string UpdateSuccessMessage => "Item updated.";
    protected virtual string DeleteSuccessMessage => "Item deleted.";
    protected virtual string DeleteDialogTitle => "Delete item";
    protected virtual string DeleteButtonText => "Delete";
    protected virtual string CancelButtonText => "Cancel";

    protected override async Task OnInitializedAsync()
    {
        Cache.OnChange += OnCacheChanged;
        Cache.SelectedCompanyIdChanged += OnSelectedCompanyIdChanged;
        CompanyId = Cache.UserInfo?.DefaultCompany?.Id ?? 0;

        await RefreshAsync();
    }

    protected async Task RefreshAsync()
    {
        await ExecuteWithLoadingAsync(async () =>
        {
            if (CompanyId <= 0)
            {
                Items = [];
                return;
            }

            Items = SortItems(await LoadItemsAsync(CompanyId)).ToList();
        });
    }

    protected async Task AddItem()
    {
        if (CompanyId <= 0)
            return;

        var item = CreateNewItem(CompanyId);
        item.CompanyId = CompanyId;

        Items.Insert(0, item);

        await Grid.InsertRow(item);

        IsEditing = true;
    }

    protected async Task EditItem(TDto item)
    {
        RememberOriginalValue(item);

        await Grid.EditRow(item);

        IsEditing = true;
    }

    protected async Task SaveItem(TDto item)
    {
        if (!Grid.IsValid)
            return;

        await Grid.UpdateRow(item);
    }

    protected void CancelEdit(TDto item)
    {
        RestoreOriginalValue(item);

        if (IsNew(item))
        {
            Items.Remove(item);
        }

        Grid.CancelEditRow(item);

        IsEditing = false;
    }

    protected async Task OnCreateRow(TDto item)
    {
        await ExecuteWithLoadingAsync(async () =>
        {
            item.CompanyId = CompanyId;
            var savedItem = await CreateItemAsync(item);

            var index = Items.IndexOf(item);
            if (index >= 0 && savedItem is not null)
            {
                Items[index] = savedItem;
            }

            IsEditing = false;

            NotifyChangeSaved(CreateSuccessMessage);

            await ReSort();
        });
    }

    protected async Task OnUpdateRow(TDto item)
    {
        await ExecuteWithLoadingAsync(async () =>
        {
            await UpdateItemAsync(item);

            ForgetOriginalValue(item);
            NotifyChangeSaved(UpdateSuccessMessage);

            await ReSort();

            IsEditing = false;
        });
    }

    protected async Task DeleteItem(TDto item)
    {
        var confirmed = await ConfirmAsync(
            GetDeleteConfirmationMessage(item),
            DeleteDialogTitle,
            DeleteButtonText,
            CancelButtonText);

        if (!confirmed)
            return;

        await ExecuteWithLoadingAsync(async () =>
        {
            await DeleteItemAsync(item.Id);

            Items.Remove(item);
            NotifyChangeSaved(DeleteSuccessMessage);

            await ReSort();
        });
    }

    protected static bool IsNew(TDto item)
    {
        return EqualityComparer<long>.Default.Equals(item.Id, 0);
    }

    private void RememberOriginalValue(TDto item)
    {
        if (IsNew(item))
            return;

        OriginalItem = item.DeepCopy();
    }

    private void RestoreOriginalValue(TDto item)
    {
        if (OriginalItem is null)
            return;

        RestoreOriginalValue(item, OriginalItem);

        ForgetOriginalValue(item);
    }

    private void ForgetOriginalValue(TDto item)
    {
        if (!IsNew(item))
        {
            OriginalItem = null;
        }
    }

    private void OnSelectedCompanyIdChanged(long? companyId)
    {
        _ = InvokeAsync(async () =>
        {
            var nextCompanyId = companyId ?? 0;
            if (CompanyId == nextCompanyId)
                return;

            CompanyId = nextCompanyId;
            OriginalItem = null;

            await RefreshAsync();

            await Grid.Reload();
        });
    }

    private void OnCacheChanged()
    {
        OnSelectedCompanyIdChanged(Cache.UserInfo?.DefaultCompany?.Id);
    }

    private async Task ReSort()
    {
        Items = SortItems(Items).ToList();

        await Grid.Reload();
    }

    protected abstract Task<IEnumerable<TDto>> LoadItemsAsync(long companyId);
    protected abstract TDto CreateNewItem(long companyId);
    protected abstract Task<TDto?> CreateItemAsync(TDto item);
    protected abstract Task UpdateItemAsync(TDto item);
    protected abstract Task DeleteItemAsync(long id);
    protected abstract string GetDeleteConfirmationMessage(TDto item);
    protected abstract void RestoreOriginalValue(TDto target, TDto original);

    protected virtual IEnumerable<TDto> SortItems(IEnumerable<TDto> items)
    {
        return items;
    }

    public void Dispose()
    {
        Cache.OnChange -= OnCacheChanged;
        Cache.SelectedCompanyIdChanged -= OnSelectedCompanyIdChanged;
    }
}
