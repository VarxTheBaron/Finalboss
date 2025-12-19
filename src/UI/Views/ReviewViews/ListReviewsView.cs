using UI.Interfaces;

namespace UI.Views.ReviewViews;

public abstract class ListReviewsView : ISubMenu
{
    public string MenuName { get; set; }

    private string _header;

    public ListReviewsView(string menuName, string header)
    {
        MenuName = menuName;
        _header = header;
    }

    public void Run()
    {
        Console.Clear();

        string reviewInfo = GetReviewInfo();

        Console.WriteLine(_header);
        Console.WriteLine(reviewInfo);
        Console.WriteLine(_header);
        Console.WriteLine();

        UserInput.WaitUntilKeyPress();
    }

    protected virtual string GetReviewInfo()
    {
        return "";
    }
}