namespace MyRecipeBook.Communication.Requests;

public class RequestRegisterUserAccountJson
{
    // get e set -> Modificadores de acesso que permitem ler e escrever o valor da propriedade.
    // init -> Modificador de acesso que permite definir o valor da propriedade apenas durante a inicialização do objeto. Na hora que instanciar.
    // required -> Indica que a propriedade é obrigatória e deve ser fornecida durante a inicialização do objeto. Se não for fornecida, uma exceção será lançada.
    // string.Empty -> Inicializa a propriedade com uma string vazia, evitando valores nulos.
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
