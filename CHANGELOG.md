# Histórico de versões do TabWon

Todas as versões abaixo fazem parte da **fase de testes**. A lista também aparece dentro do
programa, em *⚙ → Novidades da versão*. Baixe somente das fontes oficiais:
<https://github.com/thiagusr/TabWon> e <https://tabwon.org>.

---

## 1.00.8 — 29/12/2026

- Comparar tabulações, na caixa abaixo de Salvar registros, com ícone próprio: com dois ou mais arquivos marcados, a mesma tabulação é feita em cada arquivo, separadamente, e o resultado é um XLSX com uma planilha por arquivo e, na última (Diferenças), as células diferentes destacadas, as linhas e colunas que faltam em algum arquivo e a lista das diferenças. Não pode ser marcada junto com Salvar registros.
- Ícone novo, comparar (uma balança), nos 20 modelos de ícones, na posição 99 de cada parte das folhas (3ª coluna da última linha). Quem criou um modelo próprio pode acrescentá-lo nessa posição; sem ele, a caixa aparece sem ícone.
- Na tabela de resultados, a linha TOTAL selecionada fica num tom mais forte do amarelo dela, como as linhas intercaladas ficam num tom mais escuro do azul da seleção.
- Compilação com as versões das bibliotecas fixadas em requisitos_compilacao.txt (numpy 2.5.5, pyarrow 26.0.1 e as demais da 1.00.7). O numpy 2.6.0, lançado em 28/12/2026, deixava o TabWon_tabulador.exe novo incompatível com a pasta TabWon_dependencias já instalada, e o TabWon fechava ao abrir com o erro "name 'issubdtype' is not defined".
- Ao abrir, o TabWon confere se o TabWon_tabulador.exe e a pasta TabWon_dependencias são da mesma compilação e, se não forem, explica o que fazer (extrair o zip Completo ou usar o instalador), em vez de fechar com um erro do Python.

---

## 1.00.7 — 13/12/2026

- Guias: as instâncias passaram a se chamar Guia 1, Guia 2, Guia 3…, e o botão Nova guia fica oculto quando o limite nas Configurações avançadas é 1.
- Quando as abas das guias não cabem na barra, aparece um único botão com o nome da guia atual, que abre a lista de todas as guias, com a atual marcada, para trocar de guia ou fechá-la.
- Com a janela reduzida, as guias ficam na mesma linha dos botões Baixados e Nova consulta (↵), sem quebrar para baixo.
- Calculadora na tela de resultados (botão antes de Buscar, com ícone próprio): digite os valores ou dê dois cliques numa célula para enviar o valor; tem %, ÷, ×, −, +, =, vírgula, limpar, apagar (Backspace), memória (MC, MR, M+ e M−) e copiar o valor, e só aparece na tela de resultados.
- Durante a tabulação aparece a frase "Tabulador de código aberto para dados do SUS.".
- A lista de Consultas salvas e o Gerenciar já abrem atualizados quando outro usuário salvou, editou ou excluiu uma consulta com o TabWon aberto.
- Ao selecionar mais de um Incremento com uma Coluna escolhida, a Coluna passa sozinha para "Não ativa".
- Os botões da barra da tela de resultados têm a mesma altura dos botões da tela de seleção, sem a pequena margem que sobrava embaixo.
- Os botões não usam mais o cursor de mãozinha.
- O ícone do TabWon aparece em todas as janelas (inclusive no Conversor DBF ⟺ DBC e no Gerenciar Consultas Salvas), na barra de tarefas e no Gerenciador de Tarefas do Windows: o ícone é aplicado a cada janela ao abrir, e o arquivo de ícone foi refeito no formato clássico, com todos os tamanhos.
- Enquanto o Conversor DBF ⟺ DBC está aberto, a janela principal fica bloqueada, como nas outras janelas de configuração.
- Na tabela de resultados, as células selecionadas mantêm as cores intercaladas das linhas, num tom de azul mais escuro nas linhas alternadas.
- Abertura rápida pela rede: com o TabWon numa pasta da rede, ele copia em segundo plano, sem avisar, as dependências do programa para uma pasta oculta do usuário (TabWon_dependencias) e passa a abrir por ela; atualizações, inclusões e exclusões na rede são reproduzidas sozinhas, e sem espaço em disco a cópia não é feita. Opção "Abertura rápida: copiar dependências para o computador do usuário" em Configurações avançadas → Geral, marcada por padrão.
- Cache Parquet com compressão Zstd nível 3 (TabWonDBC 2.3): arquivos cerca de um terço menores que os do Snappy, com leitura quase tão rápida. Em Configurações avançadas → Geral → Cache Parquet dá para escolher Zstd (níveis 1 a 22), Snappy, LZ4_RAW, Gzip (1, 6 ou 9) ou Brotli (0 a 11); o cache já existente continua válido.
- Zip em duas versões: Completo, com tudo, e Mini, bem menor, com tudo menos a pasta TabWon_dependencias, para atualizar uma pasta que já tem o TabWon.
- Compartilhar atalho, em Configurações avançadas → Geral: mostra o caminho completo da pasta do TabWon na rede e a letra da unidade mapeada e, com o nome ou o IP de outro computador, cria na Área de Trabalho do usuário escolhido o atalho TabWon com o ícone, o mapeamento da unidade (quando houver) e a cópia das dependências; no próximo logon do usuário, o atalho é refeito no próprio computador dele, na Área de Trabalho que ele usa.
- Configurações avançadas: o botão Salvar globalmente grava sem fechar a janela e mostra "Configurações salvas para todos os usuários"; o Fechar avisa quando há alterações não salvas; em Guias, só é possível digitar números.

