using KanaFlick.Constants;
using KanaFlick.ViewModel;
using Plugin.InAppBilling;

namespace KanaFlick;

public partial class SettingsPage : ContentPage
{
    private readonly SettingsViewModel _viewModel;

    public SettingsPage(SettingsViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        UpdatePurchaseUi(Preferences.Get(MonetizationConstants.RemoveAdsPreferenceKey, false));
    }

    private async void OnPurchaseClicked(object sender, EventArgs e)
    {
        await PurchaseItemAsync(MonetizationConstants.RemoveAdsProductId);
    }

    private async void OnRestorePurchaseClicked(object sender, EventArgs e)
    {
        await RestorePurchaseAsync(MonetizationConstants.RemoveAdsProductId);
    }

    public async Task PurchaseItemAsync(string productId)
    {
        try
        {
            var billing = CrossInAppBilling.Current;

            // Connect to the billing service
            var connected = await billing.ConnectAsync();
            if (!connected)
            {
                StatusLabel.Text = "Could not connect to the billing service.";
                return;
            }

            // Check if the user has already purchased the item
            var purchases = await billing.GetPurchasesAsync(ItemType.InAppPurchase);
            if (purchases?.Any(p => p.ProductId == productId) == true)
            {
                SetAdsRemovedState(true, "Ads are already removed on this account.");
                return;
            }

            // Make the purchase
            var purchase = await billing.PurchaseAsync(productId, ItemType.InAppPurchase);
            if (purchase == null)
            {
                StatusLabel.Text = "Purchase failed.";
                return;
            }

            SetAdsRemovedState(true, "Purchase successful! Ads have been removed.");
        }
        catch (Exception ex)
        {
            StatusLabel.Text = $"Purchase error: {ex.Message}";
        }
        finally
        {
            // Disconnect from the billing service
            await CrossInAppBilling.Current.DisconnectAsync();
        }
    }

    public async Task RestorePurchaseAsync(string productId)
    {
        try
        {
            var billing = CrossInAppBilling.Current;
            var connected = await billing.ConnectAsync();
            if (!connected)
            {
                StatusLabel.Text = "Could not connect to the billing service.";
                return;
            }

            var purchases = await billing.GetPurchasesAsync(ItemType.InAppPurchase);
            var hasPurchase = purchases?.Any(p => p.ProductId == productId) == true;

            if (hasPurchase)
            {
                SetAdsRemovedState(true, "Purchase restored. Ads are removed.");
            }
            else
            {
                Preferences.Set(MonetizationConstants.RemoveAdsPreferenceKey, false);
                StatusLabel.Text = "No previous remove-ads purchase was found.";
                UpdatePurchaseUi(false);
            }
        }
        catch (Exception ex)
        {
            StatusLabel.Text = $"Restore error: {ex.Message}";
        }
        finally
        {
            await CrossInAppBilling.Current.DisconnectAsync();
        }
    }

    private void SetAdsRemovedState(bool isRemoved, string statusMessage)
    {
        Preferences.Set(MonetizationConstants.RemoveAdsPreferenceKey, isRemoved);
        StatusLabel.Text = statusMessage;
        UpdatePurchaseUi(isRemoved);
    }

    private void UpdatePurchaseUi(bool adsRemoved)
    {
        PurchaseButton.IsEnabled = !adsRemoved;
        RestoreButton.IsEnabled = !adsRemoved;

        if (adsRemoved)
        {
            PurchaseButton.Text = "Ads removed";
        }
        else
        {
            PurchaseButton.Text = "Remove ads";
        }
    }
}
