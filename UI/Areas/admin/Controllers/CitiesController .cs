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
    public class CitiesController : Controller
    {
        private readonly ICountry _ICountry;
        private readonly ICity _ICity;
        public CitiesController(ICity ICity, ICountry iCountry)
        {
            _ICountry = iCountry;
            _ICity = ICity;
        }

        public async Task<IActionResult> Index()
        {
            var data = await _ICity.GetAllCititesAsync();
            return View(data);
        }

        public async Task<IActionResult> Edit(Guid? id)
        {
            TempData["MessageType"] = null;
            var countries = await _ICountry.GetAllAsync();
            ViewBag.Countries = countries;

            if (id == null)
                return View(new BL.Dtos.CityDto());

            var data = await _ICity.GetByIdAsync(id.Value);

            if (data == null)
                return NotFound();

            return View(data);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(CityDto data)
        {
            TempData["MessageType"] = null;

            if (!ModelState.IsValid)
                return View("Edit", data);

            try
            {
                Guid userId = Guid.Empty; // استبدله بالمستخدم الحالي

                if (data.Id == Guid.Empty)
                    await _ICity.AddAsync(data);
                else
                    await _ICity.UpdateAsync(data);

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

                await _ICity.ChangeStatusAsync(id,  0);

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