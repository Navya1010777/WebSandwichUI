using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebSandwichUI.Pages
{
    public class SwListModel : PageModel
    {
        private SandwichService? _service;
        public SwListModel(SandwichService? service)
        {
            _service = service;
        }

        public List<SandwichModel> SwList { get; set; } = new();

        public async Task OnGetAsync()
        {
            SwList = await _service.GetSandwiches();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            await _service.DeleteSandwich(id);
            return RedirectToPage();
        }
        
    }
}
