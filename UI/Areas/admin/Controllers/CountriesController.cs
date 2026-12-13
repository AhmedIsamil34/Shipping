using BL.Contracts;
using BL.Dtos;
using Domins;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UI.Helpers;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace UI.Areas.admin.Controllers
{
    [Area("admin")]
    public class CountriesController : Controller
    {
        private readonly ICountry _ICountry;
        public CountriesController(ICountry Country)
        {
            _ICountry = Country;
        }

        public async Task<IActionResult> Index()
        {
            var data = await _ICountry.GetAllAsync();
            return View(data);
        }

        public async Task<IActionResult> Edit(Guid? id)
        {
            TempData["MessageType"] = null;

            if (id == null)
                return View(new CountryDto());

            var data = await _ICountry.GetByIdAsync(id.Value);

            if (data == null)
                return NotFound();

            return View(data);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(CountryDto data)
        {
            TempData["MessageType"] = null;

            if (!ModelState.IsValid)
                return View("Edit", data);

            try
            {
                Guid userId = Guid.Empty; // استبدله بالمستخدم الحالي

                if (data.Id == Guid.Empty)
                    await _ICountry.AddAsync(data);
                else
                    await _ICountry.UpdateAsync(data);

                TempData["MessageType"] = MessageTypes.SaveSucess;
            }
            catch
            {
                TempData["MessageType"] = MessageTypes.SaveFailed;
            }

            return RedirectToAction(nameof(Index));
        }

       // [HttpPost]
      //  [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(Guid id)
        {
            TempData["MessageType"] = null;

            try
            {
                Guid userId = Guid.Empty;

                await _ICountry.ChangeStatusAsync(id, 0);

                TempData["MessageType"] = MessageTypes.DeleteSuccess;
            }
            catch
            {
                TempData["MessageType"] = MessageTypes.DeleteFailed;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}