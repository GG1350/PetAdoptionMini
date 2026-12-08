using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using PetAdoptionMini.Services;
using PetAdoptionMini.Services.DTOs.Shelters;
using PetAdoptionMini.Services.Interfaces;
using PetAdoptionMini.Web.ViewModels.Shelters;

namespace PetAdoptionMini.Web.Controllers
{
    public class SheltersController : Controller
    {

        private readonly IShelterServices _shelterServices;
        private readonly IMapper _mapper;
        private readonly IPetServices _petServices;

        public SheltersController(
            IShelterServices shelterServices,
            IMapper mapper,
            IPetServices petServices)
        {
            _shelterServices = shelterServices;
            _mapper = mapper;
            _petServices = petServices;
        }

        public async Task<IActionResult> Index()
        {
            var viewModel = new ShelterIndexViewModel
            {
                Shelters = await _shelterServices.GetAllAsync()
            };

            return View(viewModel);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new ShelterCreateViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ShelterCreateViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(viewModel);
            }

            var shelterDto = _mapper.Map<ShelterCreateDto>(viewModel);

            await _shelterServices.CreateAsync(shelterDto);

            return RedirectToAction(nameof(Index));
        }


        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            var shelter = await _shelterServices.GetByIdAsync(id);

            if (shelter == null)
            {
                return NotFound();
            }

            var viewModel = _mapper.Map<ShelterEditViewModel>(shelter);

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(ShelterEditViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(viewModel);
            }

            var shelterDto = _mapper.Map<ShelterUpdateDto>(viewModel);

            await _shelterServices.UpdateAsync(shelterDto);

            return RedirectToAction(nameof(Index));
        }


        [HttpGet]
        public async Task<IActionResult> Details(Guid id)
        {
            var shelter = await _shelterServices.GetByIdAsync(id);

            if (shelter == null)
            {
                return NotFound();
            }

            var pets = await _petServices.GetByShelterIdAsync(id);

            var viewModel = _mapper.Map<ShelterDetailsViewModel>(shelter);

            viewModel.Pets = pets;

            return View(viewModel);
        }


        [HttpGet]
        public async Task<IActionResult> Delete(Guid id)
        {
            var shelter = await _shelterServices.GetByIdAsync(id);

            if (shelter == null)
            {
                return NotFound();
            }

            var viewModel = _mapper.Map<ShelterDetailsViewModel>(shelter);

            return View(viewModel);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            try
            {
                await _shelterServices.DeleteAsync(id);
                TempData["SuccessMessage"] = "Приютът беше изтрит успешно.";
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
