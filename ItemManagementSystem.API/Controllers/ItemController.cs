using ItemManagementSystem.Service.Dto;
using ItemManagementSystem.Service.Interface;
using System.Collections.Generic;
using System.Web.Http;

namespace ItemManagementSystem.API.Controllers
{
    [RoutePrefix("api/item")]
    public class ItemController : ApiController
    {
        //private readonly IItemService _itemService;
        private readonly IItemSqlService _itemService;

        public ItemController(IItemSqlService itemService)
        {
            _itemService = itemService;
        }

        [HttpGet, Route("")]
        public IEnumerable<ItemDto> GetAll() => _itemService.GetAll();

        [HttpGet, Route("{id:int}")]
        public IHttpActionResult GetById(int id)
        {
            var item = _itemService.GetById(id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        [HttpPost, Route("")]
        public IHttpActionResult Create(ItemDto itemDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _itemService.Add(itemDto);
            return Ok(itemDto);
        }

        [HttpPut, Route("{id:int}")]
        public IHttpActionResult Update(int id, ItemDto itemDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = _itemService.Update(id, itemDto);
            if (!result)
                return NotFound();

            return Ok(itemDto);
        }

        [HttpDelete, Route("{id:int}")]
        public IHttpActionResult Delete(int id)
        {
            var result = _itemService.Delete(id);
            if (!result)
                return NotFound();

            return Ok();
        }
    }
}

