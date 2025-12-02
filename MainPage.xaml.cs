using CetTodoApp.Data;

namespace CetTodoApp;

public partial class MainPage : ContentPage
{
    private readonly ToDoDB _db = new ToDoDB();

    public MainPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await RefreshListViewAsync();
    }

    private async void AddButton_OnClicked(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(Title.Text))
        {
            await DisplayAlert("Missing title", "Please enter a title for your task.", "OK");
            return;
        }

        if (DueDate.Date < DateTime.Today)
        {
            await DisplayAlert("Invalid due date", "Due date cannot be earlier than today.", "OK");
            return;
        }

        await _db.CreateAsync(Title.Text!, DueDate.Date);

        Title.Text = string.Empty;
        DueDate.Date = DateTime.Today;

        await RefreshListViewAsync();
    }

    private async Task RefreshListViewAsync()
    {
        TasksListView.ItemsSource = null;

        var items = await _db.GetRecentlyCompletedOrNotCompletedAsync();
        TasksListView.ItemsSource = items;

    }

    private async void TasksListView_OnItemSelected(object? sender, SelectedItemChangedEventArgs e)
    {
        if (e.SelectedItem is not TodoItem item)
            return;

        await _db.TogleCompletionStatusAync(item);

        TasksListView.SelectedItem = null;

        await RefreshListViewAsync();
    }
    private async void DeleteMenuItem_OnClicked(object sender, EventArgs e)
    {
        if (sender is MenuItem menuItem && menuItem.CommandParameter is TodoItem item)
        {
            await _db.DeleteAsync(item);
            await RefreshListViewAsync();
        }
    }

}
