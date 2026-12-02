# Histórico de versões do TabWon

Todas as versões abaixo fazem parte da **fase de testes**. A lista também aparece dentro do
programa, em *⚙ → Novidades da versão*. Baixe somente das fontes oficiais:
<https://github.com/thiagusr/TabWon> e <https://tabwon.org>.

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
