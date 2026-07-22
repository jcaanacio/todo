using Microsoft.AspNetCore.Mvc;
using Todo.Api.Models;

namespace Todo.Api.Controllers;

[ApiController]
[Route("api/v1/merts")]
public class MertoController : ControllerBase
{
    private static readonly IReadOnlyCollection<RedFlagItem> RedFlags =
    [
        new()
        {
            Title = "Sobrang mag-isip",
            Description = "Hangga't walang sense, hindi ako titigil kaka-analyze."
        },
        new()
        {
            Title = "Mahaba ang memorya",
            Description = "Naaalala ko kahit maliliit na detalye."
        },
        new()
        {
            Title = "Tahimik kapag may dinadala",
            Description = "Mas madalas kong i-process mag-isa kaysa magsalita agad."
        },
        new()
        {
            Title = "Masyadong mapagmasid",
            Description = "Minsan observation lang. Minsan overthinking na pala."
        },
        new()
        {
            Title = "Mas naniniwala sa consistency kaysa salita",
            Description = "Madaling magsabi. Mahirap panindigan."
        },
        new()
        {
            Title = "Sanay magdala ng sariling problema",
            Description = "Kahit puwede namang humingi ng tulong."
        },
        new()
        {
            Title = "Mukhang kalmado sa labas",
            Description = "Pero ang daming tumatakbo sa isip."
        },
        new()
        {
            Title = "Kapag nagmahal, committed talaga",
            Description = "Minsan kahit dapat umatras na."
        }
    ];

    [HttpPost]
    public ActionResult<RedFlagResponse> AskMerto(
        [FromBody] MertoRequest request)
    {
        return Ok(new RedFlagResponse
        {
            Prompt = request.Cmd,
            Results = RedFlags
        });
    }
}