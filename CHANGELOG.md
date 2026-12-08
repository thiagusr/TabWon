# Histórico de versões do TabWon

Todas as versões abaixo fazem parte da **fase de testes**. A lista também aparece dentro do
programa, em *⚙ → Novidades da versão*. Baixe somente das fontes oficiais:
<https://github.com/thiagusr/TabWon> e <https://tabwon.org>.

---

## 1.00.5 — 08/12/2026

- Busca nos resultados (Ctrl+F): a célula encontrada fica destacada e visível na hora, também ao rolar a tabela, e a busca só abre na tela de resultados; com Destacar linhas, a linha encontrada já aparece com a cor do destaque.
- Na tabela de resultados, o duplo clique não abre mais uma célula editável, e Ctrl+Shift+C (ou o botão direito) copia a seleção com os títulos das colunas.
- "Limpar seleções" com superlog carregado funciona em duas etapas: o 1º clique volta ao log original e mantém as seleções; o 2º limpa tudo.
- O cache Parquet dos DBC fica na pasta visível TabWon_parquet, ao lado do executável (o cache antigo é migrado sozinho), com o índice TabWon_Parquet.ini: nome e data/hora de cada DBC, data/hora da conversão e o Parquet correspondente. No Conversor DBF ⟺ DBC, a lista usa esse índice para mostrar na hora, com fundo verde, os DBC que já têm Parquet, e o botão "Parquet", na linha de Renomear, Excluir e Integridade, mostra o percentual e gera só os que faltam, de todos ou dos selecionados. A conferência completa de que o Parquet veio do mesmo DBC é feita na hora de tabular; se não for o mesmo, o DBC é convertido de novo antes.
- Últimas pesquisas: o TabWon guarda as 100 últimas tabulações de cada usuário (quantidade ajustável nas Configurações avançadas), com filtro por data, DEF ou consulta.
- Novo item de menu "Ver estrutura DBF", com ícone próprio: mostra nome, tipo, tamanho e decimais dos campos de um DBF ou DBC e exporta o CREATE TABLE em SQL padrão ou no formato de vários bancos de dados.
- Novo item de menu "Análises cruzadas", com ícone próprio, numa tela própria com o botão 🏠 para voltar ao TabWon: como no Access, liga campos de vários DBF arrastando um até o outro, gera o SQL, mostra o resultado e o salva em Excel, CSV ou texto com colunas alinhadas. O filtro é montado em "➕ Condição": tabela, campo, condição (igual, diferente, maior, menor, entre, contém, começa com, na lista, vazio…), valor e E/OU, inclusive pela quantidade (QTD) na contagem. O SQL fica num painel à direita, aberto e fechado pela faixa lateral, com o botão para copiá-lo; as análises podem ser salvas e reabertas, a lista Análises salvas tem as cores dos identificadores, e o botão Ligações tem ícone próprio.
- Consultas e análises salvas podem ser privadas (identificador Particular, visíveis só para quem criou e com fundo escuro nas listas), publicadas depois ou compartilhadas como cópia com outro usuário; o botão Renomear virou Editar.
- Configurações avançadas: nova aba "Itens dos usuários" para publicar, tornar privado, renomear ou excluir itens de qualquer usuário, e novas opções para os itens de menu, os itens privados, as pastas da rede e as últimas pesquisas.
- "Excluir minhas configurações" apaga também as últimas pesquisas e os itens privados do usuário; itens públicos e compartilhados são mantidos.
- O compilar.bat também compila o TabWonDBC, a partir de uma cópia e sem alterar a pasta original, e põe só o TabWonDBC.exe em TabWon_configs (o código não vai para o TabWon_compilado), pronto para o gerar_instalador.bat.
- Quando as seleções não deixam nenhum registro, a tabela aparece com zeros, como no TabWin, com o aviso "As seleções ativas não retornaram nenhum registro" e o link "Mais informações", que mostra o [Debug de Filtros] com o que conferir (o mesmo texto vai para o log). Uma vez por sessão, o TabWon também confere os DBC sem o cache Parquet: se o cache não correspondia ao DBC, ele é refeito sozinho e a tabulação continua.
- TabWonDBC 2.2.1: o pacote de compressão Snappier foi atualizado para a versão 1.3.3, que corrige um alerta de segurança, e a compilação não mostra mais avisos.
- Conversor DBF ⟺ DBC: o botão Cancelar aparece ao lado da barra de progresso durante as operações e não deixa arquivo parcial.
- Salvar resultado (Análises cruzadas e Consultor SQL) e exportar para XLSX: caracteres de controle vindos dos DBF não interrompem mais a gravação, que podia deixar a planilha só com os títulos, e o arquivo só é gravado quando está completo. Nas Análises cruzadas, Salvar resultado oferece Excel, CSV ou texto com as colunas alinhadas por espaços.
- Tabulação: quando a posição e o tamanho do CNV de um item do DEF passam do tamanho do campo (por exemplo, ano e mês guardados em campos vizinhos), o TabWon lê o trecho do registro como o TabWin, em vez de acusar que todos os registros têm códigos não classificados; se isso ainda acontecer, a mensagem mostra exemplos de valores do arquivo e de códigos do CNV.
- Consultas em lote, passo a passo: marque as consultas salvas; para logs e superlogs sem DBC gravado, escolha os DBC; defina se os DBC são juntados numa tabulação por consulta ou se cada DBC é uma consulta própria, com o seu log; grave em XLSX formatado com o log (um arquivo ou uma planilha para cada consulta), CSV sem o log ou TXT alinhado com o log, com os nomes 01_nome, 02_nome, 03_nome… e uma prévia dos arquivos antes de rodar. As tabulações rodam sem aparecer na tela, com um aviso centralizado para aguardar; ao terminar, o TabWon oferece abrir a pasta e volta a tela de seleção ao que era antes.
- Conversor DBF ⟺ DBC: a verificação de integridade confere, além do CRC e do tamanho do DBC, se o Parquet existe, se é do DBC atual e se tem o mesmo número de registros, e oferece Corrigir Parquet para criar ou refazer os que faltam ou não correspondem.
- compilar.bat: a compilação vai sempre para a pasta TabWon_compilado, um nível acima da pasta do projeto (ao lado do gerador do instalador), apagando antes o conteúdo antigo, mesmo quando é chamado por outro arquivo .bat.
- Menu ⚙ reorganizado em grupos (configurações e pesquisas; DEF, CNV e DBF ⟺ DBC; lote, análises, estrutura e Consultor SQL; relatório, atalhos, novidades, sobre e ajuda), com tecla de atalho Ctrl+Shift em todos os itens e Ctrl+Shift+M para abrir o menu; a janela Atalhos de teclado fica mais larga, com o conteúdo em colunas, e a janela Baixados não deixa clicar no que está atrás dela.
- O instalador e o zip portátil não trazem mais o TabWon_configs.ini: o TabWon cria o arquivo na primeira execução, se ele não existir, e quem só atualiza mantém as próprias configurações.
- Tela de abertura com fundo claro e um brilho dourado suave que passa na diagonal, do canto de baixo à esquerda para o de cima à direita, enquanto o TabWon carrega.
- Tabulação mais rápida com DBC na rede: na mesma sessão, a impressão digital de cada DBC e a conferência do Parquet são reaproveitadas enquanto a data/hora e o tamanho do DBC não mudam, sem reler o DBC a cada tabulação.
- Conversor DBF ⟺ DBC: a lista confia no TabWon_Parquet.ini e mostra na hora os DBC já convertidos, sem conferir arquivo por arquivo; DBC apagados saem do índice, e a correspondência entre DBC e Parquet continua conferida na hora de tabular.
- Análises cruzadas: painel do SQL aberto por padrão, mais largo e destacado, com a faixa lateral Ocultar SQL / Mostrar SQL e os botões Copiar, ⟲ Redefinir e ⤵ Aplicar no diagrama, que leva o SQL editado à mão para o desenho (com erro, avisa e mantém o SQL editado para corrigir; ao executar, só informa que o código SQL possui erro); ↶ desfazer e ↷ refazer valem para diagrama, SQL e condições.
- Análises cruzadas: na linha de opções, depois de Limite, ficam 🔗 Uniões, ▽ Condições (destacado quando há condições aplicadas) e ⊘ Limpar filtros, só com o ícone. ▽ Condições abre a lista das condições aplicadas, legíveis, para adicionar, editar (inclusive com duplo clique), excluir ou limpar todas, no lugar da linha de filtro, e campos de número não aceitam caracteres inválidos.

