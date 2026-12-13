# TabWon 1.00.7 — Referência das funções do código-fonte

Referência rápida das funções e classes do `TabWon.py`, na ordem em que aparecem no arquivo. Os números de linha valem para a versão 1.00.7, entregue em 13/12/2026; funções internas (definidas dentro de outras) não estão listadas.

## Visão geral

- **Arquivo único:** `TabWon.py` (Python 3, tkinter). Ponto de entrada no fim do arquivo: cria `tk.Tk()` e `TabWonApp(root)` e, quando a janela fica pronta, avisa o loader (`_avisar_loader`).
- **Dependências:** pandas, numpy, openpyxl, pyarrow, duckdb (Consultor SQL), matplotlib (gráficos), Pillow (logo/imagens), pywin32 opcional (área de transferência).
- **Pastas:** `TabWon_configs/` da pasta do TabWon (INI, paletas, .lng, ajuda, ícones, `TabWonDBC.exe` para conversão rápida), a pasta visível `TabWon_parquet/` ao lado do executável (cache Parquet dos DBCs) e `TabWon_configs/` da pasta do TabWin (consultas salvas, contextos das Análises cruzadas em `TabWon_analises.json`, histórico SQL, `.usuarios/` e `.backups_consultas/`). Quando a pasta do TabWin não é configurada, as duas são a mesma.
- **Pasta base:** `PASTA_SCRIPT` é a pasta do `TabWon.py` ou, no executável (PyInstaller), a pasta do `TabWon.exe`; quando o loader abre o tabulador pela cópia local (abertura rápida), a pasta da rede vem na variável `TABWON_PASTA_PROGRAMA` (`_pasta_do_programa`). DEFs, CNVs e `TabWon_configs` ficam sempre do lado de fora; dentro do .exe vão só o código e o `TabWon_icos.ico` (usado se o de fora faltar).
- **Pasta do TabWin:** `PASTA_TABWIN` é a pasta dos DEFs e CNVs, gravada em `[pastas] tabwin` do `TabWon_configs.ini` (vazia = pasta do TabWon). Nela, em `PASTA_DADOS` (`<pasta do TabWin>/TabWon_configs`), ficam as consultas salvas, as últimas pesquisas, os baixados e as preferências de cada usuário, compartilhados por todos que usam a mesma pasta. `_definir_pasta_tabwin` troca esses caminhos; na primeira abertura, `_pedir_pasta_tabwin` pergunta a pasta se não houver DEFs.
- **Loader:** na versão compilada, o `TabWon.exe` é o loader em C# (pasta `loader`), que mostra a tela de carregamento e abre o `TabWon_tabulador.exe` (gerado pelo PyInstaller). O tabulador avisa o loader por um evento do Windows cujo nome vem na variável `TABWON_LOADER_EVENTO`. Detalhes em `loader/README.md`.
- **Abertura rápida:** matplotlib (`_carregar_mpl`) e DuckDB (`_DuckDBSobDemanda`) só são importados no primeiro uso.
- **Ganchos no Tk:** o programa substitui `_options`, `_configure`, `cget`, `BaseWidget.__init__`, `title` e métodos de Treeview, Notebook, Combobox, Canvas e Listbox. A cadeia é **tradução → ícones → tema**: o texto passa pela tradução, depois pela troca de emoji/palavra por ícone (que consulta o texto original em português guardado em `_textos_orig`) e por fim pela troca de cores. Para acrescentar um gancho novo, siga o mesmo padrão: guarde a função anterior numa variável global e chame-a no fim.
- **Superlog:** cada ajuste do resultado vira um *ato* (`Ato=nome | chave=valor`). `_registrar_ajuste` grava o ato; `_aplicar_ato_silencioso` o reproduz chamando o `_ato_exec_*` correspondente.
- **Sem comentários no código:** por padrão do projeto, a documentação fica fora do arquivo (este documento e a Ajuda).

## Utilitários básicos

| Linha | Função | Descrição |
|---:|---|---|
| 41 | `_carregar_mpl()` | Carrega o matplotlib só na primeira vez que um gráfico é desenhado (abertura mais rápida). |
| 58 | `class _DuckDBSobDemanda` | Substituto do módulo duckdb que só o importa no primeiro uso (Consultor SQL e consultas Q). |
| 59 | `_DuckDBSobDemanda.__getattr__(nome)` | Importa o duckdb de verdade, troca a variável global e devolve o atributo pedido. |
| 68 | `_importar_pandas()` | Importa o pandas na primeira vez que ele é usado e troca o substituto pelo módulo. |
| 74 | `class _PandasSobDemanda` | Substituto do pandas que só importa a biblioteca quando algo dela é usado. |
| 75 | `_PandasSobDemanda.__getattr__(nome)` | Importa o pandas e devolve o atributo pedido. |
| 82 | `_importar_openpyxl()` | Importa as classes do openpyxl usadas no XLSX na primeira vez que são usadas. |
| 93 | `class _OpenpyxlSobDemanda` | Substituto de uma classe ou função do openpyxl, importada só quando chamada. |
| 94 | `_OpenpyxlSobDemanda.__init__(nome)` | Guarda o nome da classe ou função do openpyxl. |
| 97 | `_OpenpyxlSobDemanda.__call__(*args, **kwargs)` | Importa e chama a classe ou função real. |
| 100 | `_OpenpyxlSobDemanda.__getattr__(attr)` | Importa e devolve o atributo da classe real. |
| 112 | `_pre_carregar_modulos()` | Carrega pandas, pyarrow e openpyxl em segundo plano depois que a janela aparece e registra o tempo. |
| 135 | `_pasta_do_programa()` | Pasta do programa e se ele foi aberto pela cópia local: no executável aberto pela cópia, a pasta vem da variável TABWON_PASTA_PROGRAMA, que o loader define. |
| 156 | `_migrar_cache_antigo(antigo, novo)` | Move o cache Parquet das versões anteriores (`TabWon_configs/.cache_dbc`) para a pasta visível `TabWon_parquet`, juntando os índices se as duas existirem. |
| 240 | `_log(msg)` | Registra uma mensagem com data/hora no registro de eventos da sessão (usado no relatório de problema). |
| 247 | `_normalizar_texto(texto)` | Remove acentos, deixa minúsculo e apara espaços; base de todas as comparações de texto. |
| 253 | `_prefixo_alinhado(prefixo, widget)` | Completa um prefixo (S ▶, L ▶, Q ▶) com espaços até a mesma largura em pixels, para alinhar listas. |
| 271 | `centralizar(janela, parent)` | Centraliza uma janela sobre a janela-mãe (ou na tela) e a traz para frente. |
| 291 | `_bind_escape(janela)` | Faz a tecla Esc fechar a janela. |

## Motor de tema (cores claro/escuro)

