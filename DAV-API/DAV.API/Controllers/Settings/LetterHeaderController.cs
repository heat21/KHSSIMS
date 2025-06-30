using Microsoft.AspNetCore.Mvc;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Domain.Common.Pagination;
using DAV.Application.Dtos.Settings;
using DAV.Application.Services.Settings;
using DAV.Domain.Models.Settings;

namespace DAV.API.Controllers.Settings
{
	[Route("api/Letter-Header")]
	[ApiController]
	public class LetterHeaderController : BaseController
	{
		private readonly ILetterHeaderService _LetterHeaderService;

		public LetterHeaderController(ILetterHeaderService LetterHeaderService)
		{
			//SetUserClaims();
			_LetterHeaderService = LetterHeaderService;
		}



		[HttpGet]
		[ProducesResponseType(typeof(ApiItemResponse<LetterHeaderDto>), 200)]
		public async Task<IActionResult> Get([FromQuery] Pageable pageable)
		{
			var response = await _LetterHeaderService.GetAll(pageable);
			return Ok(response);
		}
		[HttpGet("list")]
		[ProducesResponseType(typeof(List<LetterHeaderDto>), 200)]
		public async Task<IActionResult> GetAll()
		{
			var response = await _LetterHeaderService.GetList();
			return Ok(response);
		}

		[HttpGet("{id}")]
		[ProducesResponseType(typeof(ApiItemResponse<LetterHeaderDto>), 200)]
		public async Task<IActionResult> GetById(int id)
		{
			try
			{
				var firstData = (await _LetterHeaderService.GetList()).FirstOrDefault(d => d.LetterHeaderId == id);

				if (firstData is not null)
				{
					var header = new LetterHeaderDto
					{
						LetterHeaderId = firstData.LetterHeaderId,
						Title = firstData.Title,
						SubTitle = firstData.SubTitle,
						LocalLanguageSubTitle = firstData.LocalLanguageSubTitle,
						LocalLanguageTitle = firstData.LocalLanguageTitle,
						PhysicalAddress = firstData.PhysicalAddress,
						ZipCode = firstData.ZipCode,
						Fax = firstData.Fax,
						PhoneNumber = firstData.PhoneNumber,
						EmailAddress = firstData.EmailAddress,
						WebsiteUrl = firstData.WebsiteUrl,
						Logo = firstData.Logo,
						ManagerSignature = firstData.ManagerSignature,
					};

					return Ok(header);
				}
				else
				{ return BadRequest(); }
			}
			catch (Exception ex)
			{

				throw new Exception(ex.Message);
			}
		}
		[HttpGet("default")]
		[ProducesResponseType(typeof(ApiItemResponse<LetterHeaderDto>), 200)]
		public async Task<IActionResult> GetDefault()
		{
			try
			{
				var firstData = (await _LetterHeaderService.GetList()).FirstOrDefault();

				if (firstData is not null)
				{
					var header = new LetterHeaderDto
					{
						LetterHeaderId = firstData.LetterHeaderId,
						Title = firstData.Title,
						SubTitle = firstData.SubTitle,
						LocalLanguageSubTitle = firstData.LocalLanguageSubTitle,
						LocalLanguageTitle = firstData.LocalLanguageTitle,
						PhysicalAddress = firstData.PhysicalAddress,
						ZipCode = firstData.ZipCode,
						Fax = firstData.Fax,
						PhoneNumber = firstData.PhoneNumber,
						EmailAddress = firstData.EmailAddress,
						WebsiteUrl = firstData.WebsiteUrl,
						Logo = firstData.Logo,
						ManagerSignature = firstData.ManagerSignature,
						
					};

					return Ok(header);
				}
				else
				{ return BadRequest(); }
			}
			catch (Exception ex)
			{

				throw new Exception(ex.Message);
			}
		}




		[HttpPost]
		[ProducesResponseType(typeof(ResultMessageDto), 201)]
		[ProducesResponseType(typeof(LetterHeaderDto), 200)]
		public async Task<IActionResult> Post([FromBody] LetterHeaderDto dto)
		{
			if (!ModelState.IsValid)
			{
				return BadRequest(ModelState);
			}
			try
			{
				var response = await _LetterHeaderService.Create(dto);
				return CreatedAtRoute("", new { id = response.Id }, response);
			}
			catch (Exception ex)
			{
				throw new Exception(ex.Message);
			}
		}


		[HttpPut]
		[ProducesResponseType(typeof(ResultMessageDto), 201)]
		[ProducesResponseType(typeof(LetterHeaderDto), 200)]
		//public async Task<IActionResult> Put([FromBody] LetterHeaderDto dto)
		public async Task<IActionResult> Put([FromForm] LetterHeaderDto dto)
		{
			if (!ModelState.IsValid)
			{
				return BadRequest(ModelState);
			}
			try
			{
				var rootPath = Directory.GetCurrentDirectory();
				var logoUploadsFolder = Path.Combine(rootPath, "uploads", "logo");
				var signatureUploadsFolder = Path.Combine(rootPath, "uploads", "signature");

				if (!Directory.Exists(logoUploadsFolder))
				{
					Directory.CreateDirectory(logoUploadsFolder);
				}
				if (!Directory.Exists(signatureUploadsFolder))
				{
					Directory.CreateDirectory(signatureUploadsFolder);
				}

				if (dto.LogoFile is not null)
				{
					var filePath = Path.Combine(logoUploadsFolder, dto.LogoFile.FileName);

					using (var stream = new FileStream(filePath, FileMode.Create))
					{
						await dto.LogoFile.CopyToAsync(stream);
					}

					dto.Logo = dto.LogoFile.FileName;
				}
				if (dto.ManagerSignatureFile is not null)
				{
					var filePath = Path.Combine(signatureUploadsFolder, dto.ManagerSignatureFile.FileName);

					using (var stream = new FileStream(filePath, FileMode.Create))
					{
						await dto.ManagerSignatureFile.CopyToAsync(stream);
					}

					dto.ManagerSignature = dto.ManagerSignatureFile.FileName;
				}
				var response = await _LetterHeaderService.Edit(dto);
				return CreatedAtRoute("", new { id = response.Id }, response);
			}
			catch (Exception ex)
			{
				throw new Exception(ex.Message);
			}
		}

		[HttpDelete]
		[ProducesResponseType(typeof(ResultMessageDto), 201)]
		public async Task<IActionResult> Delete(int id)
		{
			try
			{
				var response = await _LetterHeaderService.Delete(id);
				return Ok(response);
			}
			catch (Exception ex)
			{
				throw new Exception(ex.Message);
			}

		}
	}
}
