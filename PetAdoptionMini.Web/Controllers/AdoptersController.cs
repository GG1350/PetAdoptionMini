using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using PetAdoptionMini.Services.DTOs.Adopters;
using PetAdoptionMini.Services.Interfaces;
using PetAdoptionMini.Web.ViewModels.Adopters;

namespace PetAdoptionMini.Web.Controllers
{
    public class AdoptersController : Controller
    {
        private readonly IAdopterServices _adopterServices;
        private readonly IMapper _mapper;

        public AdoptersController(
            IAdopterServices adopterServices,
            IMapper mapper)
        {
            _adopterServices = adopterServices;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var adopters = await _adopterServices.GetAllAsync();

            var viewModel = new AdopterIndexViewModel
            {
                Adopters = adopters
            };

            return View(viewModel);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new AdopterCreateViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AdopterCreateViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(viewModel);
            }

            var dto = _mapper.Map<AdopterCreateDto>(viewModel);

            try
            {
                await _adopterServices.CreateAsync(dto);
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(nameof(viewModel.Email), ex.Message);
                return View(viewModel);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            var adopter = await _adopterServices.GetByIdAsync(id);

            if (adopter == null)
            {
                return NotFound();
            }

            var viewModel = _mapper.Map<AdopterEditViewModel>(adopter);

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(AdopterEditViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(viewModel);
            }

            var dto = _mapper.Map<AdopterUpdateDto>(viewModel);

            try
            {
                await _adopterServices.UpdateAsync(dto);
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(nameof(viewModel.Email), ex.Message);
                return View(viewModel);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Delete(Guid id)
        {
            var adopter = await _adopterServices.GetByIdAsync(id);

            if (adopter == null)
            {
                return NotFound();
            }

            return View(adopter);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid adopterId)
        {
            try
            {
                await _adopterServices.DeleteAsync(adopterId);

                TempData["SuccessMessage"] = "Осиновителят беше изтрит успешно.";
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}