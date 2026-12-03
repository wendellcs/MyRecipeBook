using Microsoft.AspNetCore.Mvc;
using MyRecipeBook.Application.UseCases.User.Register;
using MyRecipeBook.Communication.Requests;

namespace MyRecipeBook.Api.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UsersController : ControllerBase
{
    // IActionResult representa o resultado de uma ação (action) de um controller.
    // [FromBody] indica que o parâmetro request será obtido a partir do corpo da requisição HTTP.

    // [HttpPost] indica que este método será acionado quando uma requisição HTTP POST for feita para a rota "api/users/register".
    [HttpPost]
    public IActionResult Register([FromBody] RequestRegisterUserAccountJson request)
    {
        // Cria uma instância do caso de uso RegisterUserAccountUseCase.
        var useCase = new RegisterUserAccountUseCase();

        useCase.Execute(request);

        // Created() é um método que retorna um status code HTTP 201 (Created) indicando que o recurso foi criado com sucesso.
        return Created();
    }
}
