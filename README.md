# Projeto-base — Construção de APIs (.NET 8)

## Aluno — preparação antes da prova, com internet
1. Extraia o ZIP em pasta gravável. Abra Uniaraxa.sln no Visual Studio 2026 ou a pasta da solução no VS Code.
2. No terminal da raiz, execute `dotnet restore --source https://api.nuget.org/v3/index.json`.
3. Execute `dotnet build --no-restore`.
4. Execute `dotnet run --project Uniaraxa.API --no-restore`. Swagger: http://localhost:5080/swagger; diagnóstico: http://localhost:5080/health.
5. Na prova, sem internet, use `dotnet restore --configfile NuGet.Config -p:NuGetAudit=false` (fonte local preparada pelo professor), depois `dotnet build --no-restore`.

## Atividade
Escreva os comandos CREATE TABLE em Uniaraxa.Infra/Context/DatabaseInitializer.cs, dentro de Initialize(). O exemplo Produto está comentado. A API executa o método automaticamente na inicialização. Implemente entidades, interfaces, repositories, services, controllers e registre as dependências no Program.cs.
CREATE TABLE IF NOT EXISTS não altera tabelas existentes. Se precisar recriar o banco, pare a API e apague Uniaraxa.API/prova.db (isso elimina os dados). O arquivo será recriado ao iniciar.

## Professor — antes de distribuir
Com internet, execute Preparar-Professor.bat para baixar todos os .nupkg na pasta PacotesNuGet. Desconecte a internet e execute Validar-Offline.bat e Executar.bat. Teste também em uma máquina equivalente à dos alunos. Compacte novamente incluindo PacotesNuGet e excluindo bin, obj, .cache-offline, .cache-professor e .vs. O ZIP inicial não contém os pacotes baixados. SDK .NET 8 necessário. A compilação desta revisão ainda precisa ser validada no ambiente real.