---

## 1.00.4 — 02/12/2026

- Colunas de incremento zeradas aparecem como no TabWin: o "Ignorar zerados" das colunas vale só para as categorias da variável de coluna.
- Conversor DBF ⟺ DBC: ao gerar o DBC, o TabWon já cria o cache Parquet, e a extensão segue as maiúsculas e minúsculas do arquivo original (dbf → dbc, DBF → DBC).
- As listas de arquivos DEF e de consultas salvas ficaram mais altas e coloridas por grupo (prefixo do nome do DEF e identificador da consulta), e acompanham a troca entre modo claro e escuro.
- No filtro das seleções, textos separados por ; (digitados ou colados) marcam vários itens de uma vez; o recurso e o separador podem ser alterados nas Configurações avançadas.
- Na tabela de resultados, é possível selecionar um trecho (arrastando, com Shift, pelos números das linhas ou pelas letras das colunas) e copiá-lo com Ctrl+C ou pelo botão direito, como texto tabulado.
- Modo Discriminar: campos sem valor aparecem como "(em branco)" e não interrompem mais a tabulação quando há também códigos inválidos.

---

## 1.00.3 — 26/11/2026

- Itens do DEF com tabela DBF (como TB_GRUPO.DBF) comparam o início do campo com o código da tabela, como o TabWin: o grupo 04 reúne os procedimentos 04xxxxxxxx.
- Itens do DEF com tabela DBF mostram "código - descrição" (ex.: 04 - Procedimentos cirúrgicos) na tabulação e nas seleções; logs que trazem só a descrição continuam funcionando.
- Editor de CNV: tabelas DBF abrem no mesmo editor, com o código junto da descrição; Salvar grava no formato de origem e Salvar como oferece DBF ou CNV.
- Editor de CNV: quebras de linha coladas na descrição são removidas, CNVs com linhas quebradas abrem sem travar e são consertados, e ao salvar o cabeçalho acompanha os sequenciais (com opção de renumerar lacunas).
- Editor de CNV: a lista de CNVs usados pelo DEF fica em ordem alfabética, e a lista de linhas mantém a posição de rolagem ao incluir ou alterar itens.
- O quadro do log na tela inicial mantém a posição de rolagem enquanto a consulta é montada.

