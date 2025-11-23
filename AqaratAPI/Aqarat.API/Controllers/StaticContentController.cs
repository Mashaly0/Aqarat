using Aqarat.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Aqarat.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StaticContentController : ControllerBase
    {
        private readonly IStaticContentService _staticContentService;

        public StaticContentController(IStaticContentService staticContentService)
        {
            _staticContentService = staticContentService;
        }

        [HttpGet("{key}")]
        public async Task<IActionResult> GetPolicy(
        string key,
        [FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var result = await _staticContentService.GetPolicyAsync(key, language);
            return Ok(result);
        }


        [HttpGet("terms")]
        public async Task<IActionResult> GetTerms([FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var result = await _staticContentService.GetTermsAndConditionsAsync(language);
            return Ok(result);
        }

        [HttpGet("return-policy")]
        public async Task<IActionResult> GetReturnPolicy([FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var result = await _staticContentService.GetReturnPolicyAsync(language);
            return Ok(result);
        }

        [HttpGet("privacy-policy")]
        public async Task<IActionResult> GetPrivacyPolicyAsync([FromHeader(Name = "Accept-Language")] string language = "en")
        {
            var result = await _staticContentService.GetPrivacyPolicyAsync(language);
            return Ok(result);
        }
    }

}
