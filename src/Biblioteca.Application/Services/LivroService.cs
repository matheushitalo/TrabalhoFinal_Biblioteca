using Biblioteca.Application.Interfaces;
using Biblioteca.Domain.Entities;
using Biblioteca.Domain.Exceptions;
using Biblioteca.Domain.Interfaces;

namespace Biblioteca.Application.Services;

public class LivroService : ILivroService
{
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

        if (livro.Preco < 0)
            throw new RegraNegocioException("O preço do livro não pode ser negativo.");

        var anoAtual = DateTime.Today.Year;
        if (livro.AnoPublicacao < AnoMinimoPublicacao || livro.AnoPublicacao > anoAtual)
            throw new RegraNegocioException(
                $"O ano de publicação deve estar entre {AnoMinimoPublicacao} e {anoAtual}.");

        if (!await _autorRepository.ExisteAsync(livro.AutorId))
            throw new RegraNegocioException($"O autor de Id {livro.AutorId} não existe.");

        if (await _livroRepository.ExisteTituloParaAutorAsync(livro.Titulo, livro.AutorId, ignorarLivroId))
            throw new RegraNegocioException("Este autor já possui um livro cadastrado com esse título.");
    }
}
