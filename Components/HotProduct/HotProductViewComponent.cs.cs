using Microsoft.AspNetCore.Mvc;

public class HotProductViewComponent : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        var hotProducts = new List<string>
        {
            "Nồi cơm điện HOT 1",
            "Nồi cơm điện HOT 2",
            "Nồi cơm điện HOT 3"
        };
        return View(hotProducts);
    }
}
