using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace WebSandwichUI.Pages
{
    public class CreateModel : PageModel
    {
        private SandwichService _service;

        [BindProperty]
        public string Name { get; set; }

        [BindProperty]
        public double Price { get; set; }

        public CreateModel(SandwichService service)
        {
            _service = service;
        }

        // Replace this line:
        //public Task<SandwichModel> Sandwich {  get; set; }
        // with:
        public SandwichModel Sandwich { get; set; }
        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync(SandwichModel sandwich) 
        {
            if(!ModelState.IsValid)
            {
                return Page();
            }
            // Replace this line in OnPostAsync:
            // Sandwich = await _service.AddSandwich(sandwich);
            // with:
            Sandwich = await _service.AddSandwich(sandwich);
            return RedirectToPage("SwList");
        }

    }
}
