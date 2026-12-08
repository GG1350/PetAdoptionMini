using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PetAdoptionMini.Data.Enums;
using PetAdoptionMini.Services.DTOs.Pets;
using PetAdoptionMini.Services.Interfaces;
using PetAdoptionMini.Web.ViewModels.Pets;

namespace PetAdoptionMini.Web.Controllers
{
    public class PetsController : Controller
    {
        private readonly IPetServices _petServices;
        private readonly IPetSpeciesServices _petSpeciesServices;
        private readonly IShelterServices _shelterServices;
        private readonly IMapper _mapper;

        public PetsController(IPetServices petServices,IPetSpeciesServices petSpeciesServices,IShelterServices shelterServices, IMapper mapper)
        {
            _petServices = petServices;
            _petSpeciesServices = petSpeciesServices;
            _shelterServices = shelterServices;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index(string? name,PetStatus? status,Guid? speciesId,Guid? shelterId)
        {
            var viewModel = new PetIndexViewModel
            {
                Pets = await _petServices.SearchAsync(
                    name,
                    status,
                    speciesId,
                    shelterId),

                Species = await _petSpeciesServices.GetAllAsync(),

                Shelters = await _shelterServices.GetAllAsync(),

                SearchName = name,
                SelectedStatus = status,
                SelectedSpeciesId = speciesId,
                SelectedShelterId = shelterId
            };

            return View(viewModel);
        }


        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var viewModel = new PetCreateViewModel();

            await PopulateCreateListsAsync(viewModel);

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PetCreateViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                await PopulateCreateListsAsync(viewModel);
                return View(viewModel);
            }

            var petDto = _mapper.Map<PetCreateDto>(viewModel);

            await _petServices.CreateAsync(petDto);

            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateCreateListsAsync(PetCreateViewModel viewModel)
        {
            var species = await _petSpeciesServices.GetAllAsync();
            var shelters = await _shelterServices.GetAllAsync();

            viewModel.Species = species.Select(s => new SelectListItem
            {
                Value = s.PetSpeciesId.ToString(),
                Text = s.Name
            });

            viewModel.Shelters = shelters.Select(s => new SelectListItem
            {
                Value = s.ShelterId.ToString(),
                Text = s.Name
            });
        }

        [HttpGet]
        public async Task<IActionResult> Details(Guid id)
        {
            var pet = await _petServices.GetByIdAsync(id);

            if (pet == null)
            {
                return NotFound();
            }

            var viewModel = _mapper.Map<PetDetailsViewModel>(pet);

            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            var pet = await _petServices.GetByIdAsync(id);

            if (pet == null)
            {
                return NotFound();
            }

            var viewModel = _mapper.Map<PetEditViewModel>(pet);

            await PopulateEditListsAsync(viewModel);

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(PetEditViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                await PopulateEditListsAsync(viewModel);
                return View(viewModel);
            }

            var dto = _mapper.Map<PetUpdateDto>(viewModel);

            await _petServices.UpdateAsync(dto);

            return RedirectToAction(nameof(Index));
        }

        private async Task PopulateEditListsAsync(PetEditViewModel viewModel)
        {
            var species = await _petSpeciesServices.GetAllAsync();
            var shelters = await _shelterServices.GetAllAsync();

            viewModel.Species = species.Select(s => new SelectListItem
            {
                Value = s.PetSpeciesId.ToString(),
                Text = s.Name
            });

            viewModel.Shelters = shelters.Select(s => new SelectListItem
            {
                Value = s.ShelterId.ToString(),
                Text = s.Name
            });
        }

        [HttpGet]
        public async Task<IActionResult> Delete(Guid id)
        {
            var pet = await _petServices.GetByIdAsync(id);

            if (pet == null)
            {
                return NotFound();
            }

            var viewModel = _mapper.Map<PetDetailsViewModel>(pet);

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(Guid petId)
        {
            await _petServices.DeleteAsync(petId);

            return RedirectToAction(nameof(Index));
        }
    }
}