| Linha | Função | Descrição |
|---:|---|---|
| 433 | `_para_hex(v)` | Converte qualquer cor do Tk (nome ou #rgb) em #rrggbb. |
| 451 | `_cor_heuristica(tipo, h)` | Calcula a cor equivalente no tema atual quando a cor não está na paleta (clareia/escurece por tipo de uso). |
| 465 | `_traduzir_cor(tipo, v)` | Troca uma cor 'de fábrica' pela cor correspondente da paleta/modo ativos. |
| 476 | `_tipo_opcao(k)` | Classifica uma opção de widget (bg, fg, select, highlight...) para saber como recolorir. |
| 483 | `_traduzir_dict(d)` | Aplica _traduzir_cor a todas as opções de cor de um dicionário de configuração. |
| 499 | `_cores_de(d)` | Extrai apenas as opções de cor de um dicionário de configuração. |
| 515 | `_options_tema(cnf, kw)` | Gancho no _options do Tk: traduz as cores antes de criar/configurar qualquer widget. |
| 523 | `_configure_tema(cmd, cnf, kw)` | Gancho no configure: guarda as cores originais pedidas e aplica as do tema. |
| 540 | `_opcoes_cor_widget(w)` | Lista as opções de cor que um widget aceita. |
| 549 | `_cor_bruta(w, opcao, valor)` | Lê o valor de uma opção diretamente no Tcl, sem passar pelos ganchos. |
| 554 | `_tematizar_widget(w, recolorir)` | Recolore um widget segundo o tema atual, guardando as cores originais. |
| 565 | `_bw_init_tema(master, widgetName, cnf, kw, extra)` | Gancho na criação de widgets: registra cores originais e tematiza na hora. |
| 574 | `_tv_tag_tema(tagname, option, **kw)` | Gancho em Treeview.tag_configure: traduz as cores das tags (zebra, destaques). |
| 582 | `_create_text_tema(*args, **kw)` | Gancho em Canvas.create_text: traduz a cor do texto. |
| 595 | `_canvas_create_tema(itemType, args, kw)` | Gancho na criação de itens de Canvas: registra e traduz cores. |
| 606 | `_canvas_delete_tema(*args)` | Gancho em Canvas.delete: limpa o registro de cores dos itens apagados. |
| 618 | `_lb_delete_tema(first, last)` | Gancho em Listbox.delete: limpa as cores registradas por item. |

## Multilíngue (i18n)

| Linha | Função | Descrição |
|---:|---|---|
| 2957 | `_i18n_desescapar(v)` | Converte \n, \t e aspas escapadas de um texto do .lng. |
| 2968 | `_ler_lng(caminho)` | Lê um arquivo .lng e devolve o dicionário CHAVE → texto. |
| 2993 | `_nome_idioma(caminho)` | Lê o nome exibido do idioma (Idioma_nome) no cabeçalho de um .lng. |
| 3007 | `_codigo_idioma(arquivo)` | Extrai o código (PTBR, ENUS...) do nome do arquivo .lng. |
| 3012 | `_i18n_definir(arquivo)` | Ativa um idioma: monta a tabela de tradução a partir do .lng e dos textos embutidos. |
| 3041 | `_i18n_nucleo(s)` | Traduz um texto exato ou um modelo com variáveis ({1}, {2}). |
| 3061 | `_i18n_um(s)` | Traduz um texto preservando prefixos (emoji, espaços) e sufixos. |
| 3076 | `_t(s)` | Função principal de tradução; aceita textos com várias linhas e usa cache. |
| 3093 | `_i18n_livre(w)` | Indica se um widget está marcado para não ser traduzido (ex.: tabelas de dados). |
| 3114 | `_cb_get_i18n()` | Gancho em Combobox.get: devolve o valor original (em português) do item escolhido. |
| 3120 | `_cb_set_i18n(value)` | Gancho em Combobox.set: mostra o texto traduzido guardando o original. |
| 3128 | `_cb_valores_i18n(d)` | Traduz a lista de valores de um Combobox mantendo o mapa para os originais. |
| 3144 | `_options_i18n(cnf, kw)` | Gancho no _options: traduz text, values e afins antes de chegar ao Tk. |
| 3165 | `_cget_i18n(key)` | Gancho no cget: devolve o texto original quando o widget mostra a tradução. |
| 3175 | `_wm_title_i18n(string)` | Gancho no title() das janelas: traduz o título. |
| 3185 | `_tv_heading_i18n(column, option, **kw)` | Gancho em Treeview.heading: traduz títulos de colunas. |
| 3192 | `_tv_insert_i18n(parent, index, iid, **kw)` | Gancho em Treeview.insert: traduz o texto dos itens (exceto em tabelas de dados). |
| 3203 | `_tv_item_i18n(item, option, **kw)` | Gancho em Treeview.item: traduz o texto ao alterar um item. |
| 3214 | `_nb_reg(child, kw)` | Registra o texto original de uma aba de Notebook e o traduz. |
| 3223 | `_nb_add_i18n(child, **kw)` | Gancho em Notebook.add. |
| 3227 | `_nb_insert_i18n(pos, child, **kw)` | Gancho em Notebook.insert. |
| 3231 | `_nb_tab_i18n(tab_id, option, **kw)` | Gancho em Notebook.tab. |
| 3251 | `_retraduzir(w)` | Percorre a árvore de widgets e reaplica a tradução (troca de idioma sem reiniciar). |
| 3283 | `_idiomas_disponiveis(cfg)` | Lista os idiomas liberados no INI cujos arquivos existem. |
| 3293 | `_idioma_efetivo(cfg, prefs)` | Decide o idioma do usuário (preferência pessoal ou padrão da instalação). |
| 3304 | `_arquivo_por_idioma(caminho)` | Escolhe a versão do arquivo no idioma ativo (ex.: TabWon_ajuda_ENUS.txt). |

## Ícones PNG, Baixados e Últimas pesquisas

| Linha | Função | Descrição |
|---:|---|---|
| 3373 | `_norm_txt_ic(v)` | Normaliza o texto de um botão para procurar o ícone pelo texto (Fechar, Cancelar...). |
| 3379 | `_icone_espaco()` | Cria a imagem transparente de 1 px que iguala a altura de botões sem ícone. |
| 3391 | `_icone_fixo(w, nome)` | Força um ícone específico em um widget (ex.: tipos de gráfico). |
| 3398 | `_eh_simbolo_ic(tok)` | Diz se um trecho de texto é um símbolo/emoji (candidato a virar ícone PNG). |
| 3407 | `_modelos_icones_achados()` | Lista os modelos de ícones existentes na pasta icones (pelos *_claro.png). |
| 3415 | `_modelos_icones_disponiveis(cfg)` | Lista os modelos liberados no INI que existem na pasta. |
| 3423 | `_modelo_icones_efetivo(cfg, prefs)` | Decide o modelo de ícones do usuário (preferência, padrão da instalação ou Emoji). |
| 3434 | `_definir_modelo_icones(modelo)` | Ativa um modelo de ícones (vazio = emoji). |
| 3438 | `class _FolhaPIL` | Folha de ícones aberta pelo PIL, de onde cada ícone é recortado sem decodificar a folha no Tk. |
| 3439 | `_FolhaPIL.__init__(caminho)` | Abre a folha PNG em RGBA. |
| 3443 | `_FolhaPIL.width()` | Largura da folha. |
| 3445 | `_FolhaPIL.height()` | Altura da folha. |
| 3447 | `_FolhaPIL.recortar(x, y, lado, altura)` | Recorta um ícone e devolve a imagem para o Tk. |
| 3451 | `_abrir_folha_png(caminho)` | Abre uma folha de ícones pelo PIL (ou pelo Tk, se o PIL faltar). |
| 3458 | `_recortar_folha(folha, x, y, lado)` | Recorta um ícone de uma folha aberta pelo PIL ou pelo Tk. |
| 3465 | `_folha_icones(modelo, escuro)` | Carrega (com cache) a folha PNG do modelo para o modo claro ou escuro. |
| 3478 | `_icone(nome, secao, modelo, escuro)` | Recorta e devolve um ícone de 24 px da folha (parte A, B ou C), com cache. |
| 3503 | `_icone_alerta(tipo)` | Devolve o ícone de 48 px de informação, aviso, erro ou pergunta. |
| 3524 | `_secao_cor(w, cor)` | Escolhe a parte da folha pela cor de fundo: A (neutro claro), B (escuro) ou C (colorido claro). |
| 3534 | `_secao_widget(w)` | Aplica _secao_cor à cor de fundo de um widget. |
| 3539 | `_icone_em_botao(btn, nome, texto)` | Transforma um botão em botão só com ícone (ou volta ao texto no modo Emoji). |
| 3561 | `_ic_aplicar_imagem(w)` | Coloca/retira a imagem automática de um widget, ajustando a largura em pixels. |
| 3599 | `_ic_cnf(d)` | Decide o ícone automático pelo texto (emoji no início/fim, seta sozinha, palavra como Fechar) ou espaçador. |
| 3656 | `_ic_menu(d)` | Troca o emoji dos itens de menu por ícone PNG. |
| 3670 | `_options_icones(cnf, kw)` | Gancho no _options que aplica a troca automática de emoji por ícone. |
| 3687 | `_bw_init_ic(*a, **k)` | Gancho na criação de widgets que aplica a imagem automática. |
| 3692 | `_configure_ic(cmd, cnf, kw)` | Gancho no configure que atualiza o ícone quando muda texto ou cor de fundo. |
| 3705 | `_cget_ic(key)` | Gancho no cget que devolve o texto original (com emoji) em vez do exibido. |
| 3725 | `_wm_title_ic(string)` | Gancho no title() que tira o emoji dos títulos das janelas quando há modelo de ícones. |
| 3735 | `_reaplicar_icones(raiz)` | Percorre as janelas e reaplica ícones (troca de modelo ou de modo de cor). |
| 3756 | `_vivo(w)` | Verifica se um widget ainda existe. |
| 3761 | `_arquivo_baixados()` | Caminho do JSON de arquivos baixados do usuário. |
| 3765 | `_ler_baixados()` | Lê a lista de arquivos salvos pelo TabWon. |
| 3773 | `_gravar_baixados(lista)` | Grava a lista de baixados (máximo 40). |
| 3782 | `_arquivo_recentes()` | Caminho do JSON de últimas pesquisas do usuário. |
| 3786 | `_ler_recentes()` | Lê as últimas pesquisas. |
| 3794 | `_gravar_recentes(lista)` | Grava as últimas pesquisas (máximo 10). |

## Paletas, tema e estilos ttk

| Linha | Função | Descrição |
|---:|---|---|
| 3803 | `_caminho_paleta(arquivo)` | Resolve o caminho de um arquivo de paleta de cores. |
| 3810 | `_ler_paleta(arquivo)` | Lê uma paleta (.ini de cores) com cache por data de modificação. |
| 3842 | `_sistema_escuro()` | Consulta o registro do Windows para saber se o sistema está em modo escuro. |
| 3854 | `_definir_tema(arquivo, modo)` | Ativa paleta e modo (claro, escuro, automático) no dicionário global de tema. |
| 3865 | `_retematizar(w)` | Recolore toda a árvore de widgets com o tema atual. |
| 3911 | `_cores_popdown()` | Cores de fundo, texto e seleção das listas suspensas no tema atual. |
| 3917 | `_recolorir_popdowns(root)` | Repinta as listas suspensas já abertas uma vez, para que acompanhem a troca entre claro e escuro. |
| 3935 | `_aplicar_estilos_ttk(root)` | Configura os estilos ttk (Treeview, Combobox, Notebook, Progressbar) com as cores do tema. |

## INI, consultas salvas e preferências do usuário

| Linha | Função | Descrição |
|---:|---|---|
| 3991 | `_ocultar_pasta(caminho)` | Marca uma pasta como oculta no Windows. |
| 4001 | `_ini_definir(texto, secao, chave, valor, comentario)` | Altera/insere uma chave numa seção do texto do INI, preservando comentários. |
| 4034 | `class _TravaConsultas` | Trava de arquivo para gravação simultânea do arquivo de consultas salvas. |
| 4035 | `_TravaConsultas.__init__(caminho, espera)` | Guarda o caminho da trava e o tempo máximo de espera. |
| 4038 | `_TravaConsultas.__enter__()` | Espera e cria o arquivo de trava (com PID e hora). |
| 4064 | `_TravaConsultas.__exit__(*a)` | Remove a trava. |
| 4075 | `_backup_consultas(forcar, manter)` | Copia o arquivo de consultas salvas para .backups_consultas (mantém as 40 últimas). |
| 4094 | `_ler_blocos_consultas()` | Lê o arquivo de consultas salvas e separa em blocos. |
| 4100 | `_anexar_consultas(texto)` | Acrescenta consultas ao arquivo com trava e backup. |
| 4110 | `_cor_entrada_consulta(entrada)` | Cor de uma consulta salva nas listas: a do identificador ou, se privada, fundo escuro com texto amarelo. |
| 4118 | `_colorir_lista_consultas(lb, entradas)` | Pinta as linhas de uma lista de consultas salvas com as cores dos identificadores e destaca as privadas. |
| 4136 | `_mesmo_usuario(a, b)` | Compara dois nomes de usuário do Windows sem diferenciar maiúsculas e minúsculas. |
| 4140 | `_meta_consulta(bloco)` | Lê o cabeçalho de uma consulta salva: nome (`identificacao:`), criador (`criador:`), dono quando privada (`privado:`) e descrição (`descricao:`). |
| 4155 | `_corpo_consulta(bloco)` | Devolve o texto da consulta salva sem as linhas de cabeçalho (nome, criador e privacidade). |
| 4162 | `_cabecalho_consulta(nome, privado, criador, dono, descricao)` | Monta o cabeçalho de uma consulta nova: nome, criador, o dono se privada e a descrição, se houver. |
| 4171 | `_remontar_consulta(bloco, nome, privado, dono, criador, descricao)` | Refaz o cabeçalho de uma consulta salva para renomear, publicar, torná-la privada ou mudar a descrição, mantendo o corpo. |
| 4186 | `_consulta_visivel(bloco, usuario)` | Diz se a consulta aparece para o usuário: as públicas para todos, as privadas só para o dono. |
| 4191 | `_nome_privado(nome)` | Troca o identificador do nome pelo identificador Particular. |
| 4195 | `_gravar_blocos_consultas(blocos)` | Regrava o arquivo de consultas salvas com trava e cópia de segurança. |
| 4205 | `_usuarios_conhecidos(incluir_eu)` | Lista os usuários que já usaram o TabWon na pasta (arquivos de `.usuarios`), com o nome de cada um. |
| 4226 | `_rotulo_usuario(us, nome)` | Texto de exibição de um usuário: "Nome (usuário)" ou só o usuário. |
| 4230 | `_contar_itens_privados_usuario(usuario)` | Conta as consultas e análises salvas privadas de um usuário. |
| 4240 | `_excluir_itens_privados_usuario(usuario)` | Apaga as consultas e análises salvas privadas de um usuário (usado em Excluir minhas configurações); públicos e cópias de outros ficam. |
| 4413 | `_pasta_downloads()` | Pasta Downloads do usuário (pelo Windows; se não houver, a pasta do usuário). |
| 4429 | `_formas_caminho(caminho)` | Formas normalizadas de um caminho (absoluto e real), para comparar unidades mapeadas e caminhos de rede. |
| 4437 | `_caminho_dentro(caminho, pasta)` | Diz se um caminho está dentro de uma pasta ou de uma subpasta dela. |
| 4444 | `_usuario_atual()` | Nome do usuário do Windows, limpo para nome de arquivo. |
| 4453 | `_arquivo_prefs()` | Caminho do INI de preferências do usuário. |
| 4456 | `_caminho_pasta_tabwin(valor)` | Converte o valor do INI no caminho da pasta do TabWin (vazio = pasta do TabWon; caminho relativo = a partir da pasta do TabWon). |
| 4463 | `_definir_pasta_tabwin(valor)` | Ativa a pasta do TabWin: troca `PASTA_TABWIN`, `PASTA_DADOS` e os caminhos das consultas salvas, das preferências, das cópias de segurança e do histórico SQL. |
| 4479 | `_contar_defs(pasta)` | Conta os arquivos DEF de uma pasta (-1 se não der para ler). |
| 4484 | `_pasta_gravavel(pasta)` | Testa se é possível gravar numa pasta (cria e apaga um arquivo de teste). |
| 4495 | `_gravar_pasta_tabwin_ini(valor)` | Grava a pasta do TabWin na seção [pastas] do TabWon_configs.ini. |
| 4506 | `_separador_valido(v)` | Valida o separador da marcação múltipla nas seleções (um caractere, sem letra, número, espaço ou #; padrão ;). |
| 4511 | `_ler_config_ini()` | Lê o TabWon_configs.ini (menu, consultas, organização, cores, idioma, ícones e pasta do TabWin), com padrões e migrações; na primeira execução, cria o arquivo com as configurações iniciais (o instalador não o grava). |
| 4745 | `_saudacao_por_horario(agora)` | Bom dia / Boa tarde / Boa noite. |
| 4753 | `_limpar_nome_usuario(nome)` | Limpa o nome digitado (uma linha, espaços simples, até 50 caracteres). |
| 4757 | `_ler_prefs_usuario()` | Lê as preferências do usuário (nome, paleta, modo, idioma, ícones, zoom...). |
| 4788 | `_gravar_prefs_usuario(prefs)` | Grava as preferências do usuário. |
| 4817 | `_excluir_prefs_usuario()` | Apaga o arquivo de preferências do usuário. |

## Dicas (tooltip) e diálogos

| Linha | Função | Descrição |
|---:|---|---|
| 4822 | `class Tooltip` | Dica flutuante exibida ao passar o mouse. |
| 4823 | `Tooltip.__init__(widget, texto, delay)` | Liga a dica a um widget. |
| 4831 | `Tooltip._enter(event)` | Agenda a exibição. |
| 4835 | `Tooltip._leave(event)` | Cancela/oculta. |
| 4837 | `Tooltip._cancel()` | Cancela o agendamento. |
| 4842 | `Tooltip._show()` | Cria a janelinha da dica posicionada perto do mouse, dentro da tela. |
| 4876 | `Tooltip._hide()` | Fecha a dica. |
| 4883 | `_adicionar_tooltip(widget, texto)` | Atalho para criar um Tooltip. |
| 4888 | `class _DicaFlutuante` | Dica flutuante usada nas listas: mostra um texto ao lado do item sob o mouse. |
| 4889 | `_DicaFlutuante.__init__(dono)` | Guarda o widget dono da dica. |
| 4892 | `_DicaFlutuante.mostrar(texto, x, y, esquerda)` | Mostra a dica na posição dada, sempre por cima e dentro da tela (vai para a esquerda quando não cabe). |
| 4915 | `_DicaFlutuante.esconder()` | Fecha a dica. |
| 4922 | `_dica_itens_lista(lb, texto_de)` | Liga a uma Listbox uma dica por item, com o texto devolvido por texto_de(índice). |
| 4954 | `_desc_escapar(s)` | Prepara a descrição da consulta para uma linha só do arquivo (limita a 300 caracteres e codifica as quebras de linha). |
| 4959 | `_desc_ler(s)` | Volta a descrição gravada ao texto original, com as quebras de linha. |
| 4973 | `_cond_numero(texto)` | Lê um número ou uma data como aparecem na tabela (1.234,5 · 10% · 31/12/2026); None quando não é número nem data. |
| 5000 | `_cond_casa(op, texto, v1, n1, n2)` | Diz se o valor exibido de uma célula atende à condição da regra condicional. |
| 5030 | `_janela_mae(parent)` | Descobre a janela que deve ser dona de um diálogo (a que tem foco/grab ou a guia ativa). |
| 5048 | `_dialogo(titulo, mensagem, botoes, icone, parent, padrao, cancelar, detalhe, cor_titulo)` | Diálogo próprio do TabWon (substitui messagebox), com ícone PNG, botões, detalhe e cor opcional do título. |
| 5135 | `_mb_substituto(nome)` | Cria as versões de showinfo/askyesno etc. que usam _dialogo. |

## Datas e formatação de valores

| Linha | Função | Descrição |
|---:|---|---|
| 5180 | `parse_data_qualquer(txt)` | Converte texto em data aceitando vários formatos (dd/mm/aaaa, aaaa-mm-dd, aaaamm...). |
| 5203 | `formatar_br(valor)` | Formata número no padrão brasileiro (1.234,5). |
| 5213 | `_formatar_numero(num, casas, milhar)` | Formata número com casas decimais e separador de milhar. |
| 5226 | `_formatar_valor(valor, formato)` | Formata um valor conforme o formato da coluna (número, moeda, %, data, texto). |
| 5268 | `_texto_planilha(v)` | Tira de um texto os caracteres de controle que o Excel não aceita. |
| 5274 | `_gravar_txt_alinhado(df, destino)` | Grava um resultado em texto com as colunas alinhadas por espaços (números à direita, datas em dd/mm/aaaa). |
| 5304 | `_gravar_df_arquivo(df, destino)` | Grava um resultado em XLSX, CSV ou TXT (colunas alinhadas) sem caracteres de controle, num arquivo provisório trocado só no fim. |
| 5333 | `_openpyxl_format(fmt)` | Converte o formato de coluna do TabWon em formato numérico do Excel. |
| 5358 | `_descricao_formato_legivel(fmt)` | Descreve um formato em texto (ex.: 'Moeda, 2 casas'). |
| 5379 | `carregar_imagem_com_fundo(img_path, max_h, bg_hex)` | Carrega uma imagem (logo) redimensionada e mesclada com a cor de fundo. |
| 5402 | `_ler_index_ini(caminho)` | Lê o índice do cache Parquet (TabWon_Parquet.ini) e devolve um dicionário por DBC. |

## Cache, DBC e CNV

| Linha | Função | Descrição |
|---:|---|---|
| 5420 | `_carregar_index()` | Lê o índice do cache de DBC (TabWon_Parquet.ini; o _index.json antigo é lido e migrado). |
| 5432 | `_texto_index_ini(index)` | Monta o texto do TabWon_Parquet.ini: por DBC, nome, data/hora e tamanho, hash, data/hora da conversão e o Parquet. |
| 5457 | `_salvar_index(index)` | Grava o TabWon_Parquet.ini de forma atômica e apaga o _index.json antigo. |
| 5477 | `_index_por_caminho(index)` | Índice do cache com os caminhos normalizados, para comparar sem diferença de maiúsculas e barras. |
| 5484 | `_registrar_varios_no_index(itens)` | Registra vários DBC no índice do cache numa única gravação, com trava. |
| 5498 | `_remover_do_index(dbcs)` | Retira do TabWon_Parquet.ini os DBC que não existem mais e apaga os Parquet que nenhum outro DBC usa. |
| 5519 | `_hash_rapido(caminho, chunk)` | Hash MD5 rápido (primeiro e último 1 MB) para identificar se um DBC mudou. |
| 5530 | `_limpar_orfaos(espera)` | Apaga Parquets sem DBC no índice e temporários antigos; com espera 0, não aguarda a trava (usado em segundo plano). |
| 5573 | `_codificacao_texto(caminho)` | Descobre a codificação de um DEF ou CNV: UTF-8 (com ou sem BOM) ou latin-1. |
| 5588 | `_limite_desc_cnv(cab)` | Tamanho máximo da descrição no CNV: 100 no formato novo (cabeçalho com N) e 50 no formato clássico. |
| 5593 | `_sequenciais_faltando(seqs, limite=16)` | Lista os primeiros sequenciais que faltam e conta o total, sem montar a faixa inteira (evita travar com números enormes). |
| 5604 | `_texto_uma_linha(v)` | Troca quebras de linha e tabulações por espaço, para que um texto colado não quebre a linha do CNV. |
| 5608 | `_coluna_codigos_cnv(linhas, largo)` | Coluna onde começam os códigos nas linhas do CNV (60 no formato clássico; detectada no formato novo). |
| 5621 | `_resolver_caminho(caminho, pasta_def)` | Encontra um arquivo citado no DEF (caminho absoluto, relativo ou só o nome). |
| 5637 | `_pasta_ci(pasta)` | Acha uma pasta sem diferenciar maiúsculas e minúsculas (útil em servidores de rede). |
| 5654 | `_arquivos_na_pasta(pasta, mascara)` | Lista os arquivos de uma pasta que batem com a máscara (* e ?), sem diferenciar maiúsculas e minúsculas. |
| 5672 | `_listar_arquivos_def(spec, pasta_def)` | Resolve a linha A do DEF: usa a pasta escrita no DEF e, só se ela não existir, procura na pasta do DEF e na pasta do TabWin. Não repete arquivos vistos por caminhos diferentes. |
| 5697 | `_dividir_spec(spec)` | Separa 'arquivo.cnv,posição' em caminho e posição. |
| 5702 | `_cnv_existe(spec)` | Verifica se o CNV de uma especificação existe. |
| 5710 | `_ler_dbf_estrutura(caminho)` | Lê uma tabela DBF inteira: cabeçalho, campos (nome, tipo, posição, tamanho), página de código e registros. |
| 5737 | `_ler_cabecalho_dbf(caminho)` | Lê só o cabeçalho de um DBF ou DBC (o do DBC não é compactado): campos, tipos, tamanhos, registros, data e codificação. |
| 5761 | `_tipo_sql_dbf(campo, dialeto)` | Converte o tipo de um campo DBF (C, N, D, L, M etc.) no tipo SQL do dialeto escolhido. |
| 5803 | `_ident_sql(nome, dialeto)` | Põe um identificador entre aspas, colchetes ou crases, conforme o dialeto SQL. |
| 5809 | `_sql_create_table(campos, tabela, dialeto, origem)` | Gera o CREATE TABLE de um DBF no formato escolhido (Ver estrutura DBF). |
| 5827 | `_pasta_de_rede(p)` | Diz se uma pasta é da rede (caminho UNC ou unidade mapeada), para a regra das Análises cruzadas. |
| 5840 | `_ler_dbf_dataframe(caminho)` | Lê os registros de um DBF num DataFrame (texto aparado, números, datas e lógicos), ignorando os excluídos. |
| 5884 | `_sql_analise(tabelas, ligacoes, opcoes)` | Monta o SQL das Análises cruzadas a partir das tabelas, ligações (tipos de junção) e campos marcados, com filtro, contagem (com condição de quantidade no HAVING), DISTINCT e limite. |
| 5957 | `_cond_literal(classe, valor)` | Converte o valor digitado numa condição em literal SQL: número (vírgula ou ponto), data dd/mm/aaaa ou texto entre aspas. |
| 5977 | `_cond_sql(ref, classe, op, v1, v2)` | Monta a expressão SQL de uma condição (igual, diferente, maior, entre, contém, começa, termina, na lista, vazio…). |
| 6002 | `_cond_juntar(atual, nova, conector)` | Junta uma condição às anteriores com AND ou OR, pondo parênteses quando misturam os dois. |
| 6012 | `_cond_ref(c)` | Referência SQL do campo de uma condição ("TABELA"."CAMPO") ou COUNT(*) para a quantidade. |
| 6017 | `_cond_expr(c)` | Expressão SQL de uma condição estruturada ou o texto de uma condição escrita à mão. |
| 6022 | `_condicoes_para_sql(conds)` | Transforma a lista de condições das Análises cruzadas no filtro (WHERE) e na condição de quantidade (HAVING). |
| 6041 | `_sql_nome(ident)` | Tira as aspas de um identificador SQL. |
| 6047 | `_sql_mascarar(texto)` | Esconde o que está entre aspas e entre parênteses, para achar palavras-chave do SQL só no nível de fora. |
| 6065 | `_sql_dividir(texto, padrao)` | Divide um trecho de SQL pelo padrão, sem cortar textos entre aspas nem parênteses. |
| 6074 | `_sql_dividir_logico(texto, so_and)` | Divide condições por AND/OR no nível de fora, mantendo o AND do BETWEEN. |
| 6087 | `_sql_tirar_parenteses(texto)` | Tira os parênteses que envolvem todo o trecho. |
| 6096 | `_sql_literal_valor(lit)` | Converte um literal SQL no valor como o usuário digita (data dd/mm/aaaa, número com vírgula, texto). |
| 6104 | `_sql_cond_simples(texto, tipos, qtd)` | Reconhece uma condição simples nos formatos que as Análises cruzadas geram e devolve a condição estruturada. |
| 6172 | `_sql_condicoes(texto, tipos, qtd)` | Converte um filtro SQL numa lista de condições com E/OU, quando a ordem de avaliação é a mesma; senão devolve None. |
| 6195 | `_condicoes_salvas(a, tipos)` | Lê as condições de uma análise salva; nas antigas, converte o filtro em SQL em condições ou o guarda como SQL escrito à mão. |
| 6212 | `_sql_para_desenho(sql, tipos)` | Lê um SELECT editado à mão e devolve tabelas, ligações (tipo de junção), campos marcados, contagem, sem repetidos, condições, limite e o que ficou de fora. |
| 6295 | `_ler_dbf_tabela(caminho)` | Devolve os nomes dos campos e os registros de uma tabela DBF. |
| 6300 | `_nova_estrutura_dbf(campos)` | Monta o cabeçalho de uma DBF nova com campos de texto (usado ao salvar um CNV como DBF). |
| 6317 | `_campos_dbf_edicao(estrutura, chave=None, desc=None)` | Escolhe o campo do código e o da descrição de uma DBF (os do DEF, ou o primeiro campo e o de descrição mais provável). |
| 6330 | `_ler_dbf_para_edicao(caminho, chave=None, desc=None)` | Abre uma tabela DBF no editor de CNV: cada registro vira uma linha com código e descrição. |
| 6342 | `_gravar_dbf_estrutura(caminho, estrutura, regs)` | Grava os registros numa DBF mantendo o cabeçalho e os campos originais (só a data e a contagem mudam). |
| 6361 | `_campos_do_dbc(caminho)` | Lê os nomes e tamanhos dos campos de um DBC sem descompactar os dados. |
| 6381 | `_expandir_codigo(p, n_chars, curto)` | Expande códigos e faixas do CNV (ex.: 01-05, A00-A09). |
| 6405 | `ler_cnv(spec)` | Lê e interpreta um CNV (ou DBF de-para) com cache: categorias, códigos, subtotais. Aceita o formato clássico e o novo do TabWin (cabeçalho com N, descrições de até 100 caracteres, UTF-8). Linhas com o mesmo número formam uma categoria com a descrição da última linha. Em tabela DBF, cada categoria vira "código - descrição" e o início do campo é comparado com o código. |
| 6536 | `parse_cnv(caminho_cnv)` | Atalho para ler_cnv devolvendo o mapa código → descrição. |
| 6542 | `_cnv_itens(spec)` | Lista as descrições do CNV na ordem do arquivo. |
| 6548 | `_cnv_rotulos_dos_codigos(spec, codigos)` | Descrições do CNV correspondentes a uma lista de códigos. |
| 6561 | `_por_valores_unicos(serie, funcao, minimo)` | Aplica uma conversão elemento a elemento só aos valores distintos e espalha o resultado (mesmo resultado, bem mais rápido em séries grandes). |
| 6579 | `_normalizar_codigos(serie, n_chars, pos)` | Normaliza códigos (posição, espaços, ".0", zeros à esquerda) uma vez por valor distinto. |
| 6583 | `_normalizar_codigos_direto(serie, n_chars, pos)` | Normalização de códigos aplicada a toda a série (usada pelos valores distintos). |
| 6596 | `aplicar_cnv(serie, caminho_cnv, pos)` | Troca os códigos de uma coluna pelas descrições do CNV (rápido, vetorizado). Nas faixas, códigos mais curtos são completados com espaços, como no TabWin. |
| 6647 | `_rotulos_validos_cnv(cnv)` | Conjunto das descrições válidas de um CNV. |
| 6658 | `_tratar_nao_classificados(serie, item, modo)` | Aplica a regra de não classificados (ignorar, incluir ou discriminar). |
| 6676 | `_resolver_descricoes_cnv(descs, spec)` | Converte descrições escolhidas em filtros nos códigos correspondentes. |
| 6728 | `_largura_cnv_item(item)` | Quantos caracteres o CNV de um item do DEF lê (largura da chave nos CNV com DBF); nenhum para CNV de faixas. |
| 6735 | `_campos_continuacao(item, campos)` | Lista os campos seguintes do registro que a leitura alcança quando posição + largura do CNV passam do tamanho do campo, como o TabWin faz. |
| 6752 | `_texto_bruto_campo(s, campo)` | Refaz o texto de largura fixa de um campo como está no registro: números à direita, texto à esquerda, datas aaaammdd e lógicos T/F. |
| 6770 | `_compor_bruto(df, campos)` | Junta o texto de largura fixa de campos vizinhos, montando o trecho do registro que o TabWin lê. |
| 6780 | `_campos_dos_dbcs(dbcs)` | Lê os campos (ordem, tipo e tamanho) do cabeçalho do primeiro DBC disponível. |
| 6788 | `_chave_continuacao(item)` | Chave (campo, posição, CNV) usada para reaproveitar a leitura de um item que avança sobre outros campos. |
| 6792 | `_mapa_continuacoes(itens, dbcs)` | Descobre os itens (linha, coluna e seleções) que precisam ler o registro além do próprio campo, ou campo numérico a partir de posição maior que 1. |
| 6812 | `_colunas_continuacoes(mapa)` | Campos extras que precisam ser lidos do DBC ou do Parquet para essas leituras. |
| 6816 | `_item_efetivo(item, mapa)` | Devolve o item apontando para a coluna montada com o trecho do registro, quando for o caso. |
| 6822 | `_montar_continuacoes(df, mapa)` | Acrescenta à tabela lida as colunas com o trecho do registro (sem alterar o cache). |
| 6828 | `_converter_serie(serie, item)` | Aplica o CNV ou a posição do item à série, calculando uma vez por valor distinto. |
| 6834 | `_converter_serie_direto(serie, item)` | Conversão pelo CNV ou posição aplicada a toda a série (usada pelos valores distintos). |
| 6841 | `_somar_sem_subtotais(df, subtotais)` | Soma uma coluna ignorando as linhas de subtotal. |
| 6853 | `_aplicar_subtotais(pivot, cnv)` | Insere as linhas de subtotal definidas no CNV. |

## Análise e edição de DEF/CNV

| Linha | Função | Descrição |
|---:|---|---|
| 6876 | `_arquivos_da_linha_a(padrao, pasta_def)` | Expande o padrão da linha A do DEF (com * e ?) na lista de DBCs (usa `_listar_arquivos_def`). |
| 6880 | `_validar_cnv_arquivo(caminho)` | Confere se um CNV pode ser lido e aponta o primeiro problema. |
| 6908 | `_analisar_def(texto, pasta_def)` | Analisa um DEF: arquivos, campos, CNVs, linhas repetidas; devolve problemas e sugestões. |
| 7020 | `_aplicar_unificacoes_def(texto, sugestoes)` | Une linhas L/C/S repetidas em uma linha X (sugestão do Analisar DEF). |
| 7037 | `_ler_cnv_para_edicao(caminho)` | Lê um CNV em estrutura editável (cabeçalho, formato, codificação e linhas) para o editor de CNV. |
| 7109 | `_montar_texto_cnv(cab, linhas, ncat)` | Monta o texto do CNV a partir do cabeçalho e das linhas editadas, no mesmo formato do original (clássico ou novo). |
| 7142 | `_validar_linhas_cnv(cab, linhas)` | Valida as linhas do CNV (códigos repetidos, tamanhos, sequenciais). |
| 7190 | `_aplicar_correcoes_def(texto, correcoes)` | Aplica no texto do DEF as correções aceitas na análise. |
| 7213 | `_problemas_linhas_cnv(cab, linhas)` | Lista os problemas de cada linha do CNV para destacar no editor. |
| 7276 | `_reunir_rotulos(pecas, rotulos)` | Reconstrói descrições que contêm vírgula quando vêm partidas em pedaços. |

## Consultor SQL e conversão log ⟺ SQL ⟺ DEF

| Linha | Função | Descrição |
|---:|---|---|
| 7312 | `_sql_sem_textos(sql, manter_identificadores)` | Retira strings e comentários do SQL para analisá-lo com segurança. |
| 7336 | `_validar_sql_leitura(sql)` | Garante que o SQL é só leitura (um único SELECT/WITH). |
| 7356 | `_sql_sintaxe_ok(sql)` | Confere só a sintaxe do SQL (sem ler as tabelas); falso quando o SQL tem erro de escrita. |
| 7369 | `_sql_sem_ponto_virgula(sql)` | Tira o ponto e vírgula final do SQL. |
| 7375 | `_nome_tabela_dbc(caminho, existentes)` | Cria um nome de tabela SQL válido e único a partir do nome do DBC. |
| 7385 | `_sql_ident(nome)` | Põe um identificador entre aspas duplas. |
| 7389 | `_sql_texto(v)` | Põe um texto entre aspas simples, escapando. |
| 7393 | `_sql_tabelas_usadas(sql, tabelas)` | Descobre quais tabelas (DBCs) o SQL usa. |
| 7402 | `_sql_tipo_duck(nome)` | Converte um nome de tipo em tipo do DuckDB. |
| 7407 | `_udf_cnv(valores, specs, posicoes)` | Função SQL que troca códigos por descrições de um CNV. |
| 7423 | `_udf_cnv_ordem(rotulos, specs)` | Função SQL que devolve a posição da descrição no CNV (ordem do CNV). |
| 7435 | `_sql_preparar_conexao(tabelas, cancelado, ao_converter)` | Abre o DuckDB, converte os DBCs para cache e registra tabelas e funções CNV. |
| 7464 | `_sql_valor(v, numerico)` | Formata um valor para o SQL (número ou texto). |
| 7474 | `_sql_lista_valores(valor)` | Separa uma lista de valores digitada. |
| 7479 | `_sql_coluna_expr(col)` | Monta a expressão SQL de uma coluna (campo, CNV, agregação, apelido). |
| 7492 | `_sql_coluna_valor(col)` | Expressão do valor de uma coluna (com ou sem CNV). |
| 7501 | `_sql_condicao(c, tipos)` | Monta uma condição WHERE (=, entre, contém, lista, faixa...). |
| 7532 | `_sql_de_modelo(modelo)` | Gera o SQL completo a partir dos passos do Consultor (arquivos, colunas, condições, ordem). |
| 7580 | `_ler_def_itens(caminho)` | Lê um DEF e devolve linhas, colunas, incrementos, seleções e DBCs. |
| 7618 | `_resolver_def_do_log(def_valor)` | Acha o DEF citado num log (caminho original ou pasta do TabWin). |
| 7625 | `_modelo_de_log(texto)` | Converte um log/consulta salva em passos do Consultor SQL. |
| 7692 | `_titulo_def_seguro(t)` | Limpa um título para usar em DEF. |
| 7697 | `_numero_br(v)` | Número em texto brasileiro, sem casas desnecessárias. |
| 7705 | `_faixas_para_condicao(c, dec)` | Converte faixas numéricas em condições para DEF/CNV. |
| 7730 | `_texto_cnv_faixas(titulo, cats)` | Gera o texto de um CNV de faixas. |
| 7738 | `_plano_def_de_modelo(modelo)` | Planeja um DEF (linhas e CNVs) a partir do que foi montado no Consultor. |
| 7815 | `_texto_def_do_plano(plano, caminhos_cnv)` | Gera o texto do DEF a partir do plano, substituindo os caminhos dos CNVs. |
| 7824 | `_log_de_modelo(modelo, def_path, selecoes_plano)` | Gera o log TabWon equivalente ao modelo do Consultor ('Virar consulta salva'). |
| 7877 | `_ler_sql_salvos()` | Lê o histórico de SQL. |
| 7893 | `_gravar_sql_salvos(itens)` | Grava o histórico de SQL. |
| 7910 | `_ler_analises()` | Lê as análises salvas das Análises cruzadas (`TabWon_analises.json`). |
| 7918 | `_gravar_analises(itens)` | Grava as análises salvas das Análises cruzadas com trava e troca atômica do arquivo. |
| 7932 | `_analise_visivel(a, usuario)` | Diz se uma análise salva aparece para o usuário (públicas para todos, privadas só para o dono). |
| 7936 | `_alterar_analises(funcao)` | Lê, altera e grava as análises salvas numa única operação travada. |
| 7944 | `_texto_consulta_sql(sql, tabelas, modelo)` | Monta o texto de uma consulta salva do tipo SQL (Q ▶). |
| 7952 | `_ler_consulta_sql(texto)` | Lê uma consulta salva do tipo SQL (SQL, tabelas e modelo). |

## Nomes de consultas salvas

| Linha | Função | Descrição |
|---:|---|---|
| 7971 | `_pedir_nome(pai, titulo, rotulo, inicial)` | Pequena janela para digitar um nome. |
| 8007 | `_normalizar_compressao(codec, nivel)` | Confere a compressão do cache Parquet lida do INI: aceita zstd, snappy, lz4 (ou lz4_raw), gzip e brotli e um nível válido para o codec; codec desconhecido volta ao padrão Zstd 3, e nível inválido volta ao padrão do codec. |
| 8017 | `_args_compressao()` | Monta os parâmetros `--compressao` e `--nivel` para o TabWonDBC, só quando o conversor encontrado é da versão 2.3 ou mais nova; com versões anteriores, não passa nada e o Parquet sai em Snappy. |
| 8026 | `_aplicar_cfg_org(cfg)` | Aplica as opções globais lidas do INI: identificadores, quantidade de últimas pesquisas e se é permitido salvar como privado. |
| 8039 | `_montar_nome_consulta(ident, nome)` | Junta identificador e nome ('Equipe A - Nome'). |
| 8046 | `_separar_nome_consulta(completo)` | Separa identificador e nome de uma consulta salva. |
| 8054 | `_campos_nome_consulta(pai, inicial, fonte, …, descricao)` | Campos de identificador, nome e, quando pedida, descrição, usados nas janelas de salvar e editar. |
| 8143 | `_pedir_nome_consulta(pai, titulo, inicial, retornar_privado, descricao)` | Janela para escolher identificador e nome de uma consulta; com descricao, pede também a descrição. |
| 8169 | `_nome_livre(nome, ocupados)` | Devolve o nome ou uma variação com (2), (3)… que não esteja em uso. |
| 8180 | `_compartilhar_consulta(bloco, usuarios)` | Cria uma cópia privada da consulta para cada usuário escolhido. |
| 8196 | `_escolher_usuarios(pai, titulo, texto, usuarios, multiplos)` | Janela para escolher um ou mais usuários conhecidos. |
| 8228 | `_escolher_identificador(pai, titulo, texto, idents)` | Janela para escolher o identificador ao publicar itens. |

## Distribuições e cálculos estatísticos

| Linha | Função | Descrição |
|---:|---|---|
| 8251 | `_betacf(a, b, x)` | Fração contínua da função beta incompleta (cálculo estatístico interno). |
| 8274 | `_betainc(a, b, x)` | Função beta incompleta regularizada. |
| 8283 | `_gammainc_q(a, x)` | Função gama incompleta superior regularizada. |
| 8304 | `_t_p_bicaudal(t, gl)` | Valor-p bicaudal da distribuição t. |
| 8309 | `_t_cdf(t, gl)` | Distribuição acumulada t. |
| 8314 | `_t_ppf(p, gl)` | Quantil da distribuição t (para intervalos de confiança). |
| 8325 | `_f_sf(f, d1, d2)` | Cauda superior da distribuição F (valor-p da regressão). |
| 8330 | `_chi2_sf(x, k)` | Cauda superior do qui-quadrado. |
| 8334 | `_beta_ppf(p, a, b)` | Quantil da distribuição beta (intervalo de credibilidade bayesiano). |
| 8344 | `_fmt_p(p)` | Formata um valor-p. |
| 8350 | `_fmt_n(v, casas)` | Formata um número para os relatórios estatísticos. |
| 8409 | `_calc_num(df, c)` | Converte uma coluna em número (texto inválido vira vazio). |
| 8413 | `_calcular_coluna(chave, df_sem, cols, params)` | Calcula as Funções (sequência, acumular, normalizar, indicador, ranking, variação...). |
| 8471 | `_total_calculo(formula, cols, tot, df_sem, destino)` | Calcula o TOTAL de uma coluna criada por função (soma, recálculo do indicador etc.). |
| 8560 | `_matriz_num(df, cols)` | Matriz numérica das colunas escolhidas. |
| 8566 | `_estat_linhas(tipo, M, params)` | Calcula as estatísticas por linha (médias, mediana, moda, quartis, desvio, IC...). |
| 8660 | `_priori_beta(a, b, modo)` | Define a priori beta da análise bayesiana. |
| 8675 | `_validar_estat(tipo, n_cols, params)` | Verifica se a estatística escolhida tem colunas e parâmetros suficientes. |
| 8702 | `_relatorio_correlacao(df, cols, metodo)` | Relatório de correlação de Pearson ou Spearman. |
| 8732 | `_regressao(df, cols)` | Regressão linear (mínimos quadrados) entre colunas. |
| 8757 | `_relatorio_regressao(df, cols)` | Relatório da regressão (coeficientes, R², valor-p). |
| 8782 | `_relatorio_teste(df, cols, params)` | Relatório dos testes t (pareado, Welch, uma amostra) e qui-quadrado. |
| 8853 | `_relatorio_bayes(df, cols, params, alfa, beta, saidas)` | Relatório da análise bayesiana de taxas. |

## Auxiliares de gráficos e superlog

| Linha | Função | Descrição |
|---:|---|---|
| 8879 | `_abreviar(s, n)` | Encurta um texto com reticências. |
| 8884 | `_rotular_x(ax, labels, limite, max_rotulos)` | Coloca rótulos no eixo X evitando excesso. |
| 8892 | `_rotular_y(ax, labels, limite, max_rotulos)` | Coloca rótulos no eixo Y evitando excesso. |
| 8900 | `_folga_rotulos(a)` | Abre espaço para rótulos e valores dentro do gráfico. |
| 8935 | `_estilizar_eixos(fig)` | Aplica o estilo padrão de eixos aos gráficos. |
| 8947 | `_legenda_topo(fig, ax, titulo, mostrar)` | Posiciona a legenda no topo do gráfico. |
| 8976 | `_unir_atos(*listas)` | Junta listas de ajustes (superlog) sem duplicar o trecho comum. |

## Cache Parquet, compressão DCL e conversor DBF ⟺ DBC

| Linha | Função | Descrição |
|---:|---|---|
| 9005 | `class _TravaArquivo` | Trava genérica de arquivo (cache de DBC) com tempo de vencimento. |
| 9006 | `_TravaArquivo.__init__(caminho, espera, vencida)` | Guarda caminho, espera e vencimento. |
| 9010 | `_TravaArquivo.tentar()` | Tenta criar a trava; remove travas vencidas. |
| 9032 | `_TravaArquivo.liberar()` | Remove a trava. |
| 9039 | `_TravaArquivo.__enter__()` | Espera até conseguir a trava. |
| 9048 | `_TravaArquivo.__exit__(*a)` | Libera a trava. |
| 9057 | `_info_cache(dbc_path)` | Dados que identificam um DBC no cache (nome do Parquet, data, tamanho e hash). Na mesma sessão, reaproveita o hash enquanto a data/hora e o tamanho do DBC não mudam. |
| 9080 | `_cache_valido(dbc_path)` | Devolve o Parquet em cache do DBC que este usuário consegue ler: primeiro o da pasta TabWon_parquet, depois o cache local; `None` se não houver. Lembra na sessão os Parquet já abertos com sucesso. |
| 9073 | `_legivel(caminho)` | Diz se o arquivo pode ser aberto para leitura pelo usuário atual (detecta "Acesso negado"). |
| 9095 | `_criar_pasta_lote()` | Cria a pasta temporária de conversão herdando as permissões da pasta do cache (na rede ou, se não der, no cache local). |
| 9107 | `_guardar_local(parquet_gerado, info)` | Guarda o Parquet convertido no cache local do usuário, quando o cache da rede não pode ser usado. |
| 9120 | `_registrar_no_index(dbc_path, info)` | Registra um DBC convertido no índice do cache. |
| 9132 | `_guardar_no_cache(dbc_path, parquet_gerado, info)` | Move o Parquet convertido para o cache da rede e registra no índice; se a rede recusar a gravação ou a leitura, guarda no cache local. |
| 9159 | `_colunas_existentes(parquet_path, colunas)` | Filtra as colunas pedidas que existem no Parquet, guardando o esquema na sessão para não reabrir o arquivo. |
| 9176 | `_ler_parquet(caminho, colunas)` | Lê só as colunas necessárias de um Parquet. |
| 9182 | `_rodar_conversor(args, cancelado, timeout)` | Executa o TabWonDBC.exe com tempo limite e cancelamento. |
| 9202 | `_converter_lotes(dbcs, infos, cancelado)` | Converte vários DBCs para Parquet em paralelo (lotes por núcleo). |
| 9239 | `_garantir_no_index(validos)` | Registra no TabWon_Parquet.ini os DBC que já têm um Parquet válido mas ainda não estão no índice (por exemplo, Parquet de versões anteriores). |
| 9256 | `_converter_para_cache(dbcs, cancelado, ao_iniciar)` | Garante que os DBCs estejam no cache, convertendo os que faltam. |
| 9298 | `_ler_dbc_com_cache(dbc_path, colunas)` | Lê um DBC (via cache Parquet; sem cache, usa leitura direta). |
| 9333 | `_dcl_comprimentos(rep)` | Expande a tabela de comprimentos do algoritmo PKWARE DCL (compressão DBC). |
| 9340 | `_dcl_codigos(rep)` | Gera os códigos Huffman do DCL. |
| 9357 | `class _LeitorBits` | Lê bits de um buffer (descompressão DCL). |
| 9360 | `_LeitorBits.__init__(dados, pos)` | Inicia o leitor. |
| 9363 | `_LeitorBits.bits(k)` | Lê k bits. |
| 9370 | `_LeitorBits.decod(tabela)` | Decodifica um símbolo Huffman. |
| 9379 | `_dcl_explodir(dados, inicio, ao_progresso)` | Descompacta dados DCL (DBC → DBF em Python). |
| 9405 | `class _EscritorBits` | Escreve bits num buffer (compressão DCL). |
| 9408 | `_EscritorBits.__init__()` | Inicia o escritor. |
| 9411 | `_EscritorBits.put(v, k)` | Escreve k bits. |
| 9416 | `_EscritorBits.huff(code, L)` | Escreve um código Huffman. |
| 9422 | `_EscritorBits.fim()` | Fecha o buffer. |
| 9427 | `_dcl_tabelas_codificacao()` | Tabelas de codificação do DCL. |
| 9445 | `_dcl_implodir(dados, ao_progresso)` | Compacta dados com DCL (DBF → DBC em Python). |
| 9494 | `_cabecalho_dbase(caminho)` | Lê o cabeçalho de um DBF (registros, tamanho do cabeçalho e do registro). |
| 9503 | `_versao_arquivo_exe(caminho)` | Lê a versão de um .exe no Windows. |
| 9531 | `_info_conversor()` | Descobre o TabWonDBC.exe, sua versão e recursos. |
| 9553 | `_descricao_conversor()` | Texto 'Motor: TabWonDBC x.y' exibido no conversor. |
| 9563 | `_conversor_tem_dbf()` | Diz se o conversor sabe converter DBF ⟺ DBC. |
| 9568 | `_conversor_tem_teste()` | Diz se o conversor sabe testar CRC. |
| 9573 | `_conferir_parquet(dbc_path, registros)` | Confere o Parquet de um DBC: se existe, se é da versão atual do DBC (nome com data, tamanho e hash) e se tem o mesmo número de registros. |
| 9596 | `_descartar_parquet(dbc_path)` | Apaga o Parquet atual de um DBC e esquece as conferências guardadas na sessão, para que seja gerado de novo. |
| 9607 | `_testar_dbc(caminho, cancelado, ao_progresso)` | Testa a integridade de um DBC (CRC e tamanho). |
| 9657 | `_converter_dbf_dbc_python(origem, destino, para, ao_progresso)` | Conversão DBF ⟺ DBC em Python puro (alternativa lenta). |
| 9685 | `_acertar_caixa_nome(caminho)` | Garante que o arquivo gravado tenha exatamente as maiúsculas e minúsculas pedidas no nome (ex.: .dbc ou .DBC). |
| 9699 | `_converter_dbf_dbc(origem, destino, para, cancelado, ao_progresso)` | Converte DBF ⟺ DBC usando o TabWonDBC.exe (ou Python). |
| 9738 | `_dividir_caminho_a(c)` | Separa pasta e padrão de nome da linha A do DEF. |
| 9745 | `_regras_pastas_defs()` | Lê as pastas e padrões de nome de todos os DEFs da pasta do TabWin (para o conversor). |
| 9779 | `_caminho_local(pasta)` | Normaliza o caminho de uma pasta. |
| 9784 | `_prefixos_para(regras, ext)` | Prefixos de nome esperados para uma extensão numa pasta. |
| 9789 | `_nome_valido(stem)` | Verifica se o nome do arquivo tem só caracteres aceitos. |
| 9794 | `_nome_conforme(stem, prefixos)` | Verifica se o nome segue o padrão da pasta (arquivos em laranja no conversor). |
| 9802 | `_tam_legivel(n)` | Tamanho de arquivo legível (KB, MB, GB). |
| 9810 | `_manutencao_cache()` | Migra o cache antigo, se houver, e limpa o cache Parquet em segundo plano, sem esperar trava. |
| 9830 | `_copia_local_ativada()` | Lê [abertura] copialocal do TabWon_configs.ini (padrão ligado). |
| 9839 | `_ler_texto_curto(caminho)` | Lê o começo de um arquivo pequeno de controle (marca, bloqueio); None se não existir. |
| 9845 | `_gravar_texto_atomico(caminho, dados)` | Grava bytes num temporário e troca pelo arquivo final de uma vez. |
| 9857 | `_listar_dependencias(pasta)` | Lista o TabWon_tabulador.exe e os arquivos da TabWon_dependencias com tamanho e data em milissegundos (base da lista TabWon_dependencias.lista). |
| 9877 | `_mesmo_arquivo(caminho, tamanho, ms)` | Diz se o arquivo existe com o mesmo tamanho e a mesma data. |
| 9883 | `class _CopiaInterrompida` | Exceção usada para interromper a cópia das dependências quando o usuário cancela o Compartilhar atalho. |
| 9887 | `_copiar_sem_pressa(origem, destino, limitar, avancar, cancelado)` | Copia em blocos de 1 MB; pela rede, limita a velocidade para não disputar com o uso do TabWon; informa o progresso e para se a cópia for cancelada. |
| 9902 | `_apagar_copia_local(pasta)` | Tira a marca de pronta e apaga uma cópia local, só se nenhuma parte estiver em uso (renomeia antes). |
| 9912 | `_remover_copias_locais(base, manter)` | Apaga as cópias locais antigas, menos a indicada e a que está em uso. |
| 9926 | `_prioridade_baixa()` | Põe a thread atual em segundo plano no Windows (CPU e disco com prioridade baixa). |
| 9936 | `_lista_das_dependencias()` | Lista os arquivos das dependências (caminho, tamanho e data), regrava a `TabWon_dependencias.lista` quando ela muda e devolve também a identificação da versão (16 primeiros caracteres do SHA-256 da lista). |
| 9947 | `_copia_pronta(base, ident)` | Diz se a cópia das dependências com essa identificação já está completa na pasta, conferindo a marca de pronta. |
| 9951 | `_bytes_faltando(base, ident, itens)` | Soma o tamanho dos arquivos que ainda faltam ou estão diferentes na cópia, para conferir o espaço em disco antes de copiar. |
| 9956 | `_travar_copia(base)` | Cria o arquivo de trava da cópia, para que duas cópias não aconteçam ao mesmo tempo na mesma pasta; uma trava com mais de uma hora é considerada abandonada e refeita. |
| 9968 | `_destravar_copia(base, fd)` | Fecha e apaga o arquivo de trava da cópia. |
| 9975 | `_espelhar_dependencias(base, itens, ident, limitar, extras, avancar, cancelado)` | Espelha as dependências na pasta da cópia: reaproveita a cópia anterior e as pastas extras, copia só o que mudou (com arquivo temporário e data original), apaga o que não existe mais e grava a marca de pronta por último. Devolve `None` se a origem mudou durante a cópia. |
| 10024 | `_sincronizar_copia_local()` | Abertura rápida: com o TabWon na rede, atualiza a lista das dependências, confere o espaço em disco e espelha o programa numa pasta oculta do usuário (com `_espelhar_dependencias`), reaproveitando a cópia anterior. |
| 10050 | `_copiar_dependencias_para(base, avancar, cancelado, ao_medir)` | Copia as dependências para outra pasta (usada pelo Compartilhar atalho no computador alvo), aproveitando a cópia deste computador quando ela está pronta; devolve ok, pronta, espaco, ocupada ou mudou. |
| 10068 | `_wnet_conexao(unidade)` | No Windows, devolve o caminho de rede (UNC) de uma letra de unidade mapeada, ou `None`. |
| 10083 | `_local_na_rede(pasta)` | Devolve o caminho completo de rede (UNC) da pasta do TabWon, a letra da unidade mapeada que leva até ela e a raiz desse mapeamento; procura a letra também quando o TabWon foi aberto pelo caminho UNC. |
| 10110 | `_raiz_c_remota(host)` | Monta o caminho do compartilhamento administrativo `C$` do computador alvo. |
| 10114 | `_host_valido(host)` | Limpa e confere o nome ou IP digitado no Compartilhar atalho; devolve texto vazio se for inválido. |
| 10119 | `_usuarios_remotos(host)` | Lista os usuários do computador alvo pela pasta Users, sem as contas do sistema, com a data de uso mais recente primeiro. |
| 10138 | `_areas_de_trabalho(perfil)` | Lista as Áreas de Trabalho possíveis do perfil do usuário alvo (a do OneDrive, quando existir, e a Desktop comum), da usada mais recentemente para a menos usada; o Compartilhar atalho grava o atalho em todas elas, para ele aparecer qualquer que seja a Área de Trabalho em uso. |
| 10156 | `_pasta_gravavel_remota(pasta)` | Testa se dá para gravar na pasta do computador alvo, criando e apagando um arquivo temporário. |
| 10165 | `_criar_atalho_lnk(arquivo, alvo, pasta_trabalho, icone, descricao)` | Cria um atalho `.lnk` do Windows pelo PowerShell (WScript.Shell), sem abrir janela; gera erro se o atalho não for criado. |
| 10180 | `_script_logon(letra, raiz, alvo, pasta_trabalho, descricao)` | Gera o script que o Compartilhar atalho grava na Inicialização do usuário alvo: no logon, mapeia a unidade de rede (se ainda não existir) e refaz o atalho TabWon no próprio computador, pelo PowerShell, na Área de Trabalho em uso e com o ícone do `TabWon.exe` (ou, se ele não estiver acessível, o copiado para `%LOCALAPPDATA%\TabWon`), apagando as cópias das outras Áreas de Trabalho; depois se apaga (com mapeamento, só quando a unidade já existe). |
| 10204 | `_copia_local_em_segundo_plano()` | Espera alguns segundos depois da abertura e roda a sincronização da cópia local, sem avisar. |
| 10211 | `_tarefas_depois_de_abrir()` | Tarefas em segundo plano depois da abertura: pré-carga dos módulos e manutenção do cache. |

## Tipos de coluna, datas e calendário

| Linha | Função | Descrição |
|---:|---|---|
| 10218 | `_letra_coluna(n)` | Letra de coluna estilo Excel (A, B, ..., AA). |
| 10226 | `_tipo_coluna_serie(serie)` | Detecta se uma coluna é número, data ou texto. |
| 10249 | `_inferir_tipos_df(df)` | Detecta os tipos de todas as colunas. |
| 10253 | `_serie_para_data(s)` | Converte uma coluna em datas. |
| 10261 | `_converter_valor_num(v)` | Converte texto (formato brasileiro ou não) em número. |
| 10273 | `_validar_valores_para_tipo(valores, tipo)` | Confere se os valores servem para o tipo escolhido. |
| 10289 | `_aplicar_shift_data(d, qtd, unidade)` | Soma dias, meses ou anos a uma data. |
| 10305 | `_formatar_hhmmss(segundos)` | Segundos em hh:mm:ss. |
| 10310 | `_hex_para_rgb(hex_cor)` | Cor #rrggbb em tupla RGB. |
| 10315 | `abrir_calendario(parent, entry, formato)` | Calendário para escolher uma data num campo. |

## Painéis reutilizáveis

| Linha | Função | Descrição |
|---:|---|---|
| 10360 | `class FormatadorFrame` | Painel reutilizável para escolher formato de coluna (número, moeda, %, data, texto, autoincremento). |
| 10361 | `FormatadorFrame.__init__(master, fmt_inicial, titulo, tipos_permitidos, permitir_porcento, permitir_modo, modo_inicial, travar_porcentagem, travar_data)` | Monta os controles conforme os tipos permitidos. |
| 10441 | `FormatadorFrame._validar_numero_digitado(proposto)` | Aceita só números no campo de casas/valor. |
| 10445 | `FormatadorFrame._carregar(fmt)` | Preenche os controles com um formato existente. |
| 10465 | `FormatadorFrame._limpar_widgets_l1()` | Esconde os controles da primeira linha. |
| 10470 | `FormatadorFrame._atualizar_habilitacao_autoinc()` | Habilita/desabilita as opções de autoincremento. |
| 10481 | `FormatadorFrame._atualizar()` | Mostra os controles adequados ao tipo escolhido. |
| 10531 | `FormatadorFrame.get_formato()` | Devolve o formato escolhido como dicionário (e valida). |
| 10575 | `class ProgressPanel` | Tela de progresso da tabulação. |
| 10586 | `ProgressPanel.__init__(parent_frame, root, on_cancelar)` | Cobre a tela com logo, barra animada, frases, tempo e Cancelar. |
| 10628 | `ProgressPanel.atualizar_tempo()` | Atualiza o tempo decorrido a cada segundo. |
| 10634 | `ProgressPanel.atualizar_frase()` | Troca a frase de status periodicamente. |
| 10643 | `ProgressPanel.cancelar_imediato()` | Cancela o processamento. |
| 10649 | `ProgressPanel.close()` | Fecha a tela de progresso. |

## Leitura de log, superlog e treemap

| Linha | Função | Descrição |
|---:|---|---|
| 10656 | `_round_rect(canvas, x1, y1, x2, y2, r, **kwargs)` | Desenha retângulo arredondado num Canvas. |
| 10665 | `_parse_log_tabwin(texto, nomes_selecoes)` | Lê um log (TabWon ou TabWin): DEF, opções, seleções, arquivos e ajustes. |
| 10742 | `_parse_kv(valor)` | Lê os parâmetros chave=valor de um ato do superlog. |
| 10756 | `_parse_ato(linha)` | Separa um ato do superlog em nome e parâmetros. |
| 10858 | `_treemap_retangulos(valores, x, y, w, h)` | Calcula os retângulos do treemap (algoritmo squarified). |

## TabWonApp — inicialização, desfazer e superlog

| Linha | Função | Descrição |
|---:|---|---|
| 10899 | `class TabWonApp` | Classe principal: monta a janela, guarda o estado da consulta e implementa todas as telas. |
| 10900 | `TabWonApp.__init__(root, numero)` | Lê INI e preferências (ou usa os da guia já aberta), ativa tema, idioma e ícones, cria a interface, atalhos, sessão e estado inicial. |
| 11058 | `TabWonApp._atualizar_visual_dbcs()` | Mostra no título de Arquivos quando a escolha de DBCs está travada pelo log. |
| 11074 | `TabWonApp._travar_listbox_dbcs(lb)` | Bloqueia cliques na lista de DBCs quando a quantidade é exigida pelo log. |
| 11085 | `TabWonApp._recarregar_lista_dbcs()` | Relê os arquivos da linha A do DEF e atualiza a lista Arquivos, mantendo os selecionados. |
| 11125 | `TabWonApp._dbcs_todos()` | Seleciona todos os DBCs. |
| 11131 | `TabWonApp._dbcs_limpar()` | Desmarca todos os DBCs. |
| 11137 | `TabWonApp._qtd_dbcs_tabulados()` | Quantos arquivos o log atual usou. |
| 11151 | `TabWonApp._iniciar_sessao()` | Cria a sessão desta guia (grupo do processo, número e trava), inicia a gravação periódica e, na primeira guia, confere se há consulta para recuperar. |
| 11175 | `TabWonApp._estado_para_sessao()` | Monta o estado para a sessão: o log do resultado com ajustes, gráficos, condicionais e destaques, ou a seleção (em andamento quando há DEF escolhido). |
| 11201 | `TabWonApp._gravar_sessao(forcar)` | Grava o estado da sessão quando ele mudou (ou sempre, com forcar). |
| 11216 | `TabWonApp._ciclo_sessao()` | Grava a sessão a cada 3 segundos. |
| 11224 | `TabWonApp._encerrar_sessao()` | No fechamento normal, solta a trava e apaga os arquivos da sessão. |
| 11231 | `TabWonApp._membros_instancias()` | Guias abertas neste TabWon, com número e aplicação, em ordem. |
| 11242 | `TabWonApp._rotulo_instancia(n, curto)` | Texto da aba: "Guia 1". |
| 11245 | `TabWonApp._montar_barra_instancias(pai, ref_baixados, ref_alt)` | Cria a barra de guias (abas e botão Nova guia) numa barra de ferramentas, à esquerda de Baixados. |
| 11254 | `TabWonApp._largura_abas_guias(membros)` | Largura que as abas das guias ocupariam na barra. |
| 11262 | `TabWonApp._largura_livre_barra(fr)` | Espaço livre na linha da barra para as guias, descontando os outros botões. |
| 11275 | `TabWonApp._barra_instancias_curta(fr, membros)` | Diz se as abas das guias não cabem na linha da barra e devem virar um único botão com a lista das guias. |
| 11282 | `TabWonApp._reavaliar_barra_instancias(fr)` | Refaz a barra de guias quando a largura disponível muda. |
| 11291 | `TabWonApp._posicionar_barra_instancias(fr)` | Posiciona a barra de guias à esquerda de Baixados (ou do botão vizinho quando Baixados está oculto), na mesma linha do botão Nova consulta (↵). |
| 11304 | `TabWonApp._menu_guias(botao, membros)` | Lista de todas as guias, com a atual marcada, para trocar de guia ou fechar a atual (usada quando as abas não cabem). |
| 11322 | `TabWonApp._preencher_barra_instancias(fr, membros)` | Desenha as abas (só com 2 ou mais guias, da mesma altura dos botões) com o × de cada uma ou, quando não cabem, um único botão que abre a lista das guias; e o botão Nova guia, oculto quando o limite é 1. |
| 11382 | `TabWonApp._atualizar_barras_instancias(forcar)` | Atualiza as barras de guias das telas e o título da janela. |
| 11400 | `TabWonApp._nova_instancia()` | Abre a próxima guia livre, respeitando o limite das Configurações avançadas (padrão 5). |
| 11413 | `TabWonApp._abrir_instancia(numero, estado, mostrar)` | Cria a guia de número dado no mesmo TabWon (janela própria), opcionalmente restaurando um estado recuperado, e a mostra no lugar da atual. |
| 11441 | `TabWonApp._app_da_instancia(numero)` | Aplicação da guia de número dado. |
| 11446 | `TabWonApp._ativar_instancia(numero)` | Mostra outra guia no mesmo lugar e tamanho e esconde a atual. |
| 11451 | `TabWonApp._fechar_instancia(numero)` | Pelo × da aba, pergunta só se deseja fechar aquela guia e a fecha. |
| 11459 | `TabWonApp._fechar_sem_perguntar()` | Fecha esta guia sem confirmação; se houver outras, mostra a vizinha no lugar; se era a última, encerra o TabWon. |
| 11475 | `TabWonApp._fechar_todas_instancias()` | Encerra as sessões de todas as guias e fecha o TabWon. |
| 11483 | `TabWonApp._verificar_recuperacao()` | Ao abrir, procura sessões encerradas sem fechar com consulta em andamento e limpa as antigas. |
| 11507 | `TabWonApp._oferecer_recuperacao(orfas)` | Mostra o aviso Consulta recuperada e, em Sim, reabre todas as guias tabuladas ou com seleção, cada uma no seu número. |
| 11534 | `TabWonApp._restaurar_estado_sessao(est)` | Aplica o estado recuperado: refaz a seleção e, se estava no resultado, agenda a nova tabulação. |
| 11563 | `TabWonApp._executar_recuperacao()` | Tabula de novo a consulta recuperada e reaplica as condicionais e os destaques. |
| 11595 | `TabWonApp._suspender_atalhos()` | Guarda e desliga os atalhos desta guia (usado pelas Análises cruzadas). |
| 11607 | `TabWonApp._restaurar_atalhos(salvos)` | Devolve os atalhos guardados por _suspender_atalhos. |
| 11619 | `TabWonApp._confirmar_fechamento()` | Pergunta antes de fechar o programa. |
| 11636 | `TabWonApp._perguntar_fechar_tabwon(ao_confirmar)` | Janela "Deseja realmente fechar o TabWon?"; em Sim, executa a ação dada. |
| 11663 | `TabWonApp._ref_coluna(nome)` | Referência de uma coluna do resultado (letra estilo Excel). |
| 11670 | `TabWonApp._rotulo_coluna(nome)` | Rótulo 'A: Nome' de uma coluna. |
| 11673 | `TabWonApp._snapshot_estado()` | Fotografa o estado do resultado (tabela, formatos, gráficos, ajustes) para desfazer. |
| 11701 | `TabWonApp._registrar_snapshot_base()` | Empilha uma fotografia no histórico (até 60). |
| 11713 | `TabWonApp._aplicar_snapshot(snap)` | Restaura uma fotografia do histórico. |
| 11754 | `TabWonApp._atualizar_botoes_undo_redo()` | Habilita/desabilita desfazer e refazer. |
| 11770 | `TabWonApp._desfazer_base()` | Desfazer (implementação base). |
| 11775 | `TabWonApp._refazer_base()` | Refazer (implementação base). |
| 11780 | `TabWonApp._registrar_ajuste(texto_ato, gravar_snapshot)` | Registra um ato no superlog e tira a fotografia para desfazer. |
| 11791 | `TabWonApp._atualizar_titulo_export()` | Atualiza o título exibido acima da tabela. |
| 11802 | `TabWonApp._atualizar_visibilidade_super_log()` | Mostra o botão Copiar Super Log só quando há ajustes ou gráficos. |
| 11812 | `TabWonApp._ato_criar_coluna(nome, tipo, valor, modo, fmt)` | Monta o texto do ato 'criar coluna'. |
| 11816 | `TabWonApp._ato_formatar_coluna(nome, fmt)` | Monta o ato 'formatar coluna'. |
| 11820 | `TabWonApp._ato_renomear_coluna(de, para)` | Monta o ato 'renomear coluna'. |
| 11823 | `TabWonApp._ato_mover_coluna(nome, posicao_1based)` | Monta o ato 'mover coluna'. |
| 11826 | `TabWonApp._ato_excluir_coluna(nome)` | Monta o ato 'excluir coluna'. |
| 11829 | `TabWonApp._ato_excluir_linha(idx_1based, rotulo)` | Monta o ato 'excluir linha'. |
| 11837 | `TabWonApp._ato_ordenar(nome, asc)` | Monta o ato 'ordenar'. |
| 11840 | `TabWonApp._ato_operacao(tipo, colunas, valor_extra, destino, fmt, acao_data, formula)` | Monta o ato de uma operação (+ − × ÷ % datas). |
| 11862 | `TabWonApp._ato_set_detalhes(chave, valor)` | Monta o ato de detalhes (título, cor, TOTAL...). |
| 11865 | `TabWonApp._ato_grafico_criar(cfg)` | Monta o ato 'criar gráfico'. |
| 11868 | `TabWonApp._ato_grafico_excluir(gid)` | Monta o ato 'excluir gráfico'. |
| 11871 | `TabWonApp._aplicar_ato_silencioso(linha_ato)` | Executa um ato do superlog sem abrir janelas (despacha para _ato_exec_*). |
| 11917 | `TabWonApp._ato_exec_grafico_criar(cfg)` | Recria um gráfico a partir do ato. |
| 11933 | `TabWonApp._ato_exec_grafico_excluir(kw)` | Exclui um gráfico a partir do ato. |
| 11939 | `TabWonApp._ato_exec_set_detalhes(kw)` | Aplica detalhes (título, cor, zebra, TOTAL...). |
| 11961 | `TabWonApp._ato_exec_renomear_primeira_coluna(kw)` | Renomeia a primeira coluna (categorias). |
| 11967 | `TabWonApp._ato_exec_mostrar_total(kw)` | Mostra/oculta a linha TOTAL. |
| 11981 | `TabWonApp._colunas_base_total()` | Colunas da tabulação (originais) que entram na soma da coluna Total. |
| 11987 | `TabWonApp._recalcular_coluna_total()` | Recalcula a coluna Total (soma de cada linha) e a recoloca depois das colunas da tabulação, se estiver visível. |
| 12003 | `TabWonApp._ato_exec_mostrar_coluna_total(kw)` | Mostra ou oculta a coluna Total (ato do superlog). |
| 12013 | `TabWonApp._alternar_coluna_total(mostrar)` | Mostra/oculta a coluna Total pelo menu de contexto e registra no superlog. |
| 12020 | `TabWonApp._recalcular_total()` | Recalcula a linha TOTAL (somas, fórmulas de colunas calculadas, tipos compatíveis). |
| 12079 | `TabWonApp._cols_da_formula(formula, df_sem)` | Colunas usadas numa fórmula de coluna calculada. |
| 12100 | `TabWonApp._calcular_total_formula(formula, destino_col, df_sem, totais_parciais)` | Calcula o TOTAL de uma coluna calculada pela fórmula (ex.: % recalculada). |
| 12163 | `TabWonApp._ato_exec_criar_coluna(kw)` | Cria coluna com valor fixo ou autoincremento. |
| 12210 | `TabWonApp._ato_exec_formatar_coluna(kw)` | Aplica formato a uma coluna (convertendo valores se preciso). |
| 12228 | `TabWonApp._ato_exec_renomear_coluna(kw)` | Renomeia coluna. |
| 12240 | `TabWonApp._ato_exec_mover_coluna(kw)` | Move coluna para outra posição. |
| 12253 | `TabWonApp._ato_exec_excluir_coluna(kw)` | Exclui coluna. |
| 12264 | `TabWonApp._ato_exec_excluir_linha(kw)` | Exclui linha (por posição/rótulo). |
| 12282 | `TabWonApp._ato_exec_excluir_total(kw)` | Exclui a linha TOTAL. |
| 12287 | `TabWonApp._ato_exec_ordenar(kw)` | Ordena a tabela por uma coluna, mantendo o TOTAL no fim. |
| 12307 | `TabWonApp._resolver_lista_colunas_por_nome_ou_pos(colunas)` | Converte referências de colunas (nome ou posição) nos nomes atuais. |
| 12331 | `TabWonApp._calcular_operacao_pura(tipo, colunas, valor_extra, fmt, acao_data)` | Calcula o resultado de uma operação entre colunas. |
| 12381 | `TabWonApp._ato_exec_operacao(kw)` | Cria a coluna de uma operação. |
| 12433 | `TabWonApp._aplicar_ajustes_silencioso(atos)` | Aplica uma lista de atos (reprodução do superlog). |

## TabWonApp — janela e painel de gráficos

| Linha | Função | Descrição |
|---:|---|---|
| 12440 | `TabWonApp._calcular_largura_painel()` | Largura do painel de gráficos. |
| 12443 | `TabWonApp._abrir_painel_graficos()` | Mostra o painel de gráficos ao lado da tabela. |
| 12466 | `TabWonApp._fechar_painel_graficos()` | Recolhe o painel de gráficos. |
| 12478 | `TabWonApp._reflow_barra(forcar)` | Reorganiza a barra de ferramentas do resultado conforme a largura da janela. |
| 12507 | `TabWonApp._atualizar_btn_ver_graficos()` | Mostra/esconde o botão Ver gráficos. |
| 12538 | `TabWonApp._atualizar_visibilidade_painel_graficos()` | Abre/fecha o painel conforme existam gráficos. |
| 12553 | `TabWonApp._habilitar_scroll_graficos()` | Liga a rolagem do mouse no painel de gráficos. |
| 12590 | `TabWonApp._on_window_configure(event)` | Reage ao redimensionamento/troca de monitor da janela. |
| 12612 | `TabWonApp._aplicar_restauracao_85()` | Ao sair de maximizado, restaura a janela em 85% da tela (ou no tamanho mínimo se arrastando). |
| 12625 | `TabWonApp._ajustar_ao_trocar_tela()` | Reajusta o tamanho ao mover a janela para outro monitor. |
| 12636 | `TabWonApp._monitor_da_janela()` | Identifica o monitor onde a janela está (Windows). |
| 12645 | `TabWonApp._botao_mouse_pressionado()` | Diz se o botão esquerdo do mouse está pressionado (Windows). |

## TabWonApp — editores, Consultor SQL e conversor

| Linha | Função | Descrição |
|---:|---|---|
| 12653 | `TabWonApp._preparar_popdown(combo, cor_item, extra_alt)` | Ajusta a altura da lista suspensa ao espaço da tela e colore os itens por grupo, no tema atual. |
| 12679 | `TabWonApp._cor_item_def(i, v, valores)` | Cor de um DEF na lista, pelo início do nome (antes do primeiro espaço, "_" ou "-"). |
| 12685 | `TabWonApp._descricao_item_consulta(i)` | Descrição da consulta do item i da lista Consultas salvas (o item 0 é "Selecione"). |
| 12690 | `TabWonApp._instalar_dica_popdown(combo, texto_de)` | Liga a dica com a descrição às linhas da lista aberta de um Combobox. |
| 12723 | `TabWonApp._cor_item_consulta(i, v, valores)` | Cor de uma consulta salva na lista, pelo identificador da equipe. |
| 12729 | `TabWonApp._atualizar_lista_defs()` | Recarrega a lista de DEFs (pasta do TabWin, em ordem alfabética). |
| 12737 | `TabWonApp.abrir_editor_def(texto_inicial, ao_salvar, pai)` | Editor de DEF completo (abrir, novo, gerar de DBC, inserir linha, analisar, salvar). |
| 13222 | `TabWonApp.abrir_editor_cnv(caminho, ao_fechar, pai)` | Editor de CNV completo (linhas, validação, correção guiada, gerar de DBC/DBF). |
| 13923 | `TabWonApp.abrir_consultor_sql(consulta)` | Consultor SQL passo a passo (início, arquivos, colunas, condições, ordem, SQL e resultado). |
| 14922 | `TabWonApp.abrir_conversor_dbf_dbc()` | Conversor DBF ⟺ DBC, modal enquanto aberto (listas, conversão, CRC, integridade, corrigir local, importar, botão Parquet com percentual para todos ou os selecionados, os que já têm Parquet em verde e o Cancelar ao lado da barra de progresso...). |
| 16052 | `TabWonApp.abrir_estrutura_dbf(caminho)` | Janela Ver estrutura DBF: campos do DBF ou DBC, tipos SQL, CREATE TABLE em SQL padrão ou no formato de cada banco, copiar e salvar .sql. |
| 16206 | `TabWonApp.abrir_analises_cruzadas()` | Tela Análises cruzadas, aberta sobre a janela principal (com o botão 🏠 para voltar e os atalhos da tabulação suspensos): tabelas arrastáveis, ligações por arraste com seta e tipo de junção, SQL gerado ou editado, resultado, exportação, condições numa lista própria (▽ Condições: tabela, campo, condição, valor, E/OU e quantidade QTD), painel do SQL à direita aberto por padrão (faixa Ocultar/Mostrar SQL, ⟲ Redefinir e ⤵ Aplicar no diagrama), desfazer e refazer, Salvar resultado em Excel, CSV ou texto alinhado e análises salvas com cores e privacidade. |
| 17953 | `TabWonApp._itens_menu_extra()` | Itens do menu ⚙ em grupos (chave, rótulo, ação, tecla do atalho Ctrl+Shift e se aparece), usados no menu e nos atalhos. |
| 17973 | `TabWonApp._atalho_menu(chave)` | Executa o item do menu ⚙ pedido pelo atalho Ctrl+Shift, se a tela principal estiver livre e o item estiver ativo. |

## TabWonApp — menu, tema, idioma, recentes, baixados e configurações

| Linha | Função | Descrição |
|---:|---|---|
| 17988 | `TabWonApp._abrir_menu_extra(event)` | Abre o menu ⚙ em grupos separados por linhas, mostrando ao lado de cada item o atalho Ctrl+Shift. |
| 18003 | `TabWonApp._aplicar_tema(arquivo, modo, salvar, propagar)` | Troca paleta/modo, recolore tudo, reaplica ícones, opcionalmente salva e leva a troca às outras guias. |
| 18028 | `TabWonApp._rerenderizar_tela()` | Redesenha a tela atual após troca de tema. |
| 18052 | `TabWonApp._atualizar_botao_tema()` | Atualiza o ícone de modo de cor (botão não exibido na barra). |
| 18065 | `TabWonApp._alternar_tema_visual()` | Alterna claro → escuro → automático. |
| 18069 | `TabWonApp._vigiar_tema_auto()` | No modo automático, confere o modo do Windows a cada hora. |
| 18080 | `TabWonApp._paletas_disponiveis()` | Paletas liberadas no INI. |
| 18088 | `TabWonApp._aplicar_idioma(propagar)` | Ativa o idioma escolhido, retraduz a interface e leva a troca às outras guias. |
| 18106 | `TabWonApp._montar_idioma_config(corpo, top)` | Bloco de idioma das Configurações do usuário. |
| 18153 | `TabWonApp._montar_aba_idioma(aba_, cfg)` | Aba Idioma das Configurações avançadas (idiomas disponíveis e padrão). |
| 18218 | `TabWonApp.finalizar_sucesso(*a, **k)` | Envolve _finalizar_sucesso_base: cria/reaproveita o registro de Últimas pesquisas. |
| 18231 | `TabWonApp._registrar_snapshot()` | Envolve a fotografia de desfazer e agenda salvar a pesquisa recente. |
| 18236 | `TabWonApp.desfazer()` | Desfazer (Ctrl+Z) e atualizar a pesquisa recente. |
| 18239 | `TabWonApp.refazer()` | Refazer (Ctrl+Y) e atualizar a pesquisa recente. |
| 18242 | `TabWonApp._agendar_recente()` | Agenda (com atraso) a gravação da pesquisa recente. |
| 18250 | `TabWonApp._salvar_recente()` | Grava a pesquisa atual (superlog completo) nas Últimas pesquisas. |
| 18273 | `TabWonApp.abrir_recentes()` | Janela Últimas pesquisas (executar, tirar da lista). |
| 18340 | `TabWonApp._executar_recente(e)` | Carrega o superlog de uma pesquisa recente e executa direto. |
| 18370 | `TabWonApp._registrar_baixado(caminho)` | Acrescenta um arquivo salvo à lista de Baixados. |
| 18380 | `TabWonApp._igualar_botoes_barra(barra)` | Zera a margem interna vertical dos botões da barra de resultados, para terem a mesma altura dos da seleção. |
| 18390 | `TabWonApp._atualizar_botao_baixados()` | Mostra/esconde os botões Baixados (topo e tela de resultado). |
| 18408 | `TabWonApp.abrir_baixados()` | Janela Baixados (abrir arquivo/pasta, tirar da lista, limpar). |
| 18491 | `TabWonApp._montar_icones_config(f_ap, linha)` | Combobox de modelo de ícones com prévia nas Configurações. |
| 18537 | `TabWonApp.abrir_modal_configuracoes()` | Configurações do usuário (aparência, idioma, nome, excluir preferências). |

## TabWonApp — resultado SQL, Sobre e Ajuda

| Linha | Função | Descrição |
|---:|---|---|
| 18727 | `TabWonApp.executar_consulta_sql(nome, sql, tabelas, modelo)` | Executa uma consulta SQL salva e mostra o resultado na tela de tabulação. |
| 18771 | `TabWonApp._erro_consulta_sql(m)` | Mostra erro de consulta SQL. |
| 18778 | `TabWonApp._finalizar_consulta_sql(df, dt)` | Exibe o resultado de uma consulta SQL. |
| 18805 | `TabWonApp._sair_resultado_sql()` | Sai do modo resultado SQL e restaura a barra superior. |
| 18817 | `TabWonApp._salvar_resultado_sql()` | Exporta o resultado da consulta SQL. |
| 18836 | `TabWonApp._executar_entrada_sql(entry)` | Executa uma consulta salva do tipo Q ▶. |
| 18842 | `TabWonApp._abrir_sobre()` | Abre o Sobre no idioma ativo. |
| 18845 | `TabWonApp._abrir_ajuda()` | Abre a Ajuda no idioma ativo. |
| 18848 | `TabWonApp._abrir_modal_sobre(caminho)` | Janela Sobre (logo e texto do arquivo TabWon_sobre). |
| 18926 | `TabWonApp._abrir_modal_ajuda(caminho)` | Janela de Ajuda com seções, busca e negrito (*texto*). |

## TabWonApp — tela inicial, seleção e log

| Linha | Função | Descrição |
|---:|---|---|
| 19186 | `TabWonApp.setup_ui()` | Cria a estrutura principal da janela (barra superior, área central, rodapé). |
| 19259 | `TabWonApp._criar_botoes_tela_selecao()` | Cria os botões Limpar seleções e Início. |
| 19277 | `TabWonApp._remover_botoes_tela_selecao()` | Remove esses botões. |
| 19285 | `TabWonApp._superlog_ativo()` | Diz se há um superlog carregado (atos de origem, ajustes a aplicar ou modo travado). |
| 19288 | `TabWonApp._atualizar_btn_limpar()` | Mostra "Voltar ao log original" ou "Limpar seleções" no botão, conforme haja superlog, com a dica correspondente. |
| 19307 | `TabWonApp._voltar_ao_log_original()` | 1º clique do Limpar com superlog: tira ajustes e gráficos e mantém as seleções. |
| 19326 | `TabWonApp.limpar_selecoes()` | Limpar seleções: com superlog, o 1º clique volta ao log original (`_voltar_ao_log_original`); depois, volta ao DEF puro (zera ajustes, gráficos, seleções e travas). |
| 19396 | `TabWonApp.ir_para_inicio()` | Volta à tela inicial. |
| 19448 | `TabWonApp._texto_saudacao()` | Texto de saudação com o nome do usuário. |
| 19452 | `TabWonApp._atualizar_saudacao()` | Atualiza a saudação. |
| 19458 | `TabWonApp._erro_callback(tipo, valor, tb)` | Captura erros não tratados do Tk e grava no registro. |
| 19464 | `TabWonApp._exportacao_restrita(caminho)` | Diz se um destino de exportação está na pasta do TabWon ou do TabWin (proibido, salvo liberação nas Configurações avançadas). |
| 19470 | `TabWonApp._pasta_exportacao_inicial()` | Pasta em que a janela de salvar abre: a última usada (se permitida) ou Downloads. |
| 19475 | `TabWonApp._avisar_pasta_proibida(pasta, parent)` | Avisa que não é permitido salvar exportações naquela pasta. |
| 19479 | `TabWonApp._pedir_arquivo_exportacao(parent, **kw)` | Janela de salvar XLSX/CSV que recusa as pastas proibidas e lembra a última pasta usada. |
| 19494 | `TabWonApp._motivo_pedir_pasta_tabwin()` | Diz se é preciso pedir a pasta do TabWin: pasta configurada inacessível ou nenhum DEF na pasta do TabWon. |
| 19500 | `TabWonApp._migrar_dados_usuario(pasta_usuarios_ant, log_ant)` | Ao trocar a pasta do TabWin, copia as preferências do usuário e oferece copiar as consultas salvas, se a nova pasta não tiver. |
| 19523 | `TabWonApp._trocar_pasta_tabwin(valor)` | Troca a pasta do TabWin em uso e recarrega DEFs, consultas salvas, preferências, tema, idioma e ícones. |
| 19551 | `TabWonApp._pedir_pasta_tabwin(motivo, ao_concluir)` | Janela "Onde estão os arquivos do TabWin?": procura a pasta, confere os DEFs e a permissão de gravação e grava no INI. |
| 19663 | `TabWonApp._verificar_boas_vindas()` | No primeiro uso, pede a pasta do TabWin (se não houver DEFs na pasta do TabWon) e o nome do usuário. |
| 19735 | `TabWonApp.mostrar_welcome()` | Monta a tela inicial (logo, DEF, consultas salvas, colar log). |
| 19901 | `TabWonApp._criar_widgets_frame_main()` | Cria as listas de Linhas, Colunas, Incremento, Seleções, Arquivos e o log. |
| 20020 | `TabWonApp._travar_listbox(lb)` | Impede alterar uma lista (superlog travado). |
| 20033 | `TabWonApp._travar_dbcs_por_log(quantidade)` | Exige a quantidade de DBCs definida pelo log. |
| 20039 | `TabWonApp._destravar_dbcs()` | Libera a escolha de DBCs. |
| 20046 | `TabWonApp._aplicar_travamento_super_log(travado)` | Trava/destrava as listas quando um superlog está carregado. |
| 20088 | `TabWonApp._aplicar_cores_grupos()` | Aplica as cores de grupo definidas no DEF às listas. |
| 20114 | `TabWonApp._on_paste_log(event)` | Ao colar na caixa de log, aplica automaticamente. |
| 20117 | `TabWonApp._aplicar_log_do_texto()` | Aplica o log digitado/colado na tela inicial. |
| 20129 | `TabWonApp._atualizar_log_preview(force)` | Atualiza o log exibido conforme as escolhas da tela de seleção. |
| 20185 | `TabWonApp._reescrever_log_preview(texto)` | Atualiza o quadro do log mantendo a rolagem e o cursor onde o usuário deixou. |
| 20202 | `TabWonApp._match_incremento(nome_log)` | Acha na lista o incremento citado no log. |
| 20213 | `TabWonApp.aplicar_log(texto)` | Aplica um log/superlog: carrega o DEF, marca opções, seleções, arquivos e guarda os ajustes. |
| 20361 | `TabWonApp._tem_ajustes_no_texto(texto)` | Diz se um texto de log contém [Ajustes]. |
| 20365 | `TabWonApp._atualizar_consultas_se_mudou()` | Relê as consultas salvas se o arquivo mudou desde a última leitura (outro usuário salvou), mantendo a escolha atual. |
| 20377 | `TabWonApp.carregar_logs_salvos()` | Carrega a lista de consultas salvas no seletor. |
| 20409 | `TabWonApp.on_log_salvo_selected(event)` | Carrega a consulta salva escolhida. |
| 20452 | `TabWonApp._salvar_logs_arquivo()` | Regrava o arquivo de consultas salvas (com trava e backup). |

## TabWonApp — novidades, atalhos, zoom, relatório e lote

| Linha | Função | Descrição |
|---:|---|---|
| 20483 | `TabWonApp.abrir_novidades(automatico)` | Janela Novidades da versão. |
| 20503 | `TabWonApp._ver_novidades_se_preciso()` | Controle de exibição das novidades (hoje só pelo menu). |
| 20510 | `TabWonApp.abrir_atalhos()` | Janela de atalhos de teclado em colunas (três em telas largas, duas nas menores); um grupo longo continua na coluna seguinte, e a janela rola quando não cabe na tela. |
| 20580 | `TabWonApp._na_tela_principal()` | Diz se nenhuma janela modal está aberta. |
| 20587 | `TabWonApp._no_resultado()` | Diz se a guia está na tela de resultados, mesmo quando a janela dela está escondida atrás de outra aba. |
| 20598 | `TabWonApp._atalho(acao)` | Executa a ação de um atalho conforme a tela. |
| 20621 | `TabWonApp._buscar_proximo()` | F3: próximo resultado da busca. |
| 20629 | `TabWonApp._instalar_atalhos()` | Liga os atalhos de teclado. |
| 20648 | `TabWonApp._altura_linha()` | Altura da linha da tabela conforme o zoom. |
| 20651 | `TabWonApp._fonte_tabela()` | Fonte da tabela conforme o zoom. |
| 20654 | `TabWonApp._zoom_tabela(passo)` | Aumenta/diminui/restaura o zoom da tabela e salva. |
| 20663 | `TabWonApp.gerar_relatorio_problema()` | Gera o ZIP de relatório de problema. |
| 20711 | `TabWonApp._def_da_entrada(e)` | Caminho do DEF de uma consulta salva (ou do log da tela), se ele estiver na pasta do TabWin. |
| 20720 | `TabWonApp._dbcs_da_entrada(e)` | DBC que o DEF da consulta lista, para escolher no lote. |
| 20728 | `TabWonApp._dbcs_do_log(e)` | DBC gravados na seção [Arquivos] de uma consulta salva (vazio para SQL ou log sem DBC). |
| 20733 | `TabWonApp._tarefas_lote(entradas, modo, dbcs, trocar)` | Monta as tabulações do lote: as consultas sem DBC usam os DBC escolhidos (as outras, os delas, a não ser que se peça para trocar), juntando os DBC numa tabulação ou fazendo uma por DBC. |
| 20754 | `TabWonApp._nomes_saida_lote(n, nome, formato, um_arquivo)` | Nomes dos arquivos do lote: 01_nome, 02_nome… ou nome.xlsx com uma planilha por consulta. |
| 20760 | `TabWonApp._estado_tela_lote()` | Guarda o estado da tela de seleção (o log da prévia) antes de rodar as consultas em lote. |
| 20774 | `TabWonApp._restaurar_tela_lote(est)` | Volta a tela de seleção ao que era antes do lote, saindo do resultado e reaplicando o log guardado. |
| 20791 | `TabWonApp.abrir_lote()` | Janela Consultas em lote, em passos: consultas, DBC para as que não têm, como tabular (juntar ou cada DBC), formato (XLSX com log, CSV sem log ou TXT alinhado com log), nome, pasta e prévia dos arquivos. |
| 21069 | `TabWonApp._iniciar_lote(tarefas, pasta, abrir, saida)` | Começa o lote: cobre a janela principal, mostra o aviso centralizado para aguardar e roda as tabulações uma a uma. |
| 21114 | `TabWonApp._lote_cobrir()` | Mantém a cobertura da janela principal e o aviso do lote por cima, para as tabulações não aparecerem na tela. |
| 21122 | `TabWonApp._lote_proxima()` | Carrega a próxima tabulação do lote (consulta e, se for o caso, os DBCs escolhidos) e a executa. |
| 21172 | `TabWonApp._lote_gravar_resultado(st)` | Grava o resultado da tabulação atual do lote: arquivo XLSX/CSV numerado (via temporário) ou nova planilha no arquivo único. |
| 21191 | `TabWonApp._lote_vigiar()` | Acompanha o fim de cada tabulação do lote e grava o resultado. |
| 21222 | `TabWonApp._lote_concluiu(ok, msg)` | Registra o resultado de uma consulta do lote. |
| 21226 | `TabWonApp._lote_salvar_pasta_unica(st)` | Completa a planilha Índice e grava o arquivo único do lote. |
| 21260 | `TabWonApp._lote_fim()` | Grava o arquivo único (se escolhido), volta a tela de seleção ao que era antes e mostra o resumo, com a opção de abrir a pasta. |
| 21301 | `TabWonApp._abrir_arquivo_lote(cam)` | Abre o arquivo gravado pelas consultas em lote no programa padrão do sistema. |
| 21308 | `TabWonApp._abrir_pasta_lote(alvo)` | Abre a pasta dos arquivos do lote no explorador (selecionando o arquivo único, quando houver). |

## TabWonApp — consultas, DEF, seleções e processamento

| Linha | Função | Descrição |
|---:|---|---|
| 21318 | `TabWonApp.gerenciar_consultas_salvas()` | Janela Gerenciar (carregar, renomear, excluir, editar SQL). |
| 21552 | `TabWonApp.mostrar_campos(mostrar)` | Mostra/esconde a área de seleção. |
| 21563 | `TabWonApp.verificar_pendencias()` | Lista o que falta escolher para executar. |
| 21580 | `TabWonApp._ajustar_modo_incremento()` | Incremento múltiplo com Coluna 'Não ativa'; único com Coluna ativa. |
| 21591 | `TabWonApp.validar_botao_executar()` | Habilita o botão Executar Tabulação quando não há pendências. |
| 21597 | `TabWonApp.carregar_defs()` | Lista os DEFs da pasta do TabWin, em ordem alfabética. |
| 21605 | `TabWonApp.on_def_selected(event)` | Carrega o DEF escolhido e preenche todas as listas. |
| 21729 | `TabWonApp.on_coluna_selected(event)` | Reage à escolha de coluna. |
| 21736 | `TabWonApp.on_incremento_selected(event)` | Reage à escolha de incremento. |
| 21744 | `TabWonApp._coluna_para_nao_ativa()` | Passa a Coluna para "Não ativa" quando há mais de um Incremento selecionado. |
| 21756 | `TabWonApp.atualizar_lista_ativa(idx)` | Atualiza a lista de seleções ativas. |
| 21772 | `TabWonApp.incluir_selecao()` | Move uma seleção para Ativas. |
| 21793 | `TabWonApp.excluir_selecao()` | Tira uma seleção de Ativas. |
| 21815 | `TabWonApp.configurar_filtro_ativo()` | Janela de valores de uma seleção (marcar categorias, buscar, colar códigos). |
| 22024 | `TabWonApp.executar_tabulacao()` | Valida e inicia o processamento em segundo plano com a tela de progresso. |
| 22095 | `TabWonApp._resetar_graficos()` | Apaga os gráficos. |
| 22102 | `TabWonApp._restaurar_estado()` | Repreenche as listas a partir do DEF carregado. |
| 22148 | `TabWonApp._serie_normalizada(df, coluna, n_chars, cache, pos)` | Coluna de códigos normalizada (com cache) para filtrar. |
| 22155 | `TabWonApp._serie_e_conjunto_filtro(df, item, nome_sel, cache_series, cache_codes)` | Coluna e conjunto de códigos aceitos de uma seleção. |
| 22182 | `TabWonApp._diagnostico_nao_classificados(df, linha_info, coluna_info, inv_l, inv_c, ef)` | Monta a mensagem de erro quando todos os registros ficam não classificados, com exemplos de valores do arquivo e de códigos do CNV. |
| 22202 | `TabWonApp._mostrar_debug_sem_registros()` | Mensagem "Mais informações" do aviso de tabela zerada: mostra o [Debug de Filtros] com o que conferir. |
| 22206 | `TabWonApp._pivot_zerado(linha_info, coluna_info, incrementos, ign_linhas, ign_colunas)` | Tabela com zeros, como no TabWin, para quando as seleções não deixam nenhum registro: categorias do CNV (se não forem suprimidas) e as colunas da tabulação. |
| 22223 | `TabWonApp._conferir_filtros_sem_cache(dbcs, colunas, seletividade, cancelado=None)` | Quando as seleções não deixam registros, lê os DBC de novo sem o cache Parquet; se o cache não correspondia, troca-o e pede nova leitura. |
| 22309 | `TabWonApp._codigos_do_filtro(nome_sel, cache_codes)` | Códigos aceitos de uma seleção. |
| 22315 | `TabWonApp._colunas_necessarias(linha_info, coluna_info, incrementos, filtros)` | Lista as colunas do DBC realmente necessárias (leitura mais rápida). |
| 22329 | `TabWonApp._avisar_conversao(qtd)` | Informa que DBCs estão sendo convertidos para o cache. |
| 22339 | `TabWonApp.processar_dados(linha_info, coluna_info, incrementos, dbcs_escolhidos, filtros, ign_linhas, ign_colunas)` | Lê os DBCs, aplica filtros e CNVs e monta a tabela cruzada, com a coluna Total quando há Coluna ativa e mais de uma coluna; se as seleções não deixam registros, mostra a tabela com zeros, como no TabWin, e confere uma vez por sessão os DBC sem o cache Parquet (roda em thread). |

## TabWonApp — tela de resultado e gráficos

| Linha | Função | Descrição |
|---:|---|---|
| 22554 | `TabWonApp._finalizar_sucesso_base(pivot, regs, tempo, erros, total_original, tempo_seg)` | Mostra a tela de resultado (barras, tabela, log, painel) e reaplica ajustes do superlog. |
| 22880 | `TabWonApp._render_graficos()` | Desenha todos os gráficos no painel. |
| 22914 | `TabWonApp._grafico_tem_incompatibilidade(cfg)` | Verifica se o gráfico aponta para colunas inexistentes ('Necessário editar'). |
| 22945 | `TabWonApp._normalizar_eixos_cfg(cfg)` | Ajusta a configuração de eixos do gráfico às colunas atuais. |
| 22989 | `TabWonApp._render_um_grafico_accordion(cfg)` | Cria o card de um gráfico (cabeçalho, editar, excluir, rodapé). |
| 23088 | `TabWonApp._preencher_rodape(txt_widget, texto)` | Escreve o rodapé do gráfico com negrito. |
| 23100 | `TabWonApp._obter_formato_label(coluna)` | Formato de uma coluna para rótulos do gráfico. |
| 23105 | `TabWonApp._desenhar_grafico_inline(cfg, ax, fig, canvas)` | Desenha os tipos clássicos (barras, pizza, área, linhas, dispersão, empilhadas...). |
| 23472 | `TabWonApp._desenhar_ref_estat(ax, cfg, tipo, serie, labels)` | Desenha média, mediana, faixa de desvio e tendência no gráfico. |
| 23499 | `TabWonApp._copiar_grafico_png_cfg(gid)` | Copia o gráfico como imagem com rodapé. |
| 23578 | `TabWonApp._excluir_grafico_cfg(gid)` | Exclui um gráfico. |
| 23589 | `TabWonApp._editar_grafico_cfg(gid)` | Abre o modal para editar um gráfico. |
| 23597 | `TabWonApp._obter_nomes_x()` | Opções de eixo X. |
| 23603 | `TabWonApp._obter_colunas_numericas()` | Colunas numéricas disponíveis para eixo Y. |
| 23608 | `TabWonApp._sugerir_nome_grafico(ignorar_id)` | Sugere 'Gráfico N' sem repetir. |
| 23620 | `TabWonApp._titulo_grafico_em_uso(titulo, ignorar_id)` | Verifica título de gráfico repetido. |
| 23629 | `TabWonApp.abrir_modal_grafico(cfg_editando)` | Modal Criar/Editar gráfico (tipos, eixos, opções, estatística, rodapé). |
| 24106 | `TabWonApp._dados_gauge(cfg, df_sem, cols_sel)` | Prepara os valores do velocímetro e do linear gauge. |
| 24147 | `TabWonApp._desenhar_grafico_novo(tipo, cfg, df_sem, ax, fig, canvas)` | Desenha os tipos novos (histograma, Pareto, mapa de calor, gauges, boxplot, pirâmide, treemap...). |

## TabWonApp — tabela de resultado

| Linha | Função | Descrição |
|---:|---|---|
| 24434 | `TabWonApp._refresh_log_text_widget()` | Atualiza a caixa de log do resultado. |
| 24444 | `TabWonApp._valor_para_exibir(valor, formato, index_eh_total)` | Texto de uma célula conforme o formato da coluna. |
| 24449 | `TabWonApp._autoajustar_colunas_tree()` | Ajusta a largura das colunas ao conteúdo. |
| 24465 | `TabWonApp._render_resultado()` | Preenche a tabela de resultado (formatos, zebra, destaques, TOTAL). |
| 24616 | `TabWonApp._on_tree_right_click(event)` | Menu de contexto da tabela. |
| 24676 | `TabWonApp._linhas_visiveis()` | Quantas linhas da tabela cabem na tela (usado no Page Up e no Page Down). |
| 24682 | `TabWonApp._sel_ver(r_, c_)` | Rola a tabela, na vertical e na horizontal, até a célula indicada. |
| 24697 | `TabWonApp._tecla_resultado(event, acao)` | Leva as teclas de navegação para a tabela de resultados quando o foco está em outro ponto da janela principal. |
| 24710 | `TabWonApp._sel_teclado(acao, event)` | Navegação pelo teclado na tabela: setas, Shift, Ctrl, Home, End, Page Up e Page Down. |
| 24754 | `TabWonApp._sel_pos(x, y)` | Linha e coluna da célula sob o ponteiro na tabela de resultados. |
| 24762 | `TabWonApp._sel_limites()` | Primeira e última linha e coluna do trecho selecionado. |
| 24768 | `TabWonApp._sel_contem(pos)` | Diz se a célula está dentro do trecho selecionado. |
| 24772 | `TabWonApp._sel_dimensoes()` | Quantidade de linhas e colunas do trecho selecionado. |
| 24776 | `TabWonApp._sel_limpar(*_)` | Desfaz a seleção de células (Esc). |
| 24779 | `TabWonApp._sel_tudo()` | Seleciona a tabela inteira (Ctrl+A). |
| 24785 | `TabWonApp._sel_press(event)` | Começa a seleção de células com o clique (Shift + clique estende a seleção); o segundo clique rápido na mesma célula envia o valor à calculadora. |
| 24804 | `TabWonApp._clique_duplo_celula(event, pos)` | Reconhece o segundo clique na mesma célula dentro do intervalo do duplo clique, mesmo quando o primeiro caiu na tabela e o segundo no realce da seleção. |
| 24815 | `TabWonApp._celula_para_calculadora(row_id, col_id)` | Envia o valor numérico da célula para a calculadora. |
| 24821 | `TabWonApp._sel_motion(event)` | Estende a seleção enquanto o mouse é arrastado, rolando a tabela nas bordas. |
| 24837 | `TabWonApp._sel_release(event)` | Termina o arraste da seleção de células. |
| 24841 | `TabWonApp._sel_faixa(event, modo, inicio)` | Seleciona linhas ou colunas inteiras pelos números das linhas ou pelas letras das colunas. |
| 24865 | `TabWonApp._sel_menu_faixa(event)` | Menu do botão direito sobre os números e as letras, com "Copiar seleção". |
| 24874 | `TabWonApp._sel_texto(titulos)` | Monta o texto do trecho selecionado, com colunas separadas por tabulação (com `titulos=True`, acrescenta a linha de títulos das colunas). |
| 24887 | `TabWonApp._sel_copiar(titulos)` | Copia o trecho selecionado para a área de transferência (Ctrl+C; com títulos, Ctrl+Shift+C). |
| 24898 | `TabWonApp._sel_repassar(label, evento, acao)` | Repassa à tabela os cliques e a roda do mouse feitos sobre o realce da seleção. |
| 24914 | `TabWonApp._acompanhar_rolagem(faixa)` | Redesenha na hora a faixa de números/letras, a seleção e os destaques ao rolar a tabela, sem atraso em relação às linhas. |
| 24926 | `TabWonApp._ligar_rotulo_celula(lab)` | Repassa à tabela os cliques e a rolagem feitos sobre os rótulos desenhados por cima das células. |
| 24933 | `TabWonApp._regras_cond_ativas(cols_df)` | Regras condicionais que valem para as colunas atuais, com as colunas-alvo e os valores já lidos. |
| 24944 | `TabWonApp._avaliar_cond_linha(regras, vals, contar)` | Aplica as regras condicionais a uma linha: cor da linha inteira e cor de cada célula destacada. |
| 24960 | `TabWonApp._cor_selecao_linha(it)` | Cor de fundo das células selecionadas de uma linha: o azul da seleção combinado com o fundo da linha, para manter as cores intercaladas (e os destaques) visíveis na seleção; a linha TOTAL fica no azul normal. |
| 24969 | `TabWonApp._dest_cor_fundo(it)` | Cor de fundo atual de uma linha da tabela (TOTAL, destaque, regra ou zebra). |
| 24980 | `TabWonApp._dest_redesenhar()` | Desenha, nas linhas visíveis, as células destacadas pelas regras e o texto colorido das colunas destacadas. |
| 25030 | `TabWonApp._sel_redesenhar()` | Desenha o realce e a borda do trecho selecionado nas células visíveis. |
| 25090 | `TabWonApp._ctx_ocultar_total()` | Oculta/mostra o TOTAL pelo menu de contexto. |
| 25099 | `TabWonApp._ctx_excluir_linha(label_linha)` | Exclui linha pelo menu de contexto. |
| 25115 | `TabWonApp._ctx_excluir_coluna(nome_col)` | Exclui coluna pelo menu de contexto. |
| 25126 | `TabWonApp._ctx_formatar_coluna(nome_col)` | Formata coluna pelo menu de contexto. |
| 25130 | `TabWonApp._on_tree_double_click(event)` | Duplo clique no separador dos títulos: autoajusta a largura das colunas; numa célula, envia o valor à calculadora (não abre edição). |
| 25141 | `TabWonApp.abrir_calculadora(valor)` | Abre (ou traz à frente) a calculadora da tela de resultados e, se houver, envia o valor. |
| 25152 | `TabWonApp._texto_celula(row_id, col_id)` | Texto exibido numa célula do resultado. |
| 25159 | `TabWonApp._copiar_valor_celula(row_id, col_id)` | Copia o valor de uma célula para a área de transferência. |
| 25164 | `TabWonApp._fechar_selecao_celula(*_)` | Fecha o campo de seleção de texto aberto sobre uma célula. |
| 25171 | `TabWonApp._on_heading_press(event)` | Início de clique/arraste no cabeçalho. |
| 25185 | `TabWonApp._segurar_cancelar()` | Cancela a espera do clique segurado no nome da coluna. |
| 25192 | `TabWonApp._segurar_disparou(ev)` | Marca o clique segurado no nome da coluna, para abrir o menu da coluna ao soltar. |
| 25199 | `TabWonApp._on_heading_motion(event)` | Arraste de coluna pelo cabeçalho. |
| 25209 | `TabWonApp._on_heading_release(event)` | Solta: ordena (clique) ou move a coluna (arraste). |
| 25248 | `TabWonApp._redesenhar_letras()` | Atualiza a linha de letras (A, B, C) acima da tabela. |
| 25283 | `TabWonApp._redesenhar_numeros()` | Atualiza a numeração das linhas. |

## TabWonApp — formatação, Funções, transposição e busca

| Linha | Função | Descrição |
|---:|---|---|
| 25305 | `TabWonApp._ordenar_pela_primeira(asc)` | Ordena pela primeira coluna (categorias), em ordem natural (números como números), mantendo o TOTAL no fim. |
| 25320 | `TabWonApp._ordenar_por(coluna)` | Ordena pela coluna clicada (alternando crescente/decrescente), inclusive a primeira coluna. |
| 25351 | `TabWonApp._opcoes_colunas_para(operacao)` | Colunas válidas para uma operação. |
| 25362 | `TabWonApp.abrir_modal_formatar_coluna_simples(col_nome)` | Modal rápido de formatação de uma coluna. |
| 25405 | `TabWonApp.abrir_modal_detalhes()` | Modal Detalhes da tabulação (título, 1ª coluna, linha TOTAL, coluna Total, troca de linhas e colunas, cores). |
| 25525 | `TabWonApp._ato_calculo(calc, colunas, params, destinos, fmt)` | Monta o ato de uma Função. |
| 25532 | `TabWonApp._nome_unico(base, reservados)` | Gera nome de coluna único (acrescenta 2, 3...). |
| 25540 | `TabWonApp._rotulo_primeira()` | Rótulo da primeira coluna. |
| 25544 | `TabWonApp._texto_da_coluna(df_sem, col)` | Valores de uma coluna como texto (inclui a 1ª coluna). |
| 25559 | `TabWonApp._calcular_texto(calc, df_sem, cols, params)` | Funções de texto (esquerda, direita, meio, concatenar). |
| 25582 | `TabWonApp._resolver_cols_calculo(cols)` | Resolve as colunas de uma Função. |
| 25591 | `TabWonApp._destinos_calculo(calc, nome, cols, params)` | Nomes das colunas criadas por uma Função. |
| 25597 | `TabWonApp._aplicar_calculo(calc, cols, params, destinos, fmt)` | Cria as colunas de uma Função. |
| 25620 | `TabWonApp._ato_exec_calculo(kw)` | Executa uma Função a partir do ato. |
| 25639 | `TabWonApp.abrir_modal_calculos()` | Abre as Funções (atalho). |
| 25642 | `TabWonApp.abrir_modal_funcoes()` | Modal Funções (ƒ). |
| 25984 | `TabWonApp._transpor_resultado(ativo)` | Troca linhas por colunas (e volta). |
| 26022 | `TabWonApp._ato_exec_transpor(kw)` | Executa a transposição a partir do ato. |
| 26027 | `TabWonApp._cor_nova_destaque_coluna()` | Próxima cor livre para destacar uma coluna (roxo, azul, verde…). |
| 26033 | `TabWonApp._definir_destaque_coluna(nome, ativo, cor, registrar, snapshot)` | Destaca ou tira o destaque de uma coluna e grava o Ato "destacar coluna" no superlog. |
| 26045 | `TabWonApp._alternar_destaque_coluna(nome, ativo)` | Destacar coluna / Remover destaque do menu da coluna. |
| 26050 | `TabWonApp._destacar_colunas_novas(antes, var)` | Destaca as colunas criadas por uma função quando a opção "Destacar coluna" está marcada. |
| 26062 | `TabWonApp._substituir_ultimo_snapshot()` | Atualiza o último ponto do desfazer com o estado atual. |
| 26069 | `TabWonApp._mover_destaque_coluna(de, para)` | Leva o destaque junto quando a coluna é renomeada. |
| 26073 | `TabWonApp._soltar_destaque_coluna(nome)` | Tira o destaque de uma coluna excluída. |
| 26076 | `TabWonApp._ato_exec_destacar_coluna(kw)` | Refaz o Ato "destacar coluna" ao aplicar um superlog. |
| 26085 | `TabWonApp._caixa_destacar_coluna(pai, **pack)` | Caixa "Destacar coluna", desmarcada, das janelas que criam colunas. |
| 26095 | `TabWonApp._tag_destaque(rotulo)` | Tag de cor de um destaque da busca. |
| 26101 | `TabWonApp._configurar_tags_destaque()` | Configura as cores dos destaques. |
| 26106 | `TabWonApp._atualizar_botoes_destaque()` | Mostra/esconde Limpar destaques e Subir/Descer destacados. |
| 26124 | `TabWonApp.limpar_destaques()` | Remove os destaques. |
| 26133 | `TabWonApp.mover_destacados()` | Leva as linhas destacadas para o topo/fim. |
| 26149 | `TabWonApp._mover_linhas(rotulos, posicao)` | Move linhas para o topo ou o fim. |
| 26161 | `TabWonApp._ato_exec_mover_linhas(kw)` | Executa o ato de mover linhas. |
| 26168 | `TabWonApp._remover_marca_busca()` | Tira a marca da célula encontrada. |
| 26176 | `TabWonApp._tela_resultado_ativa()` | Diz se a tela de resultado está visível (o Ctrl+F só funciona nela). |
| 26182 | `TabWonApp._marcar_celula(item, coluna_idx, texto)` | Destaca em laranja a célula encontrada pela busca, rola a tabela até ela e acompanha a rolagem. |
| 26197 | `TabWonApp._reposicionar_marca_busca()` | Reposiciona o destaque da célula encontrada ao rolar a tabela, escondendo-o quando sai da área visível. |
| 26208 | `TabWonApp.abrir_busca(aba)` | Janela Buscar na tabela, com as abas Pesquisa e Condicional (regras que destacam células ou linhas pelo valor). |

## TabWonApp — configurações avançadas e Estatística

| Linha | Função | Descrição |
|---:|---|---|
| 26542 | `TabWonApp.abrir_config_avancadas()` | Configurações avançadas (pasta do TabWin, menu, consultas, identificadores, cores, ícones, usuários, idioma). |
| 27252 | `TabWonApp._compartilhar_atalho(parent)` | Janela do Compartilhar atalho: procura os usuários do computador alvo e, para o usuário escolhido, copia o ícone, grava o script de logon (mapeamento da unidade, quando houver, e atalho refeito no próprio computador), cria o atalho TabWon com o ícone na Área de Trabalho e copia as dependências, com barra de progresso e opção de cancelar (durante o processamento, só o botão Cancelar fica visível); sem permissão, mostra o aviso de permissões de rede. |
| 27506 | `TabWonApp._exportar_configuracoes(parent)` | Exporta num ZIP as configurações, consultas, análises, últimas pesquisas e preferências (sem DBC, DBF ou Parquet). |
| 27534 | `TabWonApp._importar_configuracoes(parent, caminho, confirmar)` | Importa um ZIP de configurações: mostra o resumo, guarda uma cópia das atuais, junta o que falta e recarrega as consultas. |
| 27595 | `TabWonApp._ato_estatistica(est, colunas, params, destinos, fmt)` | Monta o ato de uma estatística. |
| 27603 | `TabWonApp._calcular_estat_saidas(est, cols_reais, params)` | Calcula as colunas de uma estatística. |
| 27623 | `TabWonApp._nomes_destinos(est, nome, params)` | Nomes das colunas criadas por uma estatística. |
| 27637 | `TabWonApp._aplicar_saidas_estat(est, cols_reais, params, destinos, fmt, saidas)` | Cria as colunas da estatística. |
| 27654 | `TabWonApp._ato_exec_estatistica(kw)` | Executa uma estatística a partir do ato. |
| 27672 | `TabWonApp._mostrar_relatorio_estat(titulo, texto, pai)` | Janela de relatório estatístico com Copiar. |
| 27700 | `TabWonApp.abrir_modal_estatistica()` | Modal Estatística (Ø). |

## TabWonApp — operações e edição de colunas

| Linha | Função | Descrição |
|---:|---|---|
| 27949 | `TabWonApp.abrir_modal_operacao(operacao)` | Modal de operação (+ − × ÷ % datas). |
| 28133 | `TabWonApp.abrir_modal_adicionar_coluna()` | Modal Adicionar coluna. |
| 28263 | `TabWonApp.abrir_modal_editar_colunas()` | Modal Editar/Mover colunas. |
| 28357 | `TabWonApp.abrir_modal_excluir()` | Modal Excluir linhas/colunas. |

## TabWonApp — log, cópia, exportação e nova consulta

| Linha | Função | Descrição |
|---:|---|---|
| 28424 | `TabWonApp._texto_log(incluir_ajustes, incluir_graficos)` | Texto do log com ou sem ajustes/gráficos. |
| 28436 | `TabWonApp._descricao_consulta_atual()` | Descrição da consulta salva carregada, se o superlog na tela ainda for o dela. |
| 28441 | `TabWonApp._avisar_exigencia_arquivos()` | Avisa quando a consulta exige uma quantidade fixa de arquivos. |
| 28484 | `TabWonApp._texto_log_sem_graficos()` | Log sem a seção de gráficos. |
| 28498 | `TabWonApp._texto_log_com_tag(incluir_ajustes, incluir_graficos)` | Log com a marcação de superlog. |
| 28507 | `TabWonApp._nome_ja_existe(nome, ignorar_idx)` | Verifica nome de consulta repetido. |
| 28513 | `TabWonApp.salvar_log()` | Janela Salvar consulta. |
| 28591 | `TabWonApp.copiar_log()` | Copia o log simples. |
| 28604 | `TabWonApp.copiar_super_log()` | Copia o superlog. |
| 28612 | `TabWonApp.abrir_modal_copiar()` | Menu/modal de cópia da tabela. |
| 28672 | `TabWonApp._texto_puro_vertical()` | Tabela como texto puro vertical (WhatsApp). |
| 28692 | `TabWonApp._copiar_imagem_tabela()` | Gera PNG da tabela + log e copia. |
| 28790 | `TabWonApp._montar_log(regs, tempo, erros)` | Monta o log da tabulação (opções, seleções, arquivos, registros, tempo). |
| 28831 | `TabWonApp._abrir_escolha_campos_registros()` | Janela Escolhe Campos de Salvar registros. |
| 28990 | `TabWonApp._executar_exportacao_registros(caminho, campos, tamanhos, ctx)` | Executa a gravação dos registros com progresso. |
| 29052 | `TabWonApp._filtrar_registros(df, ctx)` | Aplica os filtros da consulta aos registros. |
| 29077 | `TabWonApp._gravar_registros_xlsx(caminho, campos, tamanhos, ctx, progresso, cancelado)` | Grava os registros em XLSX. |
| 29157 | `TabWonApp._sanitizar_nome_planilha(nome)` | Limpa o nome da aba do Excel. |
| 29162 | `TabWonApp._celulas_resultado()` | Títulos e células formatadas da tabela de resultado, usados no CSV e no TXT alinhado. |
| 29176 | `TabWonApp._exportar_com_log(caminho, formato, com_log)` | Grava o resultado em XLSX (formatado, com o log), CSV ou TXT com as colunas alinhadas; no CSV e no TXT, o log é opcional. |
| 29201 | `TabWonApp._preencher_planilha_resultado(ws)` | Escreve a tabela de resultado (títulos, formatos, TOTAL e log) numa planilha do openpyxl; usado na exportação XLSX e no lote. |
| 29250 | `TabWonApp._aplicar_destaques_planilha(ws, df, cols, start_row)` | Leva para o XLSX as cores das linhas, células e colunas destacadas. |
| 29281 | `TabWonApp._mostrar_sucesso_export(caminho, abrir_arquivo, abrir_pasta, parent)` | Janela 'Salvo com sucesso' (abrir arquivo/diretório) e registra em Baixados. |
| 29304 | `TabWonApp.exportar_xlsx()` | Exportar XLSX (Ctrl+E). |
| 29321 | `TabWonApp.exportar_csv()` | Exportar CSV (Ctrl+Shift+E). |
| 29338 | `TabWonApp._html_tabela(incluir_log)` | Tabela em HTML (cópia formatada). |
| 29379 | `TabWonApp._html_clipboard(html)` | Coloca HTML na área de transferência do Windows. |
| 29402 | `TabWonApp.nova_consulta()` | Volta à seleção mantendo o superlog e os gráficos. |
| 29509 | `TabWonApp.finalizar_erro(msg)` | Mostra erro do processamento e volta à seleção. |
| 29534 | `_grupo_processo()` | Identificador do grupo de guias deste TabWon (processo e hora de abertura). |
| 29539 | `_limite_instancias(cfg)` | Quantas guias podem ficar abertas ao mesmo tempo, conforme o INI (padrão 5, de 1 a 9). |
| 29545 | `_pasta_sessoes()` | Pasta local onde ficam as sessões das guias abertas (LOCALAPPDATA\TabWon\sessoes no Windows); cria se não existir. |
| 29555 | `_travar_arquivo(caminho)` | Abre e trava o arquivo .lock da sessão; devolve o arquivo aberto ou None se outro processo já o trava. |
| 29575 | `_soltar_trava(f)` | Solta a trava e fecha o arquivo .lock. |
| 29590 | `_sessao_viva(ident)` | Diz se a sessão ainda pertence a um TabWon aberto (a trava do .lock está em uso). |
| 29599 | `_ler_json_sessao(caminho)` | Lê o JSON de uma sessão; None quando não existe ou está inválido. |
| 29605 | `_gravar_json_sessao(caminho, dados)` | Grava o JSON da sessão de forma segura (arquivo temporário, gravação em disco e troca). |
| 29615 | `_apagar_sessao(ident)` | Apaga os arquivos .json, .lock e .cmd de uma sessão. |
| 29622 | `_sessoes_do_disco()` | Lista as sessões gravadas na pasta de sessões, com grupo e número da guia. |
| 29633 | `_decimal_de_texto(texto)` | Lê um número escrito como na tabela (1.234,5 · 10% · -3) e devolve um Decimal; None se não for número. |
| 29649 | `class _BotaoTexto` | Botão que mostra o texto como está, sem a troca automática por ícone. |
| 29650 | `_BotaoTexto.__init__(master, **kw)` | Marca o botão para o gancho de ícones ignorá-lo. |
| 29656 | `class _Calculadora` | Calculadora simples da tela de resultados, com memória, porcentagem e cópia do valor. |
| 29659 | `_Calculadora.__init__(app)` | Monta a janela: visor, linha da memória com Copiar e o teclado de 6 × 4 teclas, com os atalhos de teclado. |
| 29740 | `_Calculadora.existe()` | Diz se a janela da calculadora ainda existe. |
| 29744 | `_Calculadora.fechar()` | Fecha a calculadora. |
| 29749 | `_Calculadora._vigiar()` | A cada 400 ms, fecha a calculadora fora da tela de resultados e a esconde ou mostra junto com a guia. |
| 29764 | `_Calculadora._valor_entrada()` | Valor do visor como Decimal. |
| 29769 | `_Calculadora._formatar(v)` | Formata o valor com até 16 dígitos, separador de milhar e vírgula (notação científica fora do alcance). |
| 29784 | `_Calculadora._agrupar(s)` | Põe o separador de milhar no número que está sendo digitado. |
| 29792 | `_Calculadora._texto_valor(v)` | Texto do valor sem separador de milhar (usado em Copiar e na entrada). |
| 29796 | `_Calculadora._atualizar()` | Atualiza o visor, o indicador M e as teclas MC e MR. |
| 29804 | `_Calculadora._definir_valor(v, novo)` | Põe um valor calculado no visor como operando. |
| 29810 | `_Calculadora._ajustar_fonte_visor()` | Diminui a letra do visor até o texto caber (números longos e mensagens de erro). |
| 29819 | `_Calculadora._mostrar_erro(msg)` | Mostra um erro (divisão por zero, entrada inválida) e zera a conta. |
| 29825 | `_Calculadora._sair_do_erro()` | Sai do estado de erro na próxima tecla. |
| 29829 | `_Calculadora.digito(d)` | Tecla de número. |
| 29841 | `_Calculadora.virgula()` | Tecla da vírgula decimal. |
| 29850 | `_Calculadora.apagar()` | Backspace: apaga o último dígito digitado. |
| 29857 | `_Calculadora.limpar_entrada()` | CE: zera só a entrada. |
| 29862 | `_Calculadora.limpar_tudo()` | C: zera a conta inteira (a memória continua). |
| 29868 | `_Calculadora.inverter_sinal()` | ±: troca o sinal do valor. |
| 29876 | `_Calculadora._calcular(a, op, b)` | Faz a operação ÷, ×, − ou + com Decimal; erro na divisão por zero. |
| 29889 | `_Calculadora.operar(op)` | Tecla de operação: calcula o que estava pendente e guarda a nova operação. |
| 29901 | `_Calculadora.igual()` | Tecla =: conclui a conta; repetida, repete a última operação. |
| 29920 | `_Calculadora.porcento()` | %: com + ou − pendente, porcentagem do primeiro valor; senão, divide por 100. |
| 29928 | `_Calculadora.unaria(tipo)` | Inverso, quadrado ou raiz quadrada do valor do visor. |
| 29946 | `_Calculadora.mem_limpar()` | MC: zera a memória. |
| 29950 | `_Calculadora.mem_ler()` | MR: traz o valor da memória para o visor. |
| 29954 | `_Calculadora.mem_somar()` | M+: soma o valor do visor à memória. |
| 29958 | `_Calculadora.mem_subtrair()` | M−: subtrai o valor do visor da memória. |
| 29962 | `_Calculadora.copiar()` | Copia o valor do visor, sem separador de milhar, e mostra "Copiado:" por um instante. |
| 29972 | `_Calculadora.colar()` | Ctrl+V: cola um número da área de transferência. |
| 29977 | `_Calculadora.receber(v, focar)` | Recebe um valor (duplo clique numa célula) como nova entrada e, com focar, traz a calculadora à frente. |
| 29987 | `_Calculadora._tecla(e)` | Leva as teclas digitadas (números, operações, Enter, Esc, Delete, F9…) para as funções da calculadora. |
| 30009 | `_arquivo_icone()` | Caminho do `TabWon_icos.ico` (o de `TabWon_configs` ou, se faltar, o que vai dentro do executável), ou `None`. |
| 30016 | `_carregar_icones_windows()` | No Windows, carrega o ícone grande e o pequeno do `TabWon_icos.ico` nos tamanhos do sistema (LoadImageW); se não conseguir, tira do próprio executável (ExtractIconExW). |
| 30044 | `_definir_id_do_aplicativo()` | Define o identificador do aplicativo no Windows (AppUserModelID) antes de criar as janelas, para a barra de tarefas usar o ícone do TabWon. |
| 30052 | `_aplicar_icone_windows(janela, redesenhar)` | No Windows, aplica o ícone do TabWon à janela e à classe das janelas do Tk, para aparecer na barra e no Gerenciador de Tarefas; com `redesenhar`, redesenha a moldura da janela para o ícone aparecer na hora na barra de título. Usa a janela de nível superior (GetAncestor) e os ícones de `_carregar_icones_windows`. |
| 30088 | `_icone_ao_mapear(evento)` | Ao aparecer uma janela (evento Map da classe Toplevel), aplica o ícone do TabWon e redesenha a moldura; ignora dicas e janelas sem moldura. |
| 30106 | `_instalar_icones_nas_janelas(raiz)` | Liga `_icone_ao_mapear` a todas as janelas do programa (uma vez por execução), para o ícone aparecer em todos os modais, na barra de tarefas e no Gerenciador de Tarefas. |
| 30116 | `_tempo_duplo_clique()` | Intervalo do duplo clique configurado no Windows (padrão 0,5 s). |
| 30129 | `_assinatura_arquivo(caminho)` | Data (ns) e tamanho de um arquivo, para saber se ele mudou; None se não existir. |
| 30136 | `_instancia_de(widget)` | Janela de guia a que pertence um widget (sobe pelos pais). |
| 30147 | `_app_viva(app)` | Diz se a janela da guia ainda existe e não foi fechada. |
| 30152 | `_janela_ativa()` | Janela visível da guia ativa (ou de outra guia), para servir de dona de diálogos. |
| 30161 | `_despachar_atalho(evento, seq)` | Entrega um atalho de teclado só à guia onde ele foi digitado. |
| 30175 | `_instalar_despachante(raiz, seq)` | Liga uma vez o atalho global que repassa a tecla à guia certa. |
| 30183 | `class _JanelaInstancia` | Janela de uma guia do TabWon no mesmo processo, com atalhos próprios e tarefas agendadas que param quando ela fecha. |
| 30184 | `_JanelaInstancia.__init__(raiz)` | Cria a janela da guia sobre a raiz oculta do TabWon. |
| 30189 | `_JanelaInstancia.bind_all(sequence, func, add)` | Registra um atalho só para esta guia (ou lista os atalhos dela). |
| 30198 | `_JanelaInstancia.unbind_all(sequence)` | Remove um atalho desta guia. |
| 30201 | `_JanelaInstancia.after(ms, func, *args)` | Agenda uma tarefa que não roda se a guia já foi fechada. |
| 30210 | `_JanelaInstancia.destroy()` | Fecha a janela e tira a guia da lista; fechada a última, encerra o TabWon. |
| 30216 | `_instancia_destruida(janela)` | Atualiza a lista de guias quando uma janela é fechada e encerra o TabWon se não sobrar nenhuma. |
| 30226 | `_mostrar_instancia(alvo, origem)` | Mostra a guia alvo no mesmo lugar e tamanho (ou maximizada) da origem e esconde a origem. |
| 30250 | `_atualizar_todas_barras()` | Redesenha as abas de guias de todas as guias abertas. |
| 30256 | `_segundos_desde_inicio_processo()` | Segundos desde o início do processo do TabWon, para o registro do tempo de abertura. |
| 30281 | `_fora_das_configuracoes(nome)` | Diz se um arquivo fica fora da exportação de configurações (DBC, DBF, Parquet, temporários e executáveis). |
| 30286 | `_pasta_backup_configs()` | Pasta das cópias das configurações feitas antes de cada importação. |
| 30290 | `_arquivos_configuracoes()` | Lista os arquivos que entram na exportação de configurações, com o caminho dentro do ZIP. |
| 30312 | `_caminho_importacao_valido(nome)` | Confere se um caminho do ZIP de configurações é permitido (sem sair das pastas previstas). |
| 30325 | `_data_br(texto)` | Data e hora AAAA-MM-DD HH:MM:SS em DD/MM/AAAA HH:MM. |
| 30330 | `_sufixo_livre(nome, ocupados)` | Acrescenta (2), (3)… ao nome enquanto ele já estiver em uso. |
| 30339 | `_plano_importacao(conteudo)` | Compara o ZIP com o que já existe e monta o que será importado (INI, consultas, SQL, análises e arquivos), com o resumo. |
| 30409 | `_copia_configuracoes_atuais()` | Grava um ZIP das configurações atuais antes de importar (guarda as 10 últimas). |
| 30430 | `_aplicar_importacao(plano)` | Grava o que foi importado, mantendo a pasta do TabWin local quando a do ZIP não existe neste computador. |

## Inicialização e loader

| Linha | Função | Descrição |
|---:|---|---|
| 30462 | `_avisar_loader()` | Avisa o loader (TabWon.exe) que a janela está pronta, acionando o evento cujo nome vem em `TABWON_LOADER_EVENTO`. Sem loader, não faz nada. |

_Total: 924 funções, métodos e classes._