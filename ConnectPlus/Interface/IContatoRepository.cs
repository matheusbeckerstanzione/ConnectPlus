using ConnectPlus.Models;

namespace ConnectPlus.Interface;

public interface IContatoRepository
{
    void Cadastrar(Contato contato);

    void Deletar(Guid Id);
    List<Contato> List();

    Contato BuscadoPorId(Guid id);

    void Atualizar(Guid id, Contato contato);
}