---

## 1.00.6 — 10/12/2026

- Ao fechar o Conversor DBF ⟺ DBC, a lista de Arquivos da tela de seleção é atualizada sozinha com os DBC criados, renomeados ou excluídos, e os que estavam selecionados continuam selecionados.
- Consultas salvas com descrição (opcional, até 300 caracteres): ela aparece ao passar o mouse sobre a consulta nas listas (Consultas salvas, Gerenciar e Consultas em lote), abaixo da lista no Gerenciar e, em itálico, no aviso de quantos arquivos a consulta exige. A descrição é escrita ao salvar e pode ser alterada em Gerenciar → Editar.
- Tabela de resultados pelo teclado: as setas movem a célula selecionada (com Shift, aumentam a seleção; com Ctrl, vão até a borda), Home e End vão para a primeira e a última linha (com Ctrl, para a primeira e a última célula), e Page Up e Page Down rolam uma tela.
- Buscar na tabela (Ctrl+F) com as abas Pesquisa e Condicional. Na Condicional, escolha a coluna (ou todas), a condição (maior, maior ou igual, menor, menor ou igual, igual, diferente, entre ou contém o texto), o valor e a cor, e se destaca só as células que atendem ou a linha inteira. As regras ficam numa lista, para remover uma a uma ou todas, e "Limpar destaques" e "Subir destacados" também valem para elas.
- Destacar coluna: as janelas que criam colunas (Funções, Estatística, Operações e Adicionar coluna) têm a opção "Destacar coluna", desmarcada, que mostra o texto da coluna nova em outra cor (roxo, azul, verde…, também no modo escuro). Com o botão direito no nome da coluna, ou segurando o clique nele, dá para destacar ou remover o destaque; a letra da coluna fica colorida, e o destaque entra no superlog.
- Ao salvar o resultado em XLSX, as cores dos destaques (linhas da busca, regras condicionais e colunas destacadas) vão junto.
- Configurações avançadas: a janela abre com 750 px de altura (em telas mais baixas, com a maior altura que cabe).
- A lista de Consultas salvas abre 35 px mais larga e, quando há muitas consultas, 50 px mais alta; o campo Arquivo DEF ficou cerca de 20 px mais estreito.
- Buscar na tabela abre com 230 px de altura na aba Pesquisa (o botão Próximo fica ao lado do campo Buscar e o botão Fechar fica sempre visível) e cresce com uma animação suave ao clicar em Condicional (e diminui ao voltar).
- As colunas e células destacadas acompanham a rolagem da tabela sem atraso em relação às outras linhas.
- A barra de ferramentas da tela de resultados tem a mesma altura da barra da tela de seleção, e Exportar, Operações e Formatar não estão mais em negrito.
- Se o TabWon for encerrado sem ser fechado normalmente (falta de luz, por exemplo), ao abri-lo de novo aparece o aviso Consulta recuperada, que oferece reabrir onde parou: todas as instâncias que estavam tabuladas ou com uma seleção voltam, cada uma na sua instância, inclusive as que estavam atrás de outra aba, com os ajustes, gráficos e destaques. Ao fechar normalmente, o aviso não aparece.
- Instâncias: o botão Nova instância, ao lado de Baixados, abre outra consulta à parte no mesmo TabWon, sem abrir o programa de novo e sem fechar a atual (até 5 por padrão, de 1 a 9 nas Configurações avançadas). As abas Instância 01, Instância 02…, da mesma altura dos outros botões, trocam de uma para outra no mesmo lugar e tamanho, e o × de cada aba pergunta só se deseja fechar aquela instância. Ao fechar a janela, o TabWon pergunta se fecha só a instância atual ou todas, e em Fechar todas confirma antes.
- Consultas em lote, com uma planilha para cada consulta num só arquivo: as planilhas se chamam 01_Plan, 02_Plan…, o Índice tem só Nº, DBC e Planilha (com link para cada planilha), há um Comentário opcional de até 500 caracteres que aparece no alto do Índice, e o resumo final oferece abrir o arquivo.
- Consultas em lote: o aviso de que a consulta exige um número exato de arquivos não aparece mais no meio do lote quando cada DBC vira uma tabulação.
- Configurações avançadas → Geral: Exportar e Importar configurações num arquivo ZIP, para levar a outro computador ou outra instalação as configurações, as consultas salvas, as análises salvas, as últimas pesquisas e as preferências dos usuários (sem tabelas DBC, DBF ou Parquet). A importação junta as consultas e análises que ainda não existem e, antes, guarda uma cópia das configurações atuais.
- A tela de abertura mostra "Tabulador de Código Aberto para os dados do SUS".
- O Relatório de problema traz o tempo de abertura do TabWon (módulos, janela e total desde o início) e o tempo de carga das bibliotecas de dados, para ajudar a encontrar lentidões.
- Abertura mais rápida: a janela aparece antes de carregar as bibliotecas de dados (pandas, pyarrow e openpyxl), que passam a carregar em segundo plano; os ícones são recortados sem decodificar a folha inteira; e a limpeza e a migração do cache Parquet saíram da abertura.
- Tabulação mais rápida: os códigos de linha, coluna e seleções são convertidos pelo CNV uma vez para cada valor distinto, e não registro por registro.
- Pastas da rede sem permissão para excluir arquivos: uma trava antiga que não pode ser apagada não faz mais o TabWon esperar 15 segundos a cada gravação do índice do cache ou das consultas salvas.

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
