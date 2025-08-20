using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using Villa.BusinessLayer.Abstract;
using Villa.Dto.Dtos.VideoDtos;
using Villa.EntityLayer.Entities;

namespace Villa.WebUI.Controllers
{
    public class VideoController : Controller
    {
        private readonly IVideoService _videoService;
        private readonly IMapper _mapper;
        public VideoController(IVideoService videoService, IMapper mapper)
        {
            _videoService = videoService;
            _mapper = mapper;
        }

        public async Task<IActionResult> Index()
        {
            var values=await _videoService.TGetListAsync();
            var video=_mapper.Map<List<ResultVideoDto>>(values);
            return View(video);
        }

        public async Task<IActionResult> DeleteVideo(ObjectId id)
        {
            await _videoService.TDeleteAsync(id);
            return RedirectToAction("Index");
        }

        public IActionResult CreateVideo()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> CreateVideo(CreateVideoDto createVideoDto)
        {
            var video=_mapper.Map<Video>(createVideoDto);
            await _videoService.TCreateAsync(video);
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> UpdateVideo(ObjectId id)
        {
            var value= await _videoService.TGetByIdAsync(id);
            var video= _mapper.Map<UpdateVideoDto>(value);
            return View(video);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateVideo(UpdateVideoDto updateVideoDto)
        {
            var video=_mapper.Map<Video>(updateVideoDto);
            await _videoService.TUpdateAsync(video);
            return RedirectToAction("Index");
        }
    }
}
