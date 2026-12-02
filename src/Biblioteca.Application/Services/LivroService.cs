using Biblioteca.Application.Interfaces;
using Biblioteca.Domain.Entities;
using Biblioteca.Domain.Exceptions;
using Biblioteca.Domain.Interfaces;

namespace Biblioteca.Application.Services;

public class LivroService : ILivroService
{
    /// <summary>Ano aproximado da prensa de Gutenberg — limite inferior aceito.</summary>
    public const int AnoMinimoPublicacao = 1450;

    private readonly ILivroRepository _livroRepository;
    private readonly IAutorRepository _autorRepository;

    public LivroService(ILivroRepository livroRepository, IAutorRepository autorRepository)
    {
        _livroRepository = livroRepository;
        _autorRepository = autorRepository;
    }

    public Task<IEnumerable<Livro>> ListarAsync()
    {
        return _livroRepository.ListarAsync();
    }

    public async Task<Livro> ObterPorIdAsync(int id)
    {
        return await _livroRepository.ObterPorIdAsync(id)
            ?? throw new EntidadeNaoEncontradaException($"Livro com Id {id} não encontrado.");
    }

    public async Task<Livro> CriarAsync(Livro livro)
    {
        await ValidarAsync(livro, ignorarLivroId: null);

        var novo = new Livro
        {
            Titulo = livro.Titulo.Trim(),
            AnoPublicacao = livro.AnoPublicacao,
            Preco = livro.Preco,
            AutorId = livro.AutorId
        };

        await _livroRepository.AdicionarAsync(novo);

        // Recarrega com o Autor incluído para devolver o nome da entidade pai
        return await ObterPorIdAsync(novo.Id);
    }

    public async Task<Livro> AtualizarAsync(int id, Livro dados)
    {
        var livro = await ObterPorIdAsync(id);

        await ValidarAsync(dados, ignorarLivroId: id);

        livro.Titulo = dados.Titulo.Trim();
        livro.AnoPublicacao = dados.AnoPublicacao;
        livro.Preco = dados.Preco;
        livro.AutorId = dados.AutorId;

        await _livroRepository.AtualizarAsync(livro);

        return await ObterPorIdAsync(id);
    }

    public async Task ExcluirAsync(int id)
    {
        var livro = await ObterPorIdAsync(id);
        await _livroRepository.RemoverAsync(livro);
    }

    private async Task ValidarAsync(Livro livro, int? ignorarLivroId)
    {
        if (string.IsNullOrWhiteSpace(livro.Titulo))
            throw new RegraNegocioException("O título do livro é obrigatório.");

        // REGRA DE NEGÓCIO 3: o preço não pode ser negativo.
        if (livro.Preco < 0)
            throw new RegraNegocioException("O preço do livro não pode ser negativo.");

        // REGRA DE NEGÓCIO 4: o ano de publicação deve estar entre 1450 e o ano atual (sem data futura).
        var anoAtual = DateTime.Today.Year;
        if (livro.AnoPublicacao < AnoMinimoPublicacao || livro.AnoPublicacao > anoAtual)
            throw new RegraNegocioException(
                $"O ano de publicação deve estar entre {AnoMinimoPublicacao} e {anoAtual}.");

        // REGRA DE NEGÓCIO 5: o autor informado precisa existir.
        if (!await _autorRepository.ExisteAsync(livro.AutorId))
            throw new RegraNegocioException($"O autor de Id {livro.AutorId} não existe.");

        // REGRA DE NEGÓCIO 6: o mesmo autor não pode ter dois livros com o mesmo título.
        if (await _livroRepository.ExisteTituloParaAutorAsync(livro.Titulo, livro.AutorId, ignorarLivroId))
            throw new RegraNegocioException("Este autor já possui um livro cadastrado com esse título.");
    }
}
