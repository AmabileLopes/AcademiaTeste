using AcademiaDoZe.Domain.Entities;
using AcademiaDoZe.Domain.Enums;
using AcademiaDoZe.Domain.ValueObjects;
using AcademiaDoZe.Infrastructure.Repositories;
using AcademiaDoZe.Infrastructure.Tests;

namespace AcademiaDoZe.Infrastructure.Tests;

public class MatriculaInfrastructureTests : TestBase
{ //Amabile Vitória Lopes Ouriques

    [Fact]
    public async Task Matricula_Adicionar()

    {// com base em logradouroID, acessar logradourorepository e obter o logradouro

        var logradouroId = 2;
        var repoLogradouroObterPorId = new LogradouroRepository(ConnectionString, DatabaseType);
        Logradouro? logradouro = await repoLogradouroObterPorId.ObterPorId(logradouroId);
        // cria um arquivo de exemplo

        var arquivo = Arquivo.Criar(new byte[] { 1, 2, 3 });

        var _cpf = "11111111111";
        var repoAluno = new AlunoRepository(ConnectionString, DatabaseType);
        var cpfExistente = await repoAluno.CpfJaExiste(_cpf);
        Assert.False(cpfExistente, "CPF já existe no banco de dados.");

        var aluno = Aluno.Criar(0,
            "amabile",
            _cpf,
            new DateOnly(2000, 10, 09),
            "49999999999",
            "amabile@teste.com",
            logradouro!,
            "123",
            "Complemento amabile",
            "Senha@123",
            arquivo
        );
        await repoAluno.Adicionar(aluno);

        var matricula = Matricula.Criar(0,
            aluno,
            EMatriculaPlano.Semestral,
            DateOnly.FromDateTime(DateTime.Today),
            DateOnly.FromDateTime(DateTime.Today.AddMonths(6)),
            "Emagrecer",
            EMatriculaRestricoes.Alergias,
            arquivo,
            "Sem observações"
        );

        var repoMatricula = new MatriculaRepository(ConnectionString, DatabaseType);
        var matriculaInserida = await repoMatricula.Adicionar(matricula);

        Assert.NotNull(matriculaInserida);
        Assert.True(matriculaInserida.Id > 0);
    }

    [Fact]
    public async Task Matricula_ObterPorAluno_Atualizar()
    {
        var repoMatricula = new MatriculaRepository(ConnectionString, DatabaseType);
        var repoAluno = new AlunoRepository(ConnectionString, DatabaseType);

        var aluno = await repoAluno.ObterPorCpf("11140628981");
        Assert.NotNull(aluno);

        var matriculas = (await repoMatricula.ObterPorAluno(aluno!.Id)).ToList();
        Assert.NotEmpty(matriculas);

        var matricula = matriculas.First(); // pega a primeira matrícula

        var arquivo = Arquivo.Criar(new byte[] { 1, 2, 3 });
        var matriculaAtualizada = Matricula.Criar(0,
            aluno,
            EMatriculaPlano.Anual,
            new DateOnly(2020, 05, 20),
            new DateOnly(2020, 05, 20).AddMonths(12),
            "Hipertrofia",
            EMatriculaRestricoes.Alergias,
            arquivo,
            "Observação atualizada"
        );

        typeof(Entity).GetProperty("Id")?.SetValue(matriculaAtualizada, matricula.Id);

        var resultado = await repoMatricula.Atualizar(matriculaAtualizada);

        Assert.NotNull(resultado);
        Assert.Equal("Hipertrofia", resultado.Objetivo);
        Assert.Equal("Observação atualizada", resultado.ObservacoesRestricoes);
        Assert.Equal(EMatriculaPlano.Anual, resultado.Plano);
    }

    [Fact]
    public async Task Matricula_ObterPorAluno_Remover_ObterPorId()
    {
        var repoMatricula = new MatriculaRepository(ConnectionString, DatabaseType);
        var repoAluno = new AlunoRepository(ConnectionString, DatabaseType);

        var aluno = await repoAluno.ObterPorCpf("11140628981");
        Assert.NotNull(aluno);

        var matriculas = (await repoMatricula.ObterPorAluno(aluno!.Id)).ToList();
        Assert.NotEmpty(matriculas);

        var matricula = matriculas.First(); // pega a primeira matrícula

        // Remover
        var resultadoRemocao = await repoMatricula.Remover(matricula.Id);

        Assert.True(resultadoRemocao);

        // Verificar se foi removida
        var matriculaRemovida = await repoMatricula.ObterPorId(matricula.Id);
        Assert.Null(matriculaRemovida);
    }

    [Fact]
    public async Task Matrcula_ObterTodos()
    {
        // ObterTodos

        var repoMatriculaTodos = new MatriculaRepository(ConnectionString, DatabaseType);

        var resultado = await repoMatriculaTodos.ObterTodos();
        Assert.NotNull(resultado);
    }

    [Fact]
    public async Task Matricula_ObterPorId()
    {
        var repoMatricula = new MatriculaRepository(ConnectionString, DatabaseType);
        var repoAluno = new AlunoRepository(ConnectionString, DatabaseType);

        var aluno = await repoAluno.ObterPorCpf("12345678901");
        Assert.NotNull(aluno);

        var matriculas = (await repoMatricula.ObterPorAluno(aluno!.Id)).ToList();
        Assert.NotEmpty(matriculas);

        var matricula = matriculas.First(); // pega a primeira matrícula

        var matriculaPorId = await repoMatricula.ObterPorId(matricula.Id);
        Assert.NotNull(matriculaPorId);
        Assert.Equal(matricula.Id, matriculaPorId.Id);
    }
}