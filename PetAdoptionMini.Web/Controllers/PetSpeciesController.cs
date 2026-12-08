using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using PetAdoptionMini.Services.DTOs.Species;
using PetAdoptionMini.Services.Interfaces;
using PetAdoptionMini.Web.ViewModels.PetSpecies;

namespace PetAdoptionMini.Web.Controllers
{
    public class PetSpeciesController : Controller
    {
        private readonly IPetSpeciesServices _petSpeciesServices;
        private readonly IMapper _mapper;

        public PetSpeciesController(IPetSpeciesServices petSpeciesServices, IMapper mapper)
        {
            _petSpeciesServices = petSpeciesServices;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var viewModel = new PetSpeciesIndexViewModel
            {
                Species = await _petSpeciesServices.GetAllAsync()
            };

            return View(viewModel);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new PetSpeciesCreateViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PetSpeciesCreateViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(viewModel);
            }

            var speciesDto = _mapper.Map<PetSpeciesCreateDto>(viewModel);

            try
            {
                await _petSpeciesServices.CreateAsync(speciesDto);
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(nameof(viewModel.Name), ex.Message);
                return View(viewModel);
            }
        }

            [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            var species = await _petSpeciesServices.GetByIdAsync(id);

            if (species == null)
            {
                return NotFound();
            }

            var viewModel = _mapper.Map<PetSpeciesEditViewModel>(species);

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(PetSpeciesEditViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var dto = _mapper.Map<PetSpeciesUpdateDto>(model);

            try
            {
                await _petSpeciesServices.UpdateAsync(dto);
                return RedirectToAction(nameof(Index));
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError(nameof(model.Name), ex.Message);
                return View(model);
            }
        }


            [HttpGet]
        public async Task<IActionResult> Delete(Guid id)
        {
            var species = await _petSpeciesServices.GetByIdAsync(id);

            if (species == null)
            {
                return NotFound();
            }

            var viewModel = _mapper.Map<PetSpeciesDeleteViewModel>(species);

            return View(viewModel);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid id)
        {
            try
            {
                await _petSpeciesServices.DeleteAsync(id);
                TempData["SuccessMessage"] = "Породата беше изтрита успешно.";
            }
            catch (InvalidOperationException ex)
            {
                TempData["ErrorMessage"] = ex.Message;
            }

            return RedirectToAction(nameof(Index));
        }

    }
}
