using HCAMiniEHR.Data;
using HCAMiniEHR.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace HCAMiniEHR.Pages.Patients
{
    public class DeleteModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public DeleteModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Patient Patient { get; set; } = new Patient();

        // SHOW CONFIRMATION PAGE
        public async Task<IActionResult> OnGetAsync(int id)
        {
            Patient = await _context.Patients.FindAsync(id);

            if (Patient == null)
                return NotFound();

            return Page();
        }

        // HANDLE DELETE
        public async Task<IActionResult> OnPostAsync(int id)
        {
            try
            {
                var patient = await _context.Patients.FindAsync(id);

                if (patient == null)
                {
                    TempData["ErrorMessage"] = "Patient not found.";
                    return RedirectToPage("/Patients/Index");
                }

                _context.Patients.Remove(patient);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Patient deleted successfully.";
            }
            catch (DbUpdateException)
            {
                // 🔥 Trigger blocked delete
                TempData["ErrorMessage"] =
                    "Cannot delete patient because appointments or lab orders exist.";
            }

            return RedirectToPage("/Patients/Index");
        }
    }
}
