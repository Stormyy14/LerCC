<p align="center">
  <img src="docs/logo.png" alt="LerCC" width="360">
</p>

# LerCC: leitor automático do Cartão de Cidadão

Programa para Windows que fica a correr em segundo plano e, **sempre que é inserido um Cartão de Cidadão no leitor**, lê os dados do cartão e grava-os num ficheiro (TXT, JSON ou CSV).

Funciona com os **dois modelos** do Cartão de Cidadão português, **o anterior a 2024 e o novo**, emitido desde junho de 2024. Usa o **middleware oficial** da aplicação [Autenticação.gov](https://www.autenticacao.gov.pt/web/guest/cc-aplicacao).

Útil para receções, secretarias, clínicas, associações ou qualquer sítio onde se esteja sempre a copiar dados do CC à mão.

## Funcionalidades

- Corre em segundo plano, com um ícone junto ao relógio, e arranca com o Windows.
- Lê cada cartão automaticamente quando é inserido, sem cliques.
- Suporta cartões antigos e novos. Nos cartões novos lidos por **NFC**, pede o **CAN**, os 6 dígitos impressos na frente do cartão.
- Exporta em **TXT** (um ficheiro por leitura), **JSON** (um ficheiro por leitura) ou **CSV** (um único ficheiro, que abre no Excel).
- Deixa escolher que campos guardar e se guarda também a fotografia.
- Mostra notificações no ecrã, com um logótipo opcional.
- Grava os ficheiros de forma atómica, por isso outros programas que vigiem a pasta nunca veem um ficheiro a meio.
- Não acede à internet e não pede PINs. Só lê os dados de identificação públicos do chip.

## Requisitos

- Windows 10 ou 11, de 64 bits.
- Aplicação [Autenticação.gov](https://www.autenticacao.gov.pt/web/guest/cc-aplicacao) **3.12.0 ou superior**. Versões anteriores não leem o cartão novo.
- Um leitor de cartões: com contacto (USB) ou sem contacto (NFC).

## Instalação (utilizadores)

1. Instale a aplicação Autenticação.gov.
2. Descarregue o `LerCC-win-x64.zip` da página [Releases](../../releases) e extraia-o para uma pasta fixa (por exemplo `C:\LerCC`).
3. Abra o `LerCC.exe` uma vez. Se o Windows mostrar o aviso "O Windows protegeu o computador", clique em **Mais informações** e depois em **Executar mesmo assim**.
4. Insira um cartão no leitor.

Ao clicar com o botão direito no ícone junto ao relógio, tem estas opções:

- **Iniciar com o Windows**: ligar ou desligar o arranque automático.
- **Abrir pasta das leituras**
- **Abrir configuração**
- **Sair**

## Configuração

Na primeira execução é criado um `config.json` junto ao `.exe`. As alterações são aplicadas na leitura seguinte, sem ser preciso reiniciar o programa.

```json
{
  "pastaLeituras": "Leituras_CC",
  "formato": "txt",
  "campos": [
    "nome",
    "numeroDocumento",
    "nif",
    "niss",
    "dataNascimento",
    "nacionalidade",
    "sexo",
    "numeroUtente"
  ],
  "guardarFotografia": false,
  "notificacoes": true,
  "duracaoNotificacaoMs": 2000
}
```

| Opção | Descrição |
|---|---|
| `pastaLeituras` | Pasta onde são guardadas as leituras. Pode ser relativa à pasta do programa ou absoluta (por exemplo `D:\\Leituras` ou uma pasta de rede). |
| `formato` | `txt`, `json` ou `csv`. |
| `campos` | Campos a guardar, pela ordem indicada (ver a tabela seguinte). |
| `guardarFotografia` | `true` para guardar também a fotografia em PNG. |
| `notificacoes` | `false` para não mostrar nada no ecrã. |
| `duracaoNotificacaoMs` | Tempo, em milissegundos, que cada notificação fica visível. |

Se quiser um logótipo nas notificações, coloque um `logo.png` na pasta do programa.

### Campos disponíveis

| Campo | Conteúdo |
|---|---|
| `nome` | Nome completo |
| `nomeProprio` | Nome próprio |
| `apelido` | Apelido |
| `numeroDocumento` | Número do documento |
| `numeroIdentificacaoCivil` | Número de identificação civil |
| `nif` | NIF |
| `niss` | Número de Segurança Social |
| `numeroUtente` | Número de utente de saúde |
| `dataNascimento` | Data de nascimento |
| `sexo` | Sexo |
| `altura` | Altura |
| `nacionalidade` | Nacionalidade |
| `pai` | Nome do pai |
| `mae` | Nome da mãe |
| `dataEmissao` | Data de emissão |
| `dataValidade` | Data de validade |
| `entidadeEmissora` | Entidade emissora |
| `localPedido` | Local do pedido |
| `tipoDocumento` | Tipo de documento |
| `pais` | País emissor |

### Exemplos de saída

**TXT** (`leitura_11122026_093015.txt`):
```
Nome: MARIA SILVA SANTOS
CC: 12345678 9 ZZ1
NIF: 123456789
...

Leitura: 2026-12-11 09:30:15
```

**JSON** (`leitura_11122026_093015.json`):
```json
{
  "nome": "MARIA SILVA SANTOS",
  "numeroDocumento": "12345678 9 ZZ1",
  "nif": "123456789",
  "dataLeitura": "2026-12-11T09:30:15"
}
```

**CSV** (`leituras.csv`, separado por `;` para abrir diretamente no Excel em português):
```
nome;numeroDocumento;nif;dataLeitura
MARIA SILVA SANTOS;12345678 9 ZZ1;123456789;2026-12-11 09:30:15
```
Se mudar os `campos`, o CSV antigo é renomeado para `leituras_ate_<data>.csv` e é começado um novo.

## Como funciona com os dois modelos de cartão

O programa pergunta ao middleware qual é o tipo do cartão (`getCardType`) e por que interface está a ser lido (`getCardContactInterface`):

- **Cartão anterior a 2024**, ou **cartão novo num leitor com contacto**: lê diretamente.
- **Cartão novo (`PTEID_CARDTYPE_IAS5`) num leitor NFC**: primeiro faz a autenticação **PACE** com o CAN (`initPaceAuthentication`) e só depois lê. Se o CAN estiver errado, volta a pedi-lo, até 3 vezes. Errar o CAN não bloqueia o cartão.

A leitura dos campos usa as mesmas chamadas do SDK nos dois modelos.

## Compilar

Requisitos: [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0), ou o Visual Studio 2022 com ".NET desktop development", e a aplicação Autenticação.gov instalada, que traz o SDK em `C:\Program Files\Portugal Identity Card\sdk\dotnet`.

- **Visual Studio:** abra o `LerCC.sln` e compile.
- **Executável para distribuir:** clique duas vezes em `publicar.bat`. Isto gera `publicar\LerCC-win-x64.zip`, com o `.exe` autónomo, que não precisa do .NET instalado.
- **Linha de comandos:**
  ```
  dotnet publish src\LerCC\LerCC.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
  ```

Se o SDK estiver noutra pasta, acrescente `-p:PteidSdkDir="C:\caminho\para\sdk\dotnet"`.

### Estrutura

```
src/LerCC/
  Program.cs            ícone junto ao relógio e menu
  VigilanteLeitores.cs  deteção de cartões, leitura e PACE/CAN
  CamposCartao.cs       lista de campos disponíveis
  Exportador.cs         gravação em TXT, JSON e CSV
  Configuracao.cs       config.json
  Notificacao.cs        notificações no ecrã
  JanelaCan.cs          janela para introduzir o CAN
  Arranque.cs           arranque com o Windows
```

## Privacidade

Este programa trata **dados pessoais** (RGPD). Quem o usa é responsável por:
- ter uma base legal para recolher os dados e informar os titulares;
- guardar as leituras num local protegido e apagá-las quando deixarem de ser necessárias;
- configurar só os `campos` que precisa mesmo.

O `.gitignore` do repositório exclui as leituras para nunca serem publicadas por engano.

## Aviso

Projeto independente da comunidade. **Não é afiliado à AMA, ao IRN nem ao Governo português.** Usa o SDK público do middleware Autenticação.gov ([documentação](https://amagovpt.github.io/docs.autenticacao.gov/manual_sdk.html), [código-fonte](https://github.com/amagovpt/autenticacao.gov)).

## Licença

[MIT](LICENSE). Contribuições são bem-vindas: abra uma *issue* ou um *pull request*.