---

## 1.00.2 — 23/11/2026

- CNVs no formato novo do TabWin (cabeçalho com N, descrições de até 100 caracteres e arquivos em UTF-8) agora são lidos, tabulados e editados corretamente. DEFs em UTF-8 também são lidos.
- Nova consulta: a Linha e a Coluna voltam selecionadas exatamente como na última tabulação.
- Os nomes das consultas salvas podem ter até 30 caracteres.
- Por padrão, arquivos XLSX e CSV não podem ser salvos na pasta do TabWon nem na pasta do TabWin; o TabWon sugere a pasta Downloads. A permissão pode ser dada em Configurações avançadas.
- Mais robustez com vários usuários na mesma pasta da rede: o cache dos DBCs e o histórico SQL toleram acessos simultâneos.
- Na versão compilada, o TabWon.exe confere se o usuário pode gravar na pasta do programa antes de abrir.
- Com uma Coluna ativa e mais de uma coluna no resultado, a tabela ganha a coluna Total tabulado (destacada), com a soma de cada linha. Ela pode ser ocultada em Detalhes ou no menu do botão direito.
- No resultado, um duplo clique numa célula permite selecionar e copiar parte do texto ou do valor, sem editar.
- CNVs: linhas com o mesmo número de categoria ficam numa só categoria, com a descrição da última linha, e as faixas de códigos também valem para códigos com espaços no fim, como no TabWin.
- Editor de CNV: a lista de CNVs do DEF mostra primeiro o nome no DEF e depois o arquivo; a coluna Comentário saiu da edição das linhas.
- No resultado, a primeira coluna também pode ser ordenada, clicando no título.
- Editor de CNV: os botões de ordenação alternam entre crescente e decrescente, e o novo botão Texto ordena pela descrição ignorando os números do início.

---

## 1.00.1 — 21/11/2026

- Pasta do TabWin: na primeira abertura, se não houver DEFs na pasta do TabWon, o programa pede a pasta do TabWin, que pode ser da rede.
- DEFs, consultas salvas, últimas pesquisas e preferências dos usuários ficam na pasta do TabWin, compartilhados por todos que a usam. A pasta pode ser trocada em Configurações avançadas.
- Os arquivos da linha A são procurados sempre no caminho escrito no DEF, sem diferenciar maiúsculas e minúsculas, e a lista de DEFs fica em ordem alfabética.
- Na versão compilada, o TabWon.exe mostra uma tela de carregamento enquanto o programa é preparado.

---

## 1.00.0 — 19/11/2026

- Cole um log ou superlog do TabWon ou do TabWin e a tabulação é montada automaticamente.
- Superlog: guarda todos os ajustes e gráficos e os refaz em novas tabulações, permitindo alterações mais complexas.
- Consultas salvas com identificador de equipe, gerenciador, cópias de segurança e execução em lote.
- Operações entre colunas (soma, subtração, multiplicação, divisão, porcentagem e datas), Funções (ƒ) e Estatística (Ø).
- Vários tipos de gráfico: barras, pizza, rosca, linhas, área, dispersão, Pareto, mapa de calor, boxplot, pirâmide, treemap, velocímetro e outros.
- Busca na tabela com destaque de linhas, zoom e troca das linhas pelas colunas.
- Exportação para XLSX e CSV, cópia com formatação, em texto ou imagem, e gravação dos registros em XLSX.
- Consultor SQL, editores de DEF e CNV e conversor DBF ⟺ DBC com teste de integridade.
- Leiaute mais limpo, em português, inglês e espanhol, com modos de cor claro, escuro e automático e várias paletas.
