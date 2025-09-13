using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace task3._2_softdep.Pages
{
    public class IndexModel : PageModel
    {
        [BindProperty] public decimal Num1 { get; set; }
        [BindProperty] public decimal Num2 { get; set; }

        public decimal Result { get; set; }
        public bool HasResult { get; set; }

        public void OnGet() { }

        // Called when the Add button is pressed
        public void OnPostAdd()
        {
            Result = Num1 + Num2;
            HasResult = true;
        }

        // Called when the Subtract button is pressed
        public void OnPostSubtract()
        {
            Result = Num1 - Num2;
            HasResult = true;
        }
    }
}
