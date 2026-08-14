using BL.Contracts;
using BL.Dtos;
using Domains;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UI.Helpers;
using static System.Runtime.InteropServices.JavaScript.JSType;
namespace UI.Areas.admin.Controllers
{
    [Area("admin")]
    public class ShippingTypesController : Controller
    {
        private readonly IShippingType _shippingTypeService;
        public ShippingTypesController(IShippingType shippingTypeService)
        {
            _shippingTypeService = shippingTypeService;
        }

        public async Task<IActionResult> Index()
        {
            var data = await _shippingTypeService.GetAllAsync();
            return View(data);
        }

        public async Task<IActionResult> Edit(Guid? id)
        {
            TempData["MessageType"] = null;

            if (id == null)
                return View(new ShippingTypeDto());

            var data = await _shippingTypeService.GetByIdAsync(id.Value);

            if (data == null)
                return NotFound();

            return View(data);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(ShippingTypeDto data)
        {
            TempData["MessageType"] = null;

            if (!ModelState.IsValid)
                return View("Edit", data);

            try
            {
                Guid userId = Guid.Empty; // استبدله بالمستخدم الحالي

                if (data.Id == Guid.Empty)
                    await _shippingTypeService.AddAsync(data, userId);
                else
                    await _shippingTypeService.UpdateAsync(data, userId);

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

                await _shippingTypeService.ChangeStatusAsync(id, userId, 0);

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