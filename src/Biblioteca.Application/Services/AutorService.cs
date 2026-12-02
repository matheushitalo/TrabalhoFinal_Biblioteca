using Biblioteca.Application.Interfaces;
using Biblioteca.Domain.Entities;
using Biblioteca.Domain.Exceptions;
using Biblioteca.Domain.Interfaces;

namespace Biblioteca.Application.Services;

public class AutorService : IAutorService
{
    private readonly IAutorRepository _autorRepository;

    public AutorService(IAutorRepository autorRepository)
    {
        _autorRepository = autorRepository;
    }

    public Task<IEnumerable<Autor>> ListarAsync()
    {
        return _autorRepository.ListarAsync();
    }

    public async Task<Autor> ObterPorIdAsync(int id)
    {
        return await _autorRepository.ObterPorIdAsync(id)
            ?? throw new EntidadeNaoEncontradaException($"Autor com Id {id} não encontrado.");
    }

    public async Task<Autor> CriarAsync(Autor autor)
    {
        Validar(autor);

        var novo = new Autor
        {
            Nome = autor.Nome.Trim(),
            Nacionalidade = autor.Nacionalidade.Trim(),
            DataNascimento = autor.DataNascimento.Date
        };

        await _autorRepository.AdicionarAsync(novo);
        return novo;
    }

    public async Task<Autor> AtualizarAsync(int id, Autor dados)
    {
        var autor = await ObterPorIdAsync(id);

        Validar(dados);

        autor.Nome = dados.Nome.Trim();
        autor.Nacionalidade = dados.Nacionalidade.Trim();
        autor.DataNascimento = dados.DataNascimento.Date;

        await _autorRepository.AtualizarAsync(autor);
        return autor;
    }

    public async Task ExcluirAsync(int id)
    {
        var autor = await ObterPorIdAsync(id);

        // REGRA DE NEGÓCIO 1: não é permitido excluir um autor que possua livros vinculados.
        if (await _autorRepository.PossuiLivrosAsync(id))
        {
            throw new RegraNegocioException(
                $"Não é possível excluir o autor \"{autor.Nome}\" porque existem livros vinculados a ele. " +
                "Exclua ou transfira os livros antes.");
        }

        await _autorRepository.RemoverAsync(autor);
    }

    private static void Validar(Autor autor)
    {
        if (string.IsNullOrWhiteSpace(autor.Nome))
            throw new RegraNegocioException("O nome do autor é obrigatório.");

        if (string.IsNullOrWhiteSpace(autor.Nacionalidade))
            throw new RegraNegocioException("A nacionalidade do autor é obrigatória.");

        // REGRA DE NEGÓCIO 2: a data de nascimento não pode ser futura.
        if (autor.DataNascimento.Date > DateTime.Today)
            throw new RegraNegocioException("A data de nascimento não pode ser uma data futura.");

        if (autor.DataNascimento.Year < 1000)
            throw new RegraNegocioException("Informe uma data de nascimento válida.");
    }
}
