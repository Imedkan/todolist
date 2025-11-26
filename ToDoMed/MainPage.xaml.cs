using System;
using System.Linq;
using CetTodoApp.Data;

namespace CetTodoApp;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();

        DueDate.Date = DateTime.Today;
        DueDate.MinimumDate = DateTime.Today;

        FakeDb.AddToDo("Test1", DateTime.Now.AddDays(-1));
        FakeDb.AddToDo("Test2", DateTime.Now.AddDays(1));
        FakeDb.AddToDo("Test3", DateTime.Now);

        RefreshListView();
    }

    private async void AddButton_OnClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(Title.Text))
        {
            await DisplayAlert("Error", "Title cannot be empty.", "OK");
            return;
        }

        if (DueDate.Date < DateTime.Today)
        {
            await DisplayAlert("Error", "Due date cannot be in the past.", "OK");
            return;
        }

        FakeDb.AddToDo(Title.Text, DueDate.Date);
        Title.Text = string.Empty;
        DueDate.Date = DateTime.Today;

        RefreshListView();
    }

    private void RefreshListView()
    {
        TasksListView.ItemsSource = null;
        TasksListView.ItemsSource = FakeDb.Data
            .Where(x => !x.IsComplete ||
                        (x.IsComplete && x.DueDate > DateTime.Now.AddDays(-1)))
            .ToList();
    }

    private void TasksListView_OnItemSelected(object sender, SelectedItemChangedEventArgs e)
    {
        if (e.SelectedItem is not TodoItem item)
            return;

        FakeDb.ChageCompletionStatus(item);
        RefreshListView();
        TasksListView.SelectedItem = null;
    }
}
