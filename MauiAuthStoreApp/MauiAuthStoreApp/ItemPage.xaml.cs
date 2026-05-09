using System.Collections.ObjectModel;
using MauiAuthStoreApp.DataAccess;
using MauiAuthStoreApp.Models;

namespace MauiAuthStoreApp;

public partial class ItemPage : ContentPage
{
    ItemData itemData;
    public ObservableCollection<Item> Items { get; set; } = new();
    public ItemPage()
	{
		InitializeComponent();
        itemData = new ItemData();
        BindingContext = this;
        UpdateItemList();
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtItemId.Text))
        {
            await DisplayAlert("Error", "Item ID cannot be empty", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(txtItemName.Text))
        {
            await DisplayAlert("Error", "Item Name cannot be empty", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(txtItemDesc.Text))
        {
            await DisplayAlert("Error", "Item Description cannot be empty", "OK");
            return;
        }

        var item = new Item
        {
            ItemId = txtItemId.Text,
            Name = txtItemName.Text,
            Desc = txtItemDesc.Text
        };

        await itemData.SaveItemAsync(item);
        UpdateItemList();
    }

    private async void UpdateItemList()
    {
        var items = await itemData.GetItemsAsync();
        Items.Clear();
        foreach (var item in items)
        {
            Items.Add(item);
        }
    }
}