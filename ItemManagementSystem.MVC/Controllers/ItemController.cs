using ItemManagementSystem.Service.Dto;
using ItemManagementSystem.Service.Interface;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace ItemManagementSystem.MVC.Controllers
{
    public class ItemController : Controller
    {
        private readonly IApiClientService _apiClientService;   

        public ItemController(IApiClientService apiClientService)
        {
            _apiClientService = apiClientService;
        }

        public async Task<ActionResult> Index()
        {
            var items = await _apiClientService.GetItemsAsync();
            return View(items);
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(ItemDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            await _apiClientService.AddItemAsync(model);
            return RedirectToAction("Index");
        }

        public async Task<ActionResult> Edit(int id)
        {
            var item = await _apiClientService.GetItemByIdAsync(id);
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<JsonResult> Add(ItemDto model)
        {
            if (!ModelState.IsValid)
                return Json(new { error = "Invalid input" });
            
            if(double.IsNaN(model.Amount))
                return Json(new { error = "Amount should be a number" });

            if (model.Amount < 0)
                return Json(new { error = "Amount should be greater than zero" });

            await  _apiClientService.AddItemAsync(model);
            return Json(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(ItemDto model)
        {
            if (!ModelState.IsValid)
                return View(model);

            await _apiClientService.UpdateItemAsync(model);
            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Delete(int id)
        {
            await _apiClientService.DeleteItemAsync(id);
            return RedirectToAction("Index");
        }

        public async Task<ActionResult> ItemListPartial()
        {
            var items = await _apiClientService.GetItemsAsync(); 
            return PartialView("_ItemList", items);
        }
    }
}