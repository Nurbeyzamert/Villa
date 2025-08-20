using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Villa.BusinessLayer.Abstract;
using Villa.Dto.Dtos.MessageDtos;

namespace Villa.WebUI.ViewComponents.Default_Index
{
    public class _DefaultMessage:ViewComponent
    {
        

        public IViewComponentResult Invoke()
        {
           
            return View();
        }
    }
}
