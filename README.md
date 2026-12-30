<p align="center">
  <img src="TabWon_configs/TabWon_logo.png" alt="TabWon" width="420">
</p>

<h3 align="center">Tabulador Livre de dados do SUS</h3>

<p align="center">
  Versão 1.00.8 · Windows · Código aberto (GPL-3.0) · Funciona 100% no seu computador
</p>

---

## Sumário

1. [Sobre o projeto](#1-sobre-o-projeto)

   * [Fase de testes e versão oficial](#fase-de-testes-e-versão-oficial)
2. [Autor, repositório e licença](#2-autor-repositório-e-licença)
3. [Recursos e diferenciais](#3-recursos-e-diferenciais)
4. [Como baixar o projeto](#4-como-baixar-o-projeto)
5. [Estrutura do projeto](#5-estrutura-do-projeto)
6. [Arquivos importantes para ler](#6-arquivos-importantes-para-ler)
7. [Requisitos](#7-requisitos)
8. [Rodar sem compilar (direto pelo Python)](#8-rodar-sem-compilar-direto-pelo-python)
9. [Compilar o TabWonDBC](#9-compilar-o-tabwondbc)
10. [Compilar o TabWon](#10-compilar-o-tabwon)
11. [O que colocar na pasta do TabWon para funcionar](#11-o-que-colocar-na-pasta-do-tabwon-para-funcionar)
12. [Telas](#12-telas)
13. [Como contribuir](#13-como-contribuir)
14. [Agradecimentos](#14-agradecimentos)

---

## 1. Sobre o projeto

O **TabWon** é um programa de tabulação de dados que trabalha com os mesmos arquivos do
**TabWin**: **DEF**, **CNV**, **DBF** e **DBC**. Com ele é possível montar tabelas cruzadas,
aplicar filtros, criar colunas calculadas, gerar gráficos e estatísticas e exportar os
resultados, a partir das bases do SUS como SIA, SIH, SIM, SINASC e outras.

**Inspiração e vínculo:** O TabWon é **inspirado no TabWin** e **não tem nenhum vínculo com o
DATASUS** nem com o Ministério da Saúde. É um projeto independente, feito por quem tabula dados
do SUS no dia a dia.

**Por que os mesmos formatos?** A ideia original é **somar**: oferecer novos recursos ao SUS e
às análises com tabulação de dados sem obrigar a refazer seu trabalho. Por isso o TabWon
lê os mesmos DEFs, CNVs, DBFs e DBCs que já existem nas secretarias, em diversos estabelecimentos de saúde e nas
universidades.

**Por que código aberto:** O TabWin tem recursos que o TabWon ainda não incorporou, como a
integração com o R. Assim como o TabWon oferece facilidades que o TabWin não possui, como salvar log ou tabular apenas colando um log copiado do TabWin. O TabWon é aberto justamente para que a comunidade possa estudá-lo,
corrigi-lo, adaptá-lo à sua realidade e contribuir com novos recursos, **fortalecendo ainda mais
o SUS**.

**Agradecimento:** Ao Ministério da Saúde e ao DATASUS, que criaram o TabWin, definiram os
formatos DEF, CNV e disponibilizam as bases públicas. Sem esse legado, o TabWon não
existiria.

### Fase de testes e versão oficial

O TabWon está na **versão 1.00.8, em fase de testes**. Antes da versão oficial, o programa passa
por **três etapas de testes**, cada uma com um número mínimo de pessoas:

|Etapa|Testadores (mínimo)|Objetivo|
|-|-|-|
|1ª|3|Encontrar erros e verificar as funções principais|
|2ª|5|Ampliar os cenários de uso, receber sugestões e corrigir o que for encontrado|
|3ª|7|Auditoria final dos resultados, do desempenho e da documentação|

Em todas as etapas, os testadores verificam erros, fazem sugestões e auditam os resultados.
O que mudou em cada versão está no [`CHANGELOG.md`](CHANGELOG.md).

**Quando a fase de testes terminar**, o programa oficial compilado será disponibilizado neste
mesmo repositório, na área **Releases**, para download por quem não programa, com o aviso
correspondente aqui no README.

> ⚠️ **Enquanto isso, não recomendamos baixar versões derivadas deste projeto que possam estar
> disponíveis em outros locais.** As únicas fontes oficiais do TabWon são
> <https://github.com/thiagusr/TabWon>
> <https://tabwon.org>.

---

## 2. Autor, repositório e licença

|||
|-|-|
|**Autor**|Thiago Rodrigues (thiagusr) — Porto Alegre/RS|
|**Origem**|Demanda real da Equipe de Processamento SIA/SMS de Porto Alegre/RS|
|**Repositório**|[https://github.com/thiagusr/TabWon](https://github.com/thiagusr/TabWon)|
|**Site oficial**|[https://tabwon.org](https://tabwon.org)|
|**Licença**|[GNU GPL v3](LICENSE) (GPL-3.0-only)|

O TabWon é **software livre**: você pode usar, estudar, copiar, modificar e redistribuir, desde
que mantenha a mesma licença e disponibilize o código-fonte.

**Manter a autoria é obrigatório.** O projeto usa o termo adicional da seção 7(b) da GPL-3.0:
qualquer cópia, versão modificada ou obra derivada deve manter os arquivos `LICENSE` e
`AVISO.md` e a menção ao programa original **TabWon** e ao autor **Thiago Rodrigues**, inclusive
na tela **Sobre**. Os detalhes estão em [`AVISO.md`](AVISO.md).

---

## 3. Recursos e diferenciais

* **Mesmos arquivos do TabWin:** abre os DEFs, CNVs, DBFs e DBCs que você já usa, inclusive os CNVs
do formato novo do TabWin (descrições de até 100 caracteres, em UTF-8) e as tabelas DBF citadas
nos DEFs (como TB_GRUPO.DBF, que aparecem como "código - descrição"), e cola logs do TabWin
para remontar a tabulação.
* **Rápido:** na primeira leitura, cada DBC é convertido para Parquet pelo **TabWonDBC**, e as
próximas tabulações ficam muito mais rápidas. Rodando da rede, esse cache é compartilhado por
todos os usuários. Desde a 1.00.7 (TabWonDBC 2.3), o cache usa compressão Zstd nível 3, com
arquivos cerca de um terço menores; nas Configurações avançadas dá para escolher Zstd, Snappy,
LZ4_RAW, Gzip ou Brotli e o nível.
* **Filtros ágeis:** no filtro das seleções, digite ou cole vários códigos ou nomes separados por
`;` (ou uma coluna copiada do Excel) para marcar todos de uma vez.
* **Copiar só o que precisa:** selecione um trecho da tabela de resultados, como no Excel, e copie
com Ctrl+C em texto tabulado, pronto para colar numa planilha (Ctrl+Shift+C copia junto os
títulos das colunas). As setas, Home, End, Page Up e Page Down navegam pela tabela.
* **Destaques:** na busca (Ctrl+F), a aba **Condicional** pinta células ou linhas pelo valor (maior,
menor, igual, diferente, entre ou contém o texto), como a formatação condicional do Excel, e
**Destacar coluna** mostra uma coluna com o texto em outra cor. As cores vão junto para o XLSX.
* **Superlog:** grava a consulta com **todos os ajustes** feitos no resultado (colunas, operações,
formatos, gráficos) e refaz tudo com um clique.
* **Últimas pesquisas:** guarda sozinho as 100 últimas tabulações (quantidade ajustável) e as
reabre direto no resultado.
* **Consultas salvas** com identificador por equipe, descrição (aparece ao passar o mouse), cópia de
segurança automática e
**consultas em lote** passo a passo: marque as consultas, escolha os DBC das que não têm, junte os DBC ou
trate cada DBC como uma consulta e grave em XLSX com log (um arquivo ou uma planilha por consulta), CSV sem
log ou TXT alinhado com log, com os nomes `01_nome`, `02_nome`… (num arquivo só, as planilhas `01_Plan`,
`02_Plan`… e um Índice com links e um comentário opcional). Podem ser **privadas** (identificador Particular,
visíveis só para quem criou), publicadas depois ou compartilhadas como cópia com outro usuário.
* **Comparar tabulações:** marque dois ou mais arquivos e a caixa **⚖ Comparar tabulações** para fazer a
mesma tabulação em cada arquivo, separadamente, e gravar um XLSX com uma planilha por arquivo e, na
última, as diferenças destacadas, como as células diferentes, as linhas e colunas que faltam em algum
arquivo e a lista das diferenças.
* **Análises cruzadas:** ligue campos de vários DBF arrastando um até o outro, como no Access,
monte as condições numa lista legível, edite o SQL e aplique-o de volta no diagrama, desfaça e refaça,
veja o resultado e salve em TXT, XLSX ou CSV, numa tela própria; as análises podem ser salvas e reabertas.
* **Ver estrutura DBF:** campos, tipos e tamanhos de um DBF ou DBC, com o CREATE TABLE em SQL
para vários bancos de dados.
* **Operações e funções:** soma, subtração, multiplicação, divisão, porcentagem, datas,
acumulados, ranking, variação, indicadores, funções de texto e outras.
* **Estatística:** médias, mediana, quartis, desvio, intervalos de confiança, correlação,
regressão, testes t e qui-quadrado e análise bayesiana.
* **20 tipos de gráfico:** barras, pizza, rosca, pareto, pirâmide etária, mapa de calor,
boxplot, velocímetro, treemap e outros.
* **Consultor SQL** sobre os DBCs, passo a passo ou escrevendo o SQL.
* **Editores de DEF e CNV** com análise e correção guiada (o editor de CNV também abre e salva as
tabelas DBF e conserta CNVs com linhas quebradas); **conversor DBF ⟺ DBC** com teste de
integridade (CRC e tamanho do DBC, e se o Parquet existe e corresponde, com a opção de corrigir o
Parquet), que já deixa o cache Parquet pronto ao gerar o DBC, gera o Parquet de todos ou só dos DBC
selecionados e mostra em verde os que já têm.
* **Exportação** para XLSX, CSV e área de transferência (formatado, texto ou imagem). Por padrão,
os arquivos são salvos fora da pasta do TabWon (a sugestão é a pasta Downloads), para manter a
organização.
* **Interface** em português, inglês e espanhol; modos claro, escuro e automático; 10 paletas e
20 modelos de ícones; personalização por usuário.
* **Guias:** o botão **Nova guia** abre outra consulta à parte no mesmo TabWon, sem fechar a
atual (até 5 por padrão, ajustável), com abas **Guia 1**, **Guia 2**… para trocar entre elas ou fechá-las;
quando as abas não cabem, um único botão abre a lista de todas as guias.
* **Calculadora** na tela de resultados: digite ou dê dois cliques numa célula para enviar o valor, com
%, memória (MC, MR, M+ e M−) e copiar o valor.
* **Recuperação:** se o TabWon for encerrado sem ser fechado (falta de luz, por exemplo), ao abri-lo
de novo ele oferece voltar para onde você estava: a seleção ou o resultado com os ajustes.
* **Levar para outro computador:** exporte e importe num ZIP as configurações, as consultas e análises
salvas, as últimas pesquisas e as preferências dos usuários (sem DBC, DBF ou Parquet).
* **Menu ⚙** em grupos, com tecla de atalho Ctrl+Shift em todos os itens (Ctrl+Shift+M abre o menu).
* **Pasta do TabWin compartilhada:** DEFs, consultas salvas, últimas pesquisas e preferências
de cada usuário ficam na pasta do TabWin, que pode ser da rede. Com o TabWon instalado em cada
computador ou rodando direto da rede, todos usam as mesmas consultas, e a lista de consultas salvas
já abre atualizada com o que os colegas salvaram.
* **Abertura rápida na rede:** com o TabWon numa pasta da rede, ele copia em segundo plano as
dependências do programa para uma pasta oculta do usuário e passa a abrir por ela, bem mais rápido
(opção nas Configurações avançadas, marcada por padrão).
* **Compartilhar atalho:** nas Configurações avançadas, cria o atalho TabWon na Área de Trabalho de um
usuário de outro computador da rede, com o mapeamento da unidade (quando houver) e a cópia das
dependências.
* **Privacidade:** funciona 100% no computador, sem enviar dados para fora.

---

## 4. Como baixar o projeto

**Clicando:** na página do repositório, clique no botão verde **Code** e depois em
**Download ZIP**. Descompacte o arquivo numa pasta de sua escolha.

**Pelo prompt** (precisa do [Git](https://git-scm.com) instalado):

```bat
git clone https://github.com/thiagusr/TabWon.git
cd TabWon
```

Para atualizar uma cópia já baixada com `git clone`:

```bat
git pull
```

### O que vem no repositório e o que não vem

Para manter o download leve, o repositório traz **apenas o código-fonte, as configurações e a
documentação**. Ficam de fora (veja o arquivo [`.gitignore`](.gitignore)):

|Fora do repositório|Como obter|
|-|-|
|Bibliotecas do Python (pandas, DuckDB, pyarrow, Matplotlib etc.)|São baixadas automaticamente pelo `compilar.bat` ou pelo comando `pip` da [seção 8](#8-rodar-sem-compilar-direto-pelo-python).|
|Pasta `TabWon_dependencias`, o `TabWon_tabulador.exe` e o `TabWon.exe`|São gerados pela compilação ([seção 10](#10-compilar-o-tabwon)).|
|`TabWonDBC.exe`|É gerado a partir do código da pasta `TabWonDBC` ([seção 9](#9-compilar-o-tabwondbc)).|
|Bases de dados (DBC, DBF, Parquet) e consultas pessoais|Nunca são publicadas. Use as suas.|

**Resumo:** quem baixa o repositório recebe tudo o que precisa para rodar ou compilar; as
bibliotecas vêm da internet, na primeira execução do `pip` ou do `compilar.bat`.

---

## 5. Estrutura do projeto

```
TabWon/
├─ TabWon.py              programa principal (código-fonte)
├─ TabWon.spec            roteiro de compilação do PyInstaller
├─ compilar.bat           compila o TabWon com um duplo clique
├─ requisitos_compilacao.txt  versões fixas das bibliotecas usadas na compilação
├─ dicionario_funcoes.md  referência das funções do código-fonte
├─ README.md              este arquivo
├─ CHANGELOG.md           o que mudou em cada versão
├─ TabWon_LEIA-ME.txt     instruções curtas que acompanham o programa compilado
├─ AVISO.md               autoria, licença e termos adicionais
├─ LICENSE                texto da GNU GPL v3
├─ TabWon_configs/        configurações, idiomas, ajuda, paletas, ícones e logotipos
├─ TabWon_dependencias/   bibliotecas usadas pelo executável (gerada na compilação)
├─ TabWonDBC/             código-fonte do conversor TabWonDBC (C#/.NET 8)
├─ TabWon_parquet/        cache Parquet dos DBCs (criado durante o uso, fora do repositório)
├─ loader/                código-fonte do TabWon.exe, a tela de carregamento (C#)
├─ Imagens/               arquivos-fonte das imagens (GIMP) e modelos de ícones
├─ Prints/                telas do programa usadas neste README
└─ .gitignore             o que fica fora do repositório
```

### O que esperar de cada diretório

|Diretório|O que contém|
|-|-|
|**`TabWon_configs/`**|Tudo o que o TabWon lê enquanto roda e que pode ser editado sem mexer no código: configuração geral (`TabWon_configs.ini`), arquivos de idioma (`.lng`), textos de ajuda e de "Sobre", paletas de cores (`.cor`), modelos de ícones (`icones/`), logotipos e ícone do programa. Também é onde fica o **`TabWonDBC.exe`** compilado. Durante o uso, o TabWon cria aqui as consultas salvas, as análises salvas das Análises cruzadas (`TabWon_analises.json`), as preferências de cada usuário (`.usuarios/`) e as cópias de segurança (`.backups_consultas/`).|
|**`TabWon_dependencias/`**|Bibliotecas (Python, pandas, matplotlib, DuckDB, pyarrow etc.) que o `TabWon.exe` usa. É **gerada automaticamente** pelo `compilar.bat`, **não vem no repositório** e não deve ser editada. Pode ser apagada e recriada a qualquer momento.|
|**`TabWonDBC/`**|Código-fonte em C# do **TabWonDBC**, o conversor de DBC para Parquet e de DBF ⟺ DBC usado pelo TabWon. Tem README, licença e aviso de autoria próprios.|
|**`TabWon_parquet/`**|Cache Parquet dos DBCs, criado pelo TabWon ao lado do executável (pasta visível), com o índice `TabWon_Parquet.ini` (nome e data/hora de cada DBC, data/hora da conversão e o Parquet correspondente). Pode ser apagado: é recriado na próxima tabulação. Não vem no repositório.|
|**`loader/`**|Código-fonte em C# do **loader**, o `TabWon.exe` da versão compilada: mostra a tela de carregamento com o logotipo enquanto o programa principal (`TabWon_tabulador.exe`) é preparado e se fecha quando a janela fica pronta. Tem README próprio.|
|**`Imagens/`**|Arquivos-fonte editáveis (`.xcf`, do GIMP) do logotipo, do ícone, das imagens da tela "Sobre", e os modelos para criar novos conjuntos de ícones, com o mapa de cada ícone.|
|**`Prints/`**|Capturas das principais telas, nos modos claro e escuro, usadas neste README.|

---

## 6. Arquivos importantes para ler

|Arquivo|Para quê|
|-|-|
|[`AVISO.md`](AVISO.md)|Autoria, licença, termos adicionais e componentes de terceiros. **Leia antes de redistribuir ou modificar.**|
|[`LICENSE`](LICENSE)|Texto completo da GNU GPL v3.|
|[`CHANGELOG.md`](CHANGELOG.md)|O que mudou em cada versão (o mesmo texto de *⚙ → Novidades da versão*).|
|[`dicionario_funcoes.md`](dicionario_funcoes.md)|Todas as funções do `TabWon.py`, com linha e descrição. Ponto de partida para quem vai mexer no código.|
|[`TabWon_configs/TabWon_ajuda.txt`](TabWon_configs/TabWon_ajuda.txt)|Guia completo de uso (também em inglês e espanhol: `_ENUS` e `_ESES`). É o mesmo texto da Ajuda dentro do programa.|
|`TabWon_configs/TabWon_configs.ini`|Criado pelo TabWon na primeira execução, se não existir (não vem no repositório nem no instalador). Configurações que valem para todos os usuários: itens do menu, identificadores das consultas, pasta do TabWin, onde salvar as exportações, marcação de vários itens no filtro das seleções (e o separador), número máximo de guias, abertura rápida na rede, paletas, idiomas e ícones padrão. Também pode ser editado em *Shift + clique na ⚙*.|
|[`TabWon_configs/icones/LEIA-ME.txt`](TabWon_configs/icones/LEIA-ME.txt)|Como funcionam os modelos de ícones e como criar um novo.|
|[`Imagens/README.md`](Imagens/README.md)|Como editar as imagens e criar ícones no GIMP.|
|[`TabWonDBC/README.md`](TabWonDBC/README.md)|Como compilar e usar o TabWonDBC.|
|[`TabWonDBC/AVISO.md`](TabWonDBC/AVISO.md)|Autoria e licença do TabWonDBC.|
|[`loader/README.md`](loader/README.md)|Como funciona e como compilar o loader (`TabWon.exe`).|

**Para criar uma tradução:** copie um dos arquivos `TabWon_configs/TabWon_lng_XXXX.lng`, traduza os
textos e libere o idioma em *Configurações avançadas → Idioma*. O cabeçalho do arquivo explica o
formato.

---

## 7. Requisitos

### Para usar o TabWon já compilado

||Mínimo|Recomendado|
|-|-|-|
|Sistema|Windows 10 64 bits|Windows 10 ou 11 64 bits|
|Processador|2 núcleos|4 núcleos ou mais (a conversão de DBCs usa todos)|
|Memória|4 GB|8 GB ou mais para bases grandes|
|Disco|400 MB para o programa|Mais o espaço do cache Parquet, parecido com o tamanho dos DBCs|
|Tela|1366 × 768|1920 × 1080|

**Não precisa** de Python instalado nem de permissão de administrador. O programa roda de
qualquer pasta, inclusive da rede ou de um pen drive. O `TabWon.exe` (loader) usa o .NET Framework
4.8, que já vem no Windows 10 e no Windows 11.

### Para rodar pelo código-fonte ou compilar

* **Python 3.11 ou mais novo**, de 64 bits, baixado em [https://www.python.org/downloads/](https://www.python.org/downloads/).
Na instalação, marque **"Add python.exe to PATH"** e mantenha a opção **"tcl/tk and IDLE"**.
Testado no Python 3.12 e no 3.15.
* **Internet** na primeira vez, para baixar as bibliotecas.
* **Para compilar o TabWonDBC:** o **.NET 8 SDK** (gratuito), em
[https://dotnet.microsoft.com/download/dotnet/8.0](https://dotnet.microsoft.com/download/dotnet/8.0). Baixe a opção **SDK**, não a Runtime.
* **Para compilar o loader (`TabWon.exe`):** nada a instalar. O compilador C# do .NET Framework
4.8 já vem no Windows (veja [`loader/README.md`](loader/README.md)).
* Nada disso exige administrador se você instalar "só para o usuário atual".

---

## 8. Rodar sem compilar (direto pelo Python)

1. Instale o Python (veja os [requisitos](#para-rodar-pelo-código-fonte-ou-compilar)).
2. Abra o **Prompt de Comando** na pasta do TabWon. No Explorador de Arquivos, digite `cmd` na
barra de endereço e tecle Enter.
3. Instale as bibliotecas (uma vez só):

```bat
   python -m pip install pandas duckdb pyarrow openpyxl matplotlib pillow pywin32
   ```

4. Ponha o **`TabWonDBC.exe`** dentro de `TabWon_configs` (veja a [seção 9](#9-compilar-o-tabwondbc)).
5. Rode o programa:

```bat
   python TabWon.py
   ```

   Para abrir sem a janela preta do prompt, use `pythonw TabWon.py` ou crie um atalho para ele.

---

## 9. Compilar o TabWonDBC

O TabWon depende do **TabWonDBC.exe** para ler os DBCs (conversão para Parquet) e para converter
DBF ⟺ DBC. Ele precisa ser compilado e colocado na pasta **`TabWon_configs`**.

**O jeito mais fácil:** com o **.NET 8 SDK** instalado, o `compilar.bat` da [seção 10](#10-compilar-o-tabwon)
já compila o TabWonDBC e coloca o `TabWonDBC.exe` em `TabWon_configs` do programa compilado. A
compilação é feita numa cópia, dentro da pasta `Compilado`, e a pasta `TabWonDBC` do projeto não
recebe `bin`, `obj` nem executáveis. Sem o .NET 8 SDK, ele usa o `TabWonDBC.exe` que já estiver em
`TabWon_configs`.

Para compilar só o TabWonDBC, à mão:

1. Instale o **.NET 8 SDK** e confira no prompt: `dotnet --version` (deve mostrar `8.0.xxx`).
2. Abra o prompt na pasta `TabWonDBC` e rode:

```bat
   dotnet publish -c Release
   ```

3. O executável fica em:

```
   TabWonDBC\bin\Release\net8.0\win-x64\publish\TabWonDBC.exe
   ```

4. **Copie o `TabWonDBC.exe` para dentro de `TabWon_configs`.**

O executável é autocontido: não precisa de .NET instalado no computador de quem só vai usar.
Detalhes, opções e solução de problemas estão em [`TabWonDBC/README.md`](TabWonDBC/README.md).

---

## 10. Compilar o TabWon

A compilação gera o **`TabWon_tabulador.exe`** (programa principal), o **`TabWon.exe`** (loader)
e a pasta **`TabWon_dependencias`**. O código e o ícone do programa vão para dentro do executável,
e todo o resto (configurações, DEFs, CNVs, DBCs) fica do lado de fora, editável.

1. Instale o Python (veja os [requisitos](#para-rodar-pelo-código-fonte-ou-compilar)).
2. Confira se estes arquivos estão na mesma pasta:

   * `TabWon.py`
   * `TabWon.spec`
   * `compilar.bat`
   * `requisitos_compilacao.txt`
   * `TabWon_configs\TabWon_icos.ico`
   * a pasta `TabWonDBC` (com o .NET 8 SDK instalado, o TabWonDBC é compilado junto; sem ele, deixe
   o `TabWonDBC.exe` em `TabWon_configs`, veja a [seção 9](#9-compilar-o-tabwondbc))
   * `AVISO.md`, `README.md` e `TabWon_LEIA-ME.txt`
   * a pasta `loader` (código do `TabWon.exe`)
3. Dê **duplo clique em `compilar.bat`**. Tudo é feito dentro da pasta **`Compilado`**. Ele:

   * cria um ambiente Python limpo só para a compilação (`Compilado\venv`), sem administrador. Ele
   procura o Python pelo `py`, pelo `python` e nas pastas de instalação padrão, e ignora o atalho da
   Microsoft Store. Se o ambiente estiver incompleto (por exemplo, sem o `activate.bat`, ou criado
   com um Python que foi desinstalado), ele é apagado e criado de novo;
   * baixa as bibliotecas e o PyInstaller nas versões fixadas em `requisitos_compilacao.txt`;
   * gera o programa principal (`TabWon_tabulador.exe`);
   * compila o TabWonDBC (`TabWonDBC.exe`) a partir de uma cópia da pasta `TabWonDBC`, sem
   alterar a original;
   * compila o loader (`TabWon.exe`) com o `loader\compilar_loader.bat`;
   * junta tudo em **`Compilado\dist\TabWon`**: `TabWon.exe` (loader), `TabWon_tabulador.exe`,
   `TabWon_dependencias\`, `TabWon_configs\` (com o `TabWonDBC.exe`, sem logs, cache e pastas
   pessoais, e com a pasta do TabWin em branco no INI), `AVISO.md`, `README.md` e
   `TabWon_LEIA-ME.txt`. O código do TabWonDBC não vai junto: só o `TabWonDBC.exe`, em
   `TabWon_configs`.
4. No fim, ele pergunta se você quer **manter apenas o que importa**:

   * **S:** copia para a pasta **`TabWon_compilado`**, um nível acima da pasta do projeto, e apaga a
   pasta `Compilado`. Antes de copiar, o conteúdo antigo da `TabWon_compilado` é apagado (só um
   `TabWon_configs.ini` que já esteja lá é mantido), para ela ficar igual à compilação nova. É dessa
   pasta, ao lado do `gerar_instalador.bat`, que o gerador do instalador lê os
   arquivos, e o `TabWonDBC.exe` já está em `TabWon_compilado\TabWon_configs`;
   * **N:** deixa tudo em `Compilado\dist\TabWon`.

Se a variável de ambiente `TABWON_AUTOMATICO` for `S` (é o que faz o gerador do instalador antes de
chamar o `compilar.bat`), a resposta é **S** automaticamente e nenhuma pausa espera o Enter.
O `TabWon_configs.ini` não entra nos instaladores nem nos zips: o TabWon cria esse arquivo na
primeira execução, se ele não existir, e quem só atualiza mantém as próprias configurações.

Cada versão é publicada num instalador e em dois zips:

* `TabWon_<versão>_instalador.exe`: instala sem administrador e cria os atalhos.
* `TabWon_<versão>_completo.zip`: traz tudo.
* `TabWon_<versão>_mini.zip`: traz tudo, menos a pasta `TabWon_dependencias`; serve para atualizar uma
pasta que já tem o TabWon. Se o TabWon não abrir depois de usar o zip Mini, extraia o zip Completo por
cima.

**Versões das bibliotecas:** o `compilar.bat` instala as versões fixadas em `requisitos_compilacao.txt`,
e não as mais novas do dia. O `TabWon_tabulador.exe` leva dentro a parte em Python das bibliotecas, e a
pasta `TabWon_dependencias` leva a parte compilada; as duas precisam ser da mesma versão. Com as versões
fixas, uma compilação nova continua combinando com a `TabWon_dependencias` que já está instalada, e o zip
Mini continua servindo. Para trocar uma versão, altere o arquivo, teste e publique a atualização pelo
instalador ou pelo zip Completo. A compilação grava uma assinatura das bibliotecas dentro do executável
e no arquivo `TabWon_dependencias\TabWon_bibliotecas.txt`; se as duas forem diferentes, o TabWon avisa
ao abrir e pede o zip Completo ou o instalador, em vez de fechar com um erro do Python.

A primeira compilação leva alguns minutos. Se você mantiver a pasta `Compilado`, as seguintes são
mais rápidas, porque o ambiente Python já está pronto. Se aparecer um erro
dizendo que falta um módulo, acrescente o nome dele à lista `ocultos` no início do
`TabWon.spec` e compile de novo.

> **Por que uma pasta de dependências e não um único .exe?** Um executável de arquivo único
> precisa descompactar cerca de 150 MB a cada abertura, o que deixa o programa lento para abrir
> e costuma acionar o antivírus. Com a pasta, ele abre direto.

### O loader (`TabWon.exe`)

Mesmo sem descompactar nada, o programa principal precisa carregar as bibliotecas da pasta
`TabWon_dependencias` antes de mostrar a janela, o que pode levar cerca de um minuto na primeira
abertura ou quando o TabWon está numa pasta da rede. Para o usuário não ficar sem resposta, o
**`TabWon.exe` é um loader**: um programa pequeno, em C#, que aparece na hora com o logotipo e uma
barra de andamento, abre o `TabWon_tabulador.exe` e se fecha quando a janela do TabWon fica pronta.
Atalhos e instalador apontam sempre para o `TabWon.exe`.

O loader também faz a **abertura rápida na rede**: com o TabWon numa pasta da rede, o próprio TabWon
copia em segundo plano o `TabWon_tabulador.exe` e a `TabWon_dependencias` para
`%LOCALAPPDATA%\TabWon\TabWon_dependencias` (pasta oculta), conferindo o espaço em disco e
reproduzindo sozinho as atualizações, inclusões e exclusões da rede; quando a cópia está completa e
é da mesma versão da rede, o loader abre por ela. As configurações, as consultas e os DEFs continuam
na pasta da rede. A opção fica em *Configurações avançadas → Geral* (`[abertura] copialocal` no
`TabWon_configs.ini`).

O loader só existe na versão compilada; quem roda o `TabWon.py` pelo Python não precisa dele.
Como funciona e como compilar só o loader: [`loader/README.md`](loader/README.md).

---

## 11. O que colocar na pasta do TabWon para funcionar

Depois de compilar, monte a pasta que será usada (ou distribuída) assim:

```
TabWon/
├─ TabWon.exe               ← loader, gerado na compilação (é ele que se abre)
├─ TabWon_tabulador.exe     ← programa principal, gerado na compilação
├─ TabWon_dependencias/     ← gerado na compilação (não mexer)
├─ TabWon_configs/          ← copie a pasta do projeto
│   ├─ TabWonDBC.exe        ← compilado pelo compilar.bat (ou na seção 9)
│   └─ Outros arquivos      ← Demais arquivos originais deste diretório
├─ SEU_ARQUIVO.def          ← seus DEFs
├─ SEU_ARQUIVO.cnv          ← seus CNVs (ou nas pastas indicadas nos DEFs)
└─ ...
```

* **Obrigatórios:** `TabWon.exe`, `TabWon_tabulador.exe`, `TabWon_dependencias/`, `TabWon_configs/` (com o
`TabWonDBC.exe` dentro e demais arquivos desta pasta) e pelo menos um **DEF e devidas CNV**.
* **DBCs:** ficam onde a linha `A` de cada DEF indicar, inclusive em pastas da rede. Vale sempre
o caminho escrito no DEF (sem diferenciar maiúsculas e minúsculas). Só quando essa pasta não
existe no computador o TabWon procura os mesmos nomes na pasta do DEF.
* Os usuários precisam de **permissão de gravação** na pasta do TabWon. Sem ela, o `TabWon.exe`
mostra "Seu usuário não tem permissão de escrita, contate o suporte técnico." e não abre.
* **Não copie** as pastas `.usuarios`, `.backups_consultas` e `TabWon_parquet` (nem o
`TabWon_analises.json`) do seu computador: são pessoais ou cache, e o TabWon as recria.
* Inclua `LICENSE` e `AVISO.md` ao distribuir (exigência da licença).
* Para **atualizar** o programa, troque apenas o `TabWon.exe`, o `TabWon_tabulador.exe` e a
`TabWon_dependencias`. As configurações, consultas salvas e preferências são preservadas.

### Pasta do TabWin

O mais simples é colocar o TabWon **na mesma pasta do TabWin**, local ou da rede. Se o TabWon
ficar em outra pasta (por exemplo, instalado em cada computador) e não encontrar nenhum DEF ao
lado dele, na primeira abertura ele pede a **pasta do TabWin**, que pode ser da rede, e grava a
escolha no `TabWon_configs.ini` (seção `[pastas]`). A escolha vale para todos os usuários do
computador e pode ser trocada em *Configurações avançadas* (Shift + clique na ⚙).

Nessa pasta ficam os DEFs e CNVs e, dentro de `TabWon_configs`, as consultas salvas, as últimas
pesquisas e as preferências de cada usuário. Assim, rodando da rede ou instalado em cada
computador, todos compartilham as mesmas consultas.

O cache dos DBCs fica na pasta visível **`TabWon_parquet`**, ao lado do executável do TabWon (o
cache das versões anteriores, em `TabWon_configs\.cache_dbc`, é transferido sozinho), com o índice
`TabWon_Parquet.ini`; se um DBC mudar, o Parquet é refeito antes da próxima tabulação. Na mesma sessão,
a conferência de cada DBC é reaproveitada enquanto a data/hora e o tamanho não mudam. Com o TabWon
rodando da rede, um DBC convertido por um usuário já serve para todos. Com o TabWon instalado em
cada computador, cada máquina tem o seu cache. Um usuário sem permissão de gravação na pasta do
cache usa um cache próprio no computador (`%LOCALAPPDATA%\TabWon\cache_dbc`).

---

## 12. Telas

| | |
|---|---|
| **Tela inicial**<br>![Tela inicial](Prints/01.png) | **Seleção da tabulação**<br>![Seleção da tabulação](Prints/02.png) |
| **Criar gráfico**<br>![Criar gráfico](Prints/03.png) | **Funções**<br>![Funções](Prints/04.png) |
| **Estatística**<br>![Estatística](Prints/05.png) | **Conversor DBF ⟺ DBC**<br>![Conversor DBF ⟺ DBC](Prints/06.png) |
| **Consultor SQL**<br>![Consultor SQL](Prints/07.png) | **Editor de DEF**<br>![Editor de DEF](Prints/08.png) |
| **Configurações**<br>![Configurações](Prints/09.png) | **Tela inicial no modo escuro**<br>![Tela inicial no modo escuro](Prints/10.png) |
| **Consultas salvas (modo escuro)**<br>![Consultas salvas (modo escuro)](Prints/11.png) | **Detalhes da tabulação (modo escuro)**<br>![Detalhes da tabulação (modo escuro)](Prints/12.png) |
| **Últimas pesquisas (modo escuro)**<br>![Últimas pesquisas (modo escuro)](Prints/13.png) | **Editor de CNV (modo escuro)**<br>![Editor de CNV (modo escuro)](Prints/14.png) |
| **Análises cruzadas**<br>![Análises cruzadas](Prints/16.png) | **Consultas em lote**<br>![Consultas em lote](Prints/17.png) |

**Os 20 tipos de gráfico:**

![Tipos de gráfico](Prints/15.png)

Os dados das telas são de teste e não representam informações reais.

---

## 13. Como contribuir

* **Relatar problemas:** abra uma *issue* no repositório. No programa, o item
*⚙ → Relatório de problema* gera um ZIP com as informações técnicas, sem os dados.
* **Sugerir recursos:** abra uma *issue* explicando o uso e, se possível, um exemplo de DEF.
* **Enviar código:** faça um *fork*, crie um *branch*, faça as alterações e abra um
*pull request*. Consulte o [`dicionario_funcoes.md`](dicionario_funcoes.md) para se localizar
no código.
* **Traduções, paletas e ícones** também são contribuições bem-vindas (veja a
[seção 6](#6-arquivos-importantes-para-ler)).

Ao contribuir, você concorda que sua contribuição seja distribuída sob a GPL-3.0, mantendo a
autoria original do projeto conforme o [`AVISO.md`](AVISO.md).

---

## 14. Agradecimentos

* Ao **Ministério da Saúde** e ao **DATASUS**, pelo TabWin, pelos formatos DEF e CNV e pelas
bases públicas do SUS.
* Às comunidades de software livre, profissionais de saúde e colaboradores em geral para este
projeto.

<p align="center"><b>TabWon</b> — feito por quem tabula o SUS, para quem faz gestão no SUS.</p>
