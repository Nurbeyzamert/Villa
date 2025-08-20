using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Villa.BusinessLayer.Abstract;
using Villa.Dto.Dtos.QuestionDtos;

namespace Villa.WebUI.ViewComponents.Default_Index
{
    public class _DefaultQuestion:ViewComponent
    {
        private readonly IQuestService _questService;
        private readonly IMapper _mapper;

        public _DefaultQuestion(IQuestService questService, IMapper mapper)
        {
            _questService = questService;
            _mapper = mapper;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var values=await _questService.TGetListAsync();
            var questList=_mapper.Map<List<ResultQuestionDto>>(values);
            return View(questList);
        }
    }
}
