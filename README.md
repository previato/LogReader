# LogReader

Aplicação desktop Windows Forms para acompanhamento em tempo real de arquivos de log, com navegação rápida entre diretórios, alertas configuráveis e integração com Serviços do Windows.

## Funcionalidades

- **Navegação por diretório raiz**: selecione uma pasta raiz contendo os subdiretórios de log; a lista é ordenada alfabeticamente e atualizada automaticamente via `FileSystemWatcher` sempre que pastas são criadas, removidas ou renomeadas.
- **Leitura em tempo real otimizada**:
  - Detecta automaticamente o arquivo mais recente do diretório selecionado.
  - Carrega inicialmente apenas as **últimas 1.000 linhas** do arquivo para abertura rápida mesmo em logs extensos.
  - Acompanha novas linhas em tempo real e muda automaticamente quando um novo arquivo de log é criado (com opção de limpar a tela na troca de arquivo).
  - Controles de **Pausar** e **Retomar** a leitura sem perder o contexto.
- **Auto-scroll inteligente e proteção de memória**:
  - Rolagem automática que pausa ao rolar para cima (`MouseWheel`, `PageUp` ou `↑`) ou ao disparar um alerta, e reativa ao voltar para o final do log.
  - Limite de buffer em tela (`500.000` caracteres), removendo automaticamente o trecho mais antigo para manter a interface responsiva.
- **Alertas por palavra-chave**:
  - Dispara alerta sonoro (`alert.wav`, com intervalo mínimo de 30 segundos) e pisca o ícone na barra de tarefas quando uma linha corresponde à condição configurada (padrão: `exception`, *case-insensitive*).
- **Integração com Serviços do Windows**:
  - Clique com o botão direito em qualquer diretório da lista para associá-lo a um Serviço do Windows (com busca/filtro por nome e nome de exibição).
  - Permite **Iniciar**, **Parar** (com confirmação) e **Reiniciar** o serviço associado diretamente pelo menu de contexto (executando `sc.exe` com elevação) ou remover a associação.
  - Monitora o status do serviço a cada 3 segundos, exibindo o estado na barra de status e refletindo alterações de estado no título da janela.
  - As associações são persistidas localmente em SQLite (`%LocalApplicationData%\LogReader\logreader.db`).
- **Barra de status e persistência de preferências**:
  - Atalho rápido (`📂`) para abrir a pasta do arquivo atual no Windows Explorer, caminho do arquivo em leitura, status do serviço vinculado e indicador visual de leitura (`●` verde para *Lendo* / laranja para *Pausado*).
  - Salva automaticamente o diretório raiz selecionado e a largura do painel lateral (`SplitterDistance`).

## Tecnologias e Requisitos

- **Sistema Operacional**: Windows
- **SDK**: [.NET 11.0 SDK](https://dotnet.microsoft.com/) (`net11.0-windows`)
- **Principais pacotes**:
  - `Microsoft.EntityFrameworkCore.Sqlite` — persistência das associações diretório ↔ serviço
  - `System.ServiceProcess.ServiceController` — consulta e acompanhamento de Serviços do Windows
  - `NAudio` — reprodução do alerta sonoro (`alert.wav`)

## Como Compilar e Executar

```bash
dotnet build LogReader.sln
dotnet run --project src/LogReader/LogReader.csproj
```

Para compilar em modo `Release`:

```bash
dotnet build LogReader.sln -c Release
```

## Estrutura do Projeto

```text
src/LogReader/
├── Data/
│   ├── DirectoryServiceMapping.cs   # Entidade de mapeamento diretório ↔ serviço
│   └── LogReaderDbContext.cs        # Contexto EF Core (SQLite em LocalApplicationData)
├── Properties/
│   └── Settings.settings            # Preferências do usuário (RootDirectory, SplitterDistance)
├── FormMain.cs                      # Interface principal, auto-scroll, menu de serviços e status
├── FormSelectService.cs             # Diálogo de busca e seleção de Serviços do Windows
├── LogDirectoryInfo.cs              # Modelo de exibição dos diretórios monitorados
├── LogReaderComponent.cs            # Motor assíncrono de leitura e monitoramento de logs
├── WinExtensions.cs                 # P/Invoke para destaque da janela na barra de tarefas
└── alert.wav                        # Áudio reproduzido ao detectar condição de alerta
```
