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
    [Authorize]
    public class ShippingTypesController : Controller
    {
        private readonly IShippingType _shippingTypeService;
        public ShippingTypesController(IShippingType shippingTypeService)
        {
            _shippingTypeService = shippingTypeService;
        }


        [HttpGet]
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
                

                if (data.Id == Guid.Empty)
                    await _shippingTypeService.AddAsync(data);
                else
                    await _shippingTypeService.UpdateAsync(data);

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
          
                await _shippingTypeService.ChangeStatusAsync(id, 0);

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