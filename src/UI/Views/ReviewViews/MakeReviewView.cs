using UI.Interfaces;

namespace UI.Views.ReviewViews;

public class MakeReviewView : ISubMenu
{
    public string MenuName { get; set; }

    public MakeReviewView(string menuName)
    {
        MenuName = menuName;
    }

    public void Run()
    {

    }
}