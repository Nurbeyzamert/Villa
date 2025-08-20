using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using System.ComponentModel.DataAnnotations;
using Villa.BusinessLayer.Abstract;
using Villa.BusinessLayer.Validators;
using Villa.Dto.Dtos.QuestionDtos;
using Villa.EntityLayer.Entities;

namespace Villa.WebUI.Controllers
{
    public class QuestionController : Controller
    {
        private readonly IQuestService _questService;
        private readonly IMapper _mapper;

        public QuestionController(IQuestService questService, IMapper mapper)
        {
            _questService = questService;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var values= await _questService.TGetListAsync();
            var quest=_mapper.Map<List<ResultQuestionDto>>(values);
            return View(quest);
        }

        public async Task<IActionResult> DeleteQuestion(ObjectId id)
        {
            await _questService.TDeleteAsync(id);
            return RedirectToAction("Index");
        }

        public IActionResult CreateQuestion()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateQuestion(CreateQuestionDto createQuestionDto)
        {
            ModelState.Clear();
            var quest = _mapper.Map<Quest>(createQuestionDto);
            var validator = new QuestionValidator();
            var result=validator.Validate(quest);
            if (!result.IsValid)
            {
                result.Errors.ForEach(x =>
                {
                    ModelState.AddModelError(x.PropertyName , x.ErrorMessage);
                });
                return View();
            }
            await _questService.TCreateAsync(quest);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> UpdateQuestion(ObjectId id)
        {
            var value= await _questService.TGetByIdAsync(id);
            var quest=_mapper.Map<UpdateQuestionDto>(value);
            return View(quest);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateQuestion(UpdateQuestionDto updateQuestionDto)
        {
            var quest=_mapper.Map<Quest>(updateQuestionDto);
            await _questService.TUpdateAsync(quest);
            return RedirectToAction("Index");
        }
    }
}
