
using DAV.API.Controllers.Settings;
using DAV.Application.Common;
using DAV.Application.Common.ApiResponse;
using DAV.Application.Dtos.Auth;
using DAV.Application.Dtos.Settings;
using DAV.Application.Services.AuthServices;
using DAV.Application.Services.Settings;
using DAV.Domain.Common.Pagination;
using DAV.Domain.Models.Auth;
using DAV.Domain.ReadModel;
using Microsoft.AspNetCore.Mvc;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace DAV.API.Controllers.Auth
{
    // [Authorize]
    [Route("api/users")]
    [ApiController]
    public class UserController : BaseController
    {
        private readonly IUserService _userService;
        private readonly IRoleService _roleService;
        private readonly IUserRoleService _userRoleService;
        private readonly ILetterHeaderService _letterHeaderService;

        public UserController(IUserService userService, IRoleService roleService, IUserRoleService userRoleService, ILetterHeaderService letterHeaderService)
        {
            _userService = userService;
            _roleService = roleService;
            _userRoleService = userRoleService;
            _letterHeaderService = letterHeaderService;
            // SetUserClaims();
        }

        [HttpGet]
        [ProducesResponseType(typeof(ApiItemResponse<UserReadModel>), 200)]
        public async Task<IActionResult> Get([FromQuery] Pageable pageable)
        {
            try
            {
                var users = await _userService.GetAll(pageable);
                return Ok(users);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpGet("list")]
        [ProducesResponseType(typeof(ApiItemResponse<UserReadModel>), 200)]
        public async Task<IActionResult> GetRaw()
        {
            try
            {
                var users = await _userService.GetAllRaw();
                return Ok(users);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        [HttpGet("{username}")]
        [ProducesResponseType(typeof(ApiItemResponse<UserReadModel>), 200)]
        public async Task<IActionResult> GetById(string username)
        {
            try
            {
                var response = await _userService.GetByUserName(username);

                return Ok(response);
            }
            catch (Exception ex)
            {

                throw new Exception(ex.Message);
            }
        }

        [HttpPost]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        public async Task<IActionResult> Post([FromBody] UserRegisterDto dto)
        {
            if (!ModelState.IsValid)
            {
                // return BadRequest(ModelState);
                return BadRequest("Invalid data provided.");
            }
            try
            {
                var response = await _userService.Create(dto);
                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
                //throw ;
            }
        }

        //  [HttpPut]
        [HttpPatch]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        public async Task<IActionResult> Put([FromBody] UserEditDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _userService.Edit(dto);
                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        //[HttpDelete]
        //[ProducesResponseType(typeof(ResultMessageDto), 201)]
        //public async Task<IActionResult> Delete(string username)
        //{
        //    try
        //    {
        //        var response = await _userService.Delete(username);
        //        return Ok(response);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception(ex.Message);
        //    }
        //}

        [HttpPut("lock")]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        public async Task<IActionResult> Lock(string username)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _userService.Lock(username);
                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        [HttpPut("unlock")]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        public async Task<IActionResult> Unlock(string username)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _userService.Unlock(username);
                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        [HttpPost("password-change")]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        //public async Task<IActionResult> ChangePassword(string username, string oldPass, string password)
        public async Task<IActionResult> ChangePassword(PasswordChangeDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _userService.ChangePassword(username: dto.UserName, oldPass: dto.CurrentPassword, password: dto.NewPassword);
                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        //[HttpPut("confirmation-pin")]
        //[ProducesResponseType(typeof(ResultMessageDto), 201)]
        //public async Task<IActionResult> ConfirmPinPassword(string username, string telephone, string email)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        return BadRequest(ModelState);
        //    }
        //    try
        //    {
        //        var response = await _userService.ConfirmPinPassword(username, telephone, email);
        //        return CreatedAtRoute("", new { id = response.Id }, response);
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception(ex.Message);
        //    }
        //}
        [HttpPost("password-reset")]
        [ProducesResponseType(typeof(ResultMessageDto), 201)]
        //public async Task<IActionResult> ResetPassword(string username, string newPass)
        public async Task<IActionResult> ResetPassword(PasswordResetDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            try
            {
                var response = await _userService.ResetPassword(dto.UserName, dto.NewPassword);
                return CreatedAtRoute("", new { id = response.Id }, response);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        [HttpGet("report")]
        public async Task<IActionResult> GetReport()
        {
            List<UserReportGroupReadModel> list = new List<UserReportGroupReadModel>();
            var allUsers = await _userService.GetAllRaw();
            //var allRoles = (await _roleService.GetAllRaw())
            //    .GroupBy(r => r.Category)
            //    .ToList();
            //foreach(var roleGroup in allRoles)
            //{
            //    var rolesInGroup = roleGroup.ToList();
            //    var roleIds = rolesInGroup.Select(r => r.RoleId).ToArray();
            //    var userRolessInGroup = (await _userRoleService
            //        .GetAllByRoleId(roleIds))
            //        .GroupBy(ur => ur.UserId);


            //}
            var header = (await _letterHeaderService.GetList()).FirstOrDefault();

            var headerRead = new LetterHeadReadModel
            {
                LocalLanguageTitle = header?.LocalLanguageTitle ?? string.Empty,
                Title = header?.Title ?? string.Empty,
                EmailAddress = header?.EmailAddress ?? string.Empty,
                Fax = header?.Fax ?? string.Empty,
                PhoneNumber = header?.PhoneNumber ?? string.Empty,
                PhysicalAddress = header?.PhysicalAddress ?? string.Empty,
                WebsiteUrl = header?.WebsiteUrl ?? string.Empty,
                ZipCode = header?.ZipCode ?? string.Empty,
            };
            var allUserRoles = (await _userRoleService.GetAll())
                .GroupBy(ur => ur.Role!.Category)
                .ToList()
                .OrderBy(g => g.Key);
            foreach (var userRoleGroup in allUserRoles)
            {
                var record = new UserReportGroupReadModel
                {
                    Category = userRoleGroup.Key
                };
                var userRolesOfCurrentGroup = userRoleGroup
                    .GroupBy(ur => ur.User!.UserId)
                    .ToList();
                foreach (var userIdGroup in userRolesOfCurrentGroup)
                {
                    var user = allUsers.Find(u => u.UserId == userIdGroup.Key);
                    if (user is null)
                    {
                        continue;
                    }
                    var userRecord = new UserReportUserReadModel
                    {
                        UserName = user.UserName,
                        FullName = $"{user.FirstName} {user.MiddleName} {user.LastName}",
                        Email = user.Email,
                        PhoneNumber = user.PhoneNumber,
                        IsLocked = user.IsLocked
                    };
                    var rolesOfCurrentUser = userIdGroup
                        .Select(r => r.Role!.Name);
                    foreach (var role in rolesOfCurrentUser)
                    {
                        var roleRecord = new UserReportUserRoleReadModel
                        {
                            RoleName = role
                        };
                        userRecord.UserRoles.Add(roleRecord);
                    }
                    record.Users.Add(userRecord);
                }
                list.Add(record);
            }

            var document = new UserReportDocument(list.ToArray(), headerRead);

            //var pdfBytes = document.GeneratePdf();
            var pdfStream = new MemoryStream();
            document.GeneratePdf(pdfStream);
            pdfStream.Seek(0, SeekOrigin.Begin);
            return File(pdfStream, "application/pdf", "user-report.pdf");
        }
    }

    // TODO: This needs to moved to its correct place in the architecture;
    public class UserReportDocument : IDocument
    {
        public UserReportGroupReadModel[] RoleGroups { get; }
        public LetterHeadReadModel LetterHeaderModel { get; }
        public UserReportDocument(UserReportGroupReadModel[] roleGroups, LetterHeadReadModel letterHeaderModel)
        {
            RoleGroups = roleGroups;
            LetterHeaderModel = letterHeaderModel;
        }

        public DocumentMetadata GetMetadata() => DocumentMetadata.Default;
        public DocumentSettings GetSettings() => DocumentSettings.Default;

        public void Compose(IDocumentContainer container)
        {
            container
                .Page(page =>
                {
                    page.Margin(50);

                    page.Header().Element(ComposeHeader);
                    page.Content().Element(ComposeContent);

                    page.Footer().AlignCenter().Text(x =>
                    {
                        x.CurrentPageNumber();
                        x.Span(" / ");
                        x.TotalPages();
                    });
                });
        }

        void ComposeHeader(IContainer container)
        {
            var titleStyle = TextStyle.Default.FontSize(12).SemiBold();

            container.Row(row =>
            {
                row.ConstantItem(50).Height(50).Placeholder();
                row.RelativeItem().Column(column =>
                {
                    column.Item().Text($"{LetterHeaderModel.LocalLanguageTitle}").Style(titleStyle).AlignCenter();
                    column.Item().Text($"{LetterHeaderModel.Title}").Style(titleStyle).AlignCenter();
                    column.Item().Text($"System Users Report").Style(titleStyle).AlignCenter().Underline();
                });

                row.ConstantItem(50).Height(50).Placeholder();
            });
        }
        void ComposeContent(IContainer container)
        {
            var titleStyle = TextStyle.Default.FontSize(12).SemiBold();

            container.PaddingVertical(40).Column(column =>
            {
                column.Spacing(5);

                column.Item().Element(ComposeBodyHeader);
                column.Item().Element(ComposeTable);
                //column.Item().Element(ComposeAmountInWords);
                //column.Item().Element(ComposePreparedBy);
                //column.Item().Element(ComposePreparedByLabel);
            });
        }

        void ComposeBodyHeader(IContainer container)
        {
            string reportingPeriod = $"{DateTime.Now:MMM dd, yyy}";
            container.Row(row =>
            {
                row.RelativeItem().Column(column =>
                {
                    column.Item().Text(text =>
                    {
                        text.Span("Report Generated on: ").SemiBold();
                        text.Span(reportingPeriod).Underline();
                    });
                });
            });
        }
        void ComposeTable(IContainer container)
        {
            var titleStyle = TextStyle.Default.FontSize(12).SemiBold();

            container.PaddingVertical(10).Column(column =>
            {
                column.Spacing(5);
                foreach (var item in RoleGroups)
                {
                    column.Item().Text($"{item.Category}").Style(titleStyle);
                    column.Item().Element(innerContainer => innerContainer.Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.ConstantColumn(25);
                            columns.ConstantColumn(70);
                            columns.RelativeColumn();
                            columns.RelativeColumn();
                        });

                        table.Header(header =>
                        {
                            header.Cell().Element(CellStyle).Padding(5).Text("#");
                            header.Cell().Element(CellStyle).Padding(5).Text("ID");
                            header.Cell().Element(CellStyle).Padding(5).Text("Name");
                            header.Cell().Element(CellStyle).Padding(5).Text("Permission");
                            static IContainer CellStyle(IContainer container)
                            {
                                return container.DefaultTextStyle(x => x.SemiBold()).PaddingVertical(5).BorderBottom(1).BorderColor(Colors.Black).Background(Colors.Grey.Lighten2);
                            }
                        });

                        for (int i = 0; i < item.Users.Count; i++)
                        {
                            var currentUser = item.Users.ToList()[i];
                            table.Cell().Element(CellStyle).Text($"{i + 1}");
                            table.Cell().Element(CellStyle).Text($"{currentUser.UserName}");
                            table.Cell().Element(CellStyle).Text($"{currentUser.FullName}");
                            table.Cell().Element(CellStyle).Column(rolesColumn =>
                            {
                                for (int j = 0; j < currentUser.UserRoles.Count; j++)
                                {
                                    var currentRole = currentUser.UserRoles.ToList()[j];
                                    rolesColumn.Item().Text($"{currentRole.RoleName}");
                                }
                            });

                            static IContainer CellStyle(IContainer container)
                            {
                                return container.Border(1).BorderColor(Colors.Grey.Lighten2).Padding(5);
                            }
                        }
                    }));
                }
                //column.Item().Element(ComposeTable);
            });
            //container.Table(table =>
            //{
            //    table.ColumnsDefinition(columns =>
            //    {
            //        columns.ConstantColumn(25);
            //        columns.RelativeColumn(60);
            //    });

            //    //table.Header(header =>
            //    //{
            //    //    header.Cell().Element(CellStyle).Padding(5).Text("#");
            //    //    header.Cell().Element(CellStyle).Padding(5).Text("Order No.");
            //    //    header.Cell().Element(CellStyle).Padding(5).Text("Reference");
            //    //    header.Cell().Element(CellStyle).Padding(5).Text("Reason of Payment");
            //    //    header.Cell().Element(CellStyle).Padding(5).AlignRight().Text("Amount");
            //    //    static IContainer CellStyle(IContainer container)
            //    //    {
            //    //        return container.DefaultTextStyle(x => x.SemiBold()).PaddingVertical(5).BorderBottom(1).BorderColor(Colors.Black).Background(Colors.Grey.Lighten2);
            //    //    }
            //    //});

            //    for (var i = 0; i < RoleGroups.Length; i++)
            //    {
            //        var roleGroup = RoleGroups[i];
            //        table.Cell().Element(CellStyle).Text($"{i + 1}");
            //        table.Cell().Element(CellStyle).Text($"{roleGroup.Category}");
            //        //table.Cell().Element(CellStyle).Text(paymentOrder.PaymentReference);
            //        //table.Cell().Element(CellStyle).Text(paymentOrder.PaymentOrderTypeDescription);
            //        //table.Cell().Element(CellStyle).AlignRight().Text($"{paymentOrder.Amount:N2}");

            //        static IContainer CellStyle(IContainer container)
            //        {
            //            return container.Border(1).BorderColor(Colors.Grey.Lighten2).Padding(5);
            //        }
            //    }
            //});

        }

    }

}
