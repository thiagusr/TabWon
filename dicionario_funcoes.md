# TabWon 1.00.6 — Referência das funções do código-fonte

Referência rápida das funções e classes do `TabWon.py`, na ordem em que aparecem no arquivo. Os números de linha valem para a versão 1.00.6, entregue em 10/12/2026; funções internas (definidas dentro de outras) não estão listadas.

## Visão geral

- **Arquivo único:** `TabWon.py` (Python 3, tkinter). Ponto de entrada no fim do arquivo: cria `tk.Tk()` e `TabWonApp(root)` e, quando a janela fica pronta, avisa o loader (`_avisar_loader`).
- **Dependências:** pandas, numpy, openpyxl, pyarrow, duckdb (Consultor SQL), matplotlib (gráficos), Pillow (logo/imagens), pywin32 opcional (área de transferência).
- **Pastas:** `TabWon_configs/` da pasta do TabWon (INI, paletas, .lng, ajuda, ícones, `TabWonDBC.exe` para conversão rápida), a pasta visível `TabWon_parquet/` ao lado do executável (cache Parquet dos DBCs) e `TabWon_configs/` da pasta do TabWin (consultas salvas, contextos das Análises cruzadas em `TabWon_analises.json`, histórico SQL, `.usuarios/` e `.backups_consultas/`). Quando a pasta do TabWin não é configurada, as duas são a mesma.
- **Pasta base:** `PASTA_SCRIPT` é a pasta do `TabWon.py` ou, no executável (PyInstaller), a pasta do `TabWon.exe`. DEFs, CNVs e `TabWon_configs` ficam sempre do lado de fora; dentro do .exe vão só o código e o `TabWon_icos.ico` (usado se o de fora faltar).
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
| 144 | `_migrar_cache_antigo(antigo, novo)` | Move o cache Parquet das versões anteriores (`TabWon_configs/.cache_dbc`) para a pasta visível `TabWon_parquet`, juntando os índices se as duas existirem. |
| 228 | `_log(msg)` | Registra uma mensagem com data/hora no registro de eventos da sessão (usado no relatório de problema). |
| 235 | `_normalizar_texto(texto)` | Remove acentos, deixa minúsculo e apara espaços; base de todas as comparações de texto. |
| 241 | `_prefixo_alinhado(prefixo, widget)` | Completa um prefixo (S ▶, L ▶, Q ▶) com espaços até a mesma largura em pixels, para alinhar listas. |
| 259 | `centralizar(janela, parent)` | Centraliza uma janela sobre a janela-mãe (ou na tela) e a traz para frente. |
| 279 | `_bind_escape(janela)` | Faz a tecla Esc fechar a janela. |

## Motor de tema (cores claro/escuro)

| Linha | Função | Descrição |
|---:|---|---|
| 414 | `_para_hex(v)` | Converte qualquer cor do Tk (nome ou #rgb) em #rrggbb. |
| 432 | `_cor_heuristica(tipo, h)` | Calcula a cor equivalente no tema atual quando a cor não está na paleta (clareia/escurece por tipo de uso). |
| 446 | `_traduzir_cor(tipo, v)` | Troca uma cor 'de fábrica' pela cor correspondente da paleta/modo ativos. |
| 457 | `_tipo_opcao(k)` | Classifica uma opção de widget (bg, fg, select, highlight...) para saber como recolorir. |
| 464 | `_traduzir_dict(d)` | Aplica _traduzir_cor a todas as opções de cor de um dicionário de configuração. |
| 480 | `_cores_de(d)` | Extrai apenas as opções de cor de um dicionário de configuração. |
| 496 | `_options_tema(cnf, kw)` | Gancho no _options do Tk: traduz as cores antes de criar/configurar qualquer widget. |
| 504 | `_configure_tema(cmd, cnf, kw)` | Gancho no configure: guarda as cores originais pedidas e aplica as do tema. |
| 521 | `_opcoes_cor_widget(w)` | Lista as opções de cor que um widget aceita. |
| 530 | `_cor_bruta(w, opcao, valor)` | Lê o valor de uma opção diretamente no Tcl, sem passar pelos ganchos. |
| 535 | `_tematizar_widget(w, recolorir)` | Recolore um widget segundo o tema atual, guardando as cores originais. |
| 546 | `_bw_init_tema(master, widgetName, cnf, kw, extra)` | Gancho na criação de widgets: registra cores originais e tematiza na hora. |
| 555 | `_tv_tag_tema(tagname, option, **kw)` | Gancho em Treeview.tag_configure: traduz as cores das tags (zebra, destaques). |
| 563 | `_create_text_tema(*args, **kw)` | Gancho em Canvas.create_text: traduz a cor do texto. |
| 576 | `_canvas_create_tema(itemType, args, kw)` | Gancho na criação de itens de Canvas: registra e traduz cores. |
| 587 | `_canvas_delete_tema(*args)` | Gancho em Canvas.delete: limpa o registro de cores dos itens apagados. |
| 599 | `_lb_delete_tema(first, last)` | Gancho em Listbox.delete: limpa as cores registradas por item. |

## Multilíngue (i18n)

| Linha | Função | Descrição |
|---:|---|---|
| 2848 | `_i18n_desescapar(v)` | Converte \n, \t e aspas escapadas de um texto do .lng. |
| 2859 | `_ler_lng(caminho)` | Lê um arquivo .lng e devolve o dicionário CHAVE → texto. |
| 2884 | `_nome_idioma(caminho)` | Lê o nome exibido do idioma (Idioma_nome) no cabeçalho de um .lng. |
| 2898 | `_codigo_idioma(arquivo)` | Extrai o código (PTBR, ENUS...) do nome do arquivo .lng. |
| 2903 | `_i18n_definir(arquivo)` | Ativa um idioma: monta a tabela de tradução a partir do .lng e dos textos embutidos. |
| 2932 | `_i18n_nucleo(s)` | Traduz um texto exato ou um modelo com variáveis ({1}, {2}). |
| 2952 | `_i18n_um(s)` | Traduz um texto preservando prefixos (emoji, espaços) e sufixos. |
| 2967 | `_t(s)` | Função principal de tradução; aceita textos com várias linhas e usa cache. |
| 2984 | `_i18n_livre(w)` | Indica se um widget está marcado para não ser traduzido (ex.: tabelas de dados). |
| 3005 | `_cb_get_i18n()` | Gancho em Combobox.get: devolve o valor original (em português) do item escolhido. |
| 3011 | `_cb_set_i18n(value)` | Gancho em Combobox.set: mostra o texto traduzido guardando o original. |
| 3019 | `_cb_valores_i18n(d)` | Traduz a lista de valores de um Combobox mantendo o mapa para os originais. |
| 3035 | `_options_i18n(cnf, kw)` | Gancho no _options: traduz text, values e afins antes de chegar ao Tk. |
| 3056 | `_cget_i18n(key)` | Gancho no cget: devolve o texto original quando o widget mostra a tradução. |
| 3066 | `_wm_title_i18n(string)` | Gancho no title() das janelas: traduz o título. |
| 3076 | `_tv_heading_i18n(column, option, **kw)` | Gancho em Treeview.heading: traduz títulos de colunas. |
| 3083 | `_tv_insert_i18n(parent, index, iid, **kw)` | Gancho em Treeview.insert: traduz o texto dos itens (exceto em tabelas de dados). |
| 3094 | `_tv_item_i18n(item, option, **kw)` | Gancho em Treeview.item: traduz o texto ao alterar um item. |
| 3105 | `_nb_reg(child, kw)` | Registra o texto original de uma aba de Notebook e o traduz. |
| 3114 | `_nb_add_i18n(child, **kw)` | Gancho em Notebook.add. |
| 3118 | `_nb_insert_i18n(pos, child, **kw)` | Gancho em Notebook.insert. |
| 3122 | `_nb_tab_i18n(tab_id, option, **kw)` | Gancho em Notebook.tab. |
| 3142 | `_retraduzir(w)` | Percorre a árvore de widgets e reaplica a tradução (troca de idioma sem reiniciar). |
| 3174 | `_idiomas_disponiveis(cfg)` | Lista os idiomas liberados no INI cujos arquivos existem. |
| 3184 | `_idioma_efetivo(cfg, prefs)` | Decide o idioma do usuário (preferência pessoal ou padrão da instalação). |
| 3195 | `_arquivo_por_idioma(caminho)` | Escolhe a versão do arquivo no idioma ativo (ex.: TabWon_ajuda_ENUS.txt). |

## Ícones PNG, Baixados e Últimas pesquisas

| Linha | Função | Descrição |
|---:|---|---|
| 3263 | `_norm_txt_ic(v)` | Normaliza o texto de um botão para procurar o ícone pelo texto (Fechar, Cancelar...). |
| 3269 | `_icone_espaco()` | Cria a imagem transparente de 1 px que iguala a altura de botões sem ícone. |
| 3281 | `_icone_fixo(w, nome)` | Força um ícone específico em um widget (ex.: tipos de gráfico). |
| 3288 | `_eh_simbolo_ic(tok)` | Diz se um trecho de texto é um símbolo/emoji (candidato a virar ícone PNG). |
| 3297 | `_modelos_icones_achados()` | Lista os modelos de ícones existentes na pasta icones (pelos *_claro.png). |
| 3305 | `_modelos_icones_disponiveis(cfg)` | Lista os modelos liberados no INI que existem na pasta. |
| 3313 | `_modelo_icones_efetivo(cfg, prefs)` | Decide o modelo de ícones do usuário (preferência, padrão da instalação ou Emoji). |
| 3324 | `_definir_modelo_icones(modelo)` | Ativa um modelo de ícones (vazio = emoji). |
| 3328 | `class _FolhaPIL` | Folha de ícones aberta pelo PIL, de onde cada ícone é recortado sem decodificar a folha no Tk. |
| 3329 | `_FolhaPIL.__init__(caminho)` | Abre a folha PNG em RGBA. |
| 3333 | `_FolhaPIL.width()` | Largura da folha. |
| 3335 | `_FolhaPIL.height()` | Altura da folha. |
| 3337 | `_FolhaPIL.recortar(x, y, lado, altura)` | Recorta um ícone e devolve a imagem para o Tk. |
| 3341 | `_abrir_folha_png(caminho)` | Abre uma folha de ícones pelo PIL (ou pelo Tk, se o PIL faltar). |
| 3348 | `_recortar_folha(folha, x, y, lado)` | Recorta um ícone de uma folha aberta pelo PIL ou pelo Tk. |
| 3355 | `_folha_icones(modelo, escuro)` | Carrega (com cache) a folha PNG do modelo para o modo claro ou escuro. |
| 3368 | `_icone(nome, secao, modelo, escuro)` | Recorta e devolve um ícone de 24 px da folha (parte A, B ou C), com cache. |
| 3393 | `_icone_alerta(tipo)` | Devolve o ícone de 48 px de informação, aviso, erro ou pergunta. |
| 3414 | `_secao_cor(w, cor)` | Escolhe a parte da folha pela cor de fundo: A (neutro claro), B (escuro) ou C (colorido claro). |
| 3424 | `_secao_widget(w)` | Aplica _secao_cor à cor de fundo de um widget. |
| 3429 | `_icone_em_botao(btn, nome, texto)` | Transforma um botão em botão só com ícone (ou volta ao texto no modo Emoji). |
| 3451 | `_ic_aplicar_imagem(w)` | Coloca/retira a imagem automática de um widget, ajustando a largura em pixels. |
| 3489 | `_ic_cnf(d)` | Decide o ícone automático pelo texto (emoji no início/fim, seta sozinha, palavra como Fechar) ou espaçador. |
| 3546 | `_ic_menu(d)` | Troca o emoji dos itens de menu por ícone PNG. |
| 3560 | `_options_icones(cnf, kw)` | Gancho no _options que aplica a troca automática de emoji por ícone. |
| 3577 | `_bw_init_ic(*a, **k)` | Gancho na criação de widgets que aplica a imagem automática. |
| 3582 | `_configure_ic(cmd, cnf, kw)` | Gancho no configure que atualiza o ícone quando muda texto ou cor de fundo. |
| 3595 | `_cget_ic(key)` | Gancho no cget que devolve o texto original (com emoji) em vez do exibido. |
| 3615 | `_wm_title_ic(string)` | Gancho no title() que tira o emoji dos títulos das janelas quando há modelo de ícones. |
| 3625 | `_reaplicar_icones(raiz)` | Percorre as janelas e reaplica ícones (troca de modelo ou de modo de cor). |
| 3646 | `_vivo(w)` | Verifica se um widget ainda existe. |
| 3651 | `_arquivo_baixados()` | Caminho do JSON de arquivos baixados do usuário. |
| 3655 | `_ler_baixados()` | Lê a lista de arquivos salvos pelo TabWon. |
| 3663 | `_gravar_baixados(lista)` | Grava a lista de baixados (máximo 40). |
| 3672 | `_arquivo_recentes()` | Caminho do JSON de últimas pesquisas do usuário. |
| 3676 | `_ler_recentes()` | Lê as últimas pesquisas. |
| 3684 | `_gravar_recentes(lista)` | Grava as últimas pesquisas (máximo 10). |

## Paletas, tema e estilos ttk

| Linha | Função | Descrição |
|---:|---|---|
| 3693 | `_caminho_paleta(arquivo)` | Resolve o caminho de um arquivo de paleta de cores. |
| 3700 | `_ler_paleta(arquivo)` | Lê uma paleta (.ini de cores) com cache por data de modificação. |
| 3732 | `_sistema_escuro()` | Consulta o registro do Windows para saber se o sistema está em modo escuro. |
| 3744 | `_definir_tema(arquivo, modo)` | Ativa paleta e modo (claro, escuro, automático) no dicionário global de tema. |
| 3755 | `_retematizar(w)` | Recolore toda a árvore de widgets com o tema atual. |
| 3801 | `_cores_popdown()` | Cores de fundo, texto e seleção das listas suspensas no tema atual. |
| 3807 | `_recolorir_popdowns(root)` | Repinta as listas suspensas já abertas uma vez, para que acompanhem a troca entre claro e escuro. |
| 3825 | `_aplicar_estilos_ttk(root)` | Configura os estilos ttk (Treeview, Combobox, Notebook, Progressbar) com as cores do tema. |

## INI, consultas salvas e preferências do usuário

| Linha | Função | Descrição |
|---:|---|---|
| 3881 | `_ocultar_pasta(caminho)` | Marca uma pasta como oculta no Windows. |
| 3891 | `_ini_definir(texto, secao, chave, valor, comentario)` | Altera/insere uma chave numa seção do texto do INI, preservando comentários. |
| 3924 | `class _TravaConsultas` | Trava de arquivo para gravação simultânea do arquivo de consultas salvas. |
| 3925 | `_TravaConsultas.__init__(caminho, espera)` | Guarda o caminho da trava e o tempo máximo de espera. |
| 3928 | `_TravaConsultas.__enter__()` | Espera e cria o arquivo de trava (com PID e hora). |
| 3954 | `_TravaConsultas.__exit__(*a)` | Remove a trava. |
| 3965 | `_backup_consultas(forcar, manter)` | Copia o arquivo de consultas salvas para .backups_consultas (mantém as 40 últimas). |
| 3984 | `_ler_blocos_consultas()` | Lê o arquivo de consultas salvas e separa em blocos. |
| 3990 | `_anexar_consultas(texto)` | Acrescenta consultas ao arquivo com trava e backup. |
| 4000 | `_cor_entrada_consulta(entrada)` | Cor de uma consulta salva nas listas: a do identificador ou, se privada, fundo escuro com texto amarelo. |
| 4008 | `_colorir_lista_consultas(lb, entradas)` | Pinta as linhas de uma lista de consultas salvas com as cores dos identificadores e destaca as privadas. |
| 4026 | `_mesmo_usuario(a, b)` | Compara dois nomes de usuário do Windows sem diferenciar maiúsculas e minúsculas. |
| 4030 | `_meta_consulta(bloco)` | Lê o cabeçalho de uma consulta salva: nome (`identificacao:`), criador (`criador:`), dono quando privada (`privado:`) e descrição (`descricao:`). |
| 4045 | `_corpo_consulta(bloco)` | Devolve o texto da consulta salva sem as linhas de cabeçalho (nome, criador e privacidade). |
| 4052 | `_cabecalho_consulta(nome, privado, criador, dono, descricao)` | Monta o cabeçalho de uma consulta nova: nome, criador, o dono se privada e a descrição, se houver. |
| 4061 | `_remontar_consulta(bloco, nome, privado, dono, criador, descricao)` | Refaz o cabeçalho de uma consulta salva para renomear, publicar, torná-la privada ou mudar a descrição, mantendo o corpo. |
| 4076 | `_consulta_visivel(bloco, usuario)` | Diz se a consulta aparece para o usuário: as públicas para todos, as privadas só para o dono. |
| 4081 | `_nome_privado(nome)` | Troca o identificador do nome pelo identificador Particular. |
| 4085 | `_gravar_blocos_consultas(blocos)` | Regrava o arquivo de consultas salvas com trava e cópia de segurança. |
| 4095 | `_usuarios_conhecidos(incluir_eu)` | Lista os usuários que já usaram o TabWon na pasta (arquivos de `.usuarios`), com o nome de cada um. |
| 4116 | `_rotulo_usuario(us, nome)` | Texto de exibição de um usuário: "Nome (usuário)" ou só o usuário. |
| 4120 | `_contar_itens_privados_usuario(usuario)` | Conta as consultas e análises salvas privadas de um usuário. |
| 4130 | `_excluir_itens_privados_usuario(usuario)` | Apaga as consultas e análises salvas privadas de um usuário (usado em Excluir minhas configurações); públicos e cópias de outros ficam. |
| 4284 | `_pasta_downloads()` | Pasta Downloads do usuário (pelo Windows; se não houver, a pasta do usuário). |
| 4300 | `_formas_caminho(caminho)` | Formas normalizadas de um caminho (absoluto e real), para comparar unidades mapeadas e caminhos de rede. |
| 4308 | `_caminho_dentro(caminho, pasta)` | Diz se um caminho está dentro de uma pasta ou de uma subpasta dela. |
| 4315 | `_usuario_atual()` | Nome do usuário do Windows, limpo para nome de arquivo. |
| 4324 | `_arquivo_prefs()` | Caminho do INI de preferências do usuário. |
| 4327 | `_caminho_pasta_tabwin(valor)` | Converte o valor do INI no caminho da pasta do TabWin (vazio = pasta do TabWon; caminho relativo = a partir da pasta do TabWon). |
| 4334 | `_definir_pasta_tabwin(valor)` | Ativa a pasta do TabWin: troca `PASTA_TABWIN`, `PASTA_DADOS` e os caminhos das consultas salvas, das preferências, das cópias de segurança e do histórico SQL. |
| 4350 | `_contar_defs(pasta)` | Conta os arquivos DEF de uma pasta (-1 se não der para ler). |
| 4355 | `_pasta_gravavel(pasta)` | Testa se é possível gravar numa pasta (cria e apaga um arquivo de teste). |
| 4366 | `_gravar_pasta_tabwin_ini(valor)` | Grava a pasta do TabWin na seção [pastas] do TabWon_configs.ini. |
| 4377 | `_separador_valido(v)` | Valida o separador da marcação múltipla nas seleções (um caractere, sem letra, número, espaço ou #; padrão ;). |
| 4382 | `_ler_config_ini()` | Lê o TabWon_configs.ini (menu, consultas, organização, cores, idioma, ícones e pasta do TabWin), com padrões e migrações; na primeira execução, cria o arquivo com as configurações iniciais (o instalador não o grava). |
| 4601 | `_saudacao_por_horario(agora)` | Bom dia / Boa tarde / Boa noite. |
| 4609 | `_limpar_nome_usuario(nome)` | Limpa o nome digitado (uma linha, espaços simples, até 50 caracteres). |
| 4613 | `_ler_prefs_usuario()` | Lê as preferências do usuário (nome, paleta, modo, idioma, ícones, zoom...). |
| 4644 | `_gravar_prefs_usuario(prefs)` | Grava as preferências do usuário. |
| 4673 | `_excluir_prefs_usuario()` | Apaga o arquivo de preferências do usuário. |

## Dicas (tooltip) e diálogos

| Linha | Função | Descrição |
|---:|---|---|
| 4678 | `class Tooltip` | Dica flutuante exibida ao passar o mouse. |
| 4679 | `Tooltip.__init__(widget, texto, delay)` | Liga a dica a um widget. |
| 4687 | `Tooltip._enter(event)` | Agenda a exibição. |
| 4691 | `Tooltip._leave(event)` | Cancela/oculta. |
| 4693 | `Tooltip._cancel()` | Cancela o agendamento. |
| 4698 | `Tooltip._show()` | Cria a janelinha da dica posicionada perto do mouse, dentro da tela. |
| 4732 | `Tooltip._hide()` | Fecha a dica. |
| 4739 | `_adicionar_tooltip(widget, texto)` | Atalho para criar um Tooltip. |
| 4744 | `class _DicaFlutuante` | Dica flutuante usada nas listas: mostra um texto ao lado do item sob o mouse. |
| 4745 | `_DicaFlutuante.__init__(dono)` | Guarda o widget dono da dica. |
| 4748 | `_DicaFlutuante.mostrar(texto, x, y, esquerda)` | Mostra a dica na posição dada, sempre por cima e dentro da tela (vai para a esquerda quando não cabe). |
| 4771 | `_DicaFlutuante.esconder()` | Fecha a dica. |
| 4778 | `_dica_itens_lista(lb, texto_de)` | Liga a uma Listbox uma dica por item, com o texto devolvido por texto_de(índice). |
| 4810 | `_desc_escapar(s)` | Prepara a descrição da consulta para uma linha só do arquivo (limita a 300 caracteres e codifica as quebras de linha). |
| 4815 | `_desc_ler(s)` | Volta a descrição gravada ao texto original, com as quebras de linha. |
| 4829 | `_cond_numero(texto)` | Lê um número ou uma data como aparecem na tabela (1.234,5 · 10% · 31/12/2026); None quando não é número nem data. |
| 4856 | `_cond_casa(op, texto, v1, n1, n2)` | Diz se o valor exibido de uma célula atende à condição da regra condicional. |
| 4886 | `_janela_mae(parent)` | Descobre a janela que deve ser dona de um diálogo (a que tem foco/grab ou a instância ativa). |
| 4904 | `_dialogo(titulo, mensagem, botoes, icone, parent, padrao, cancelar, detalhe, cor_titulo)` | Diálogo próprio do TabWon (substitui messagebox), com ícone PNG, botões, detalhe e cor opcional do título. |
| 4991 | `_mb_substituto(nome)` | Cria as versões de showinfo/askyesno etc. que usam _dialogo. |

## Datas e formatação de valores

| Linha | Função | Descrição |
|---:|---|---|
| 5036 | `parse_data_qualquer(txt)` | Converte texto em data aceitando vários formatos (dd/mm/aaaa, aaaa-mm-dd, aaaamm...). |
| 5059 | `formatar_br(valor)` | Formata número no padrão brasileiro (1.234,5). |
| 5069 | `_formatar_numero(num, casas, milhar)` | Formata número com casas decimais e separador de milhar. |
| 5082 | `_formatar_valor(valor, formato)` | Formata um valor conforme o formato da coluna (número, moeda, %, data, texto). |
| 5124 | `_texto_planilha(v)` | Tira de um texto os caracteres de controle que o Excel não aceita. |
| 5130 | `_gravar_txt_alinhado(df, destino)` | Grava um resultado em texto com as colunas alinhadas por espaços (números à direita, datas em dd/mm/aaaa). |
| 5160 | `_gravar_df_arquivo(df, destino)` | Grava um resultado em XLSX, CSV ou TXT (colunas alinhadas) sem caracteres de controle, num arquivo provisório trocado só no fim. |
| 5189 | `_openpyxl_format(fmt)` | Converte o formato de coluna do TabWon em formato numérico do Excel. |
| 5214 | `_descricao_formato_legivel(fmt)` | Descreve um formato em texto (ex.: 'Moeda, 2 casas'). |
| 5235 | `carregar_imagem_com_fundo(img_path, max_h, bg_hex)` | Carrega uma imagem (logo) redimensionada e mesclada com a cor de fundo. |
| 5258 | `_ler_index_ini(caminho)` | Lê o índice do cache Parquet (TabWon_Parquet.ini) e devolve um dicionário por DBC. |

## Cache, DBC e CNV

| Linha | Função | Descrição |
|---:|---|---|
| 5276 | `_carregar_index()` | Lê o índice do cache de DBC (TabWon_Parquet.ini; o _index.json antigo é lido e migrado). |
| 5288 | `_texto_index_ini(index)` | Monta o texto do TabWon_Parquet.ini: por DBC, nome, data/hora e tamanho, hash, data/hora da conversão e o Parquet. |
| 5313 | `_salvar_index(index)` | Grava o TabWon_Parquet.ini de forma atômica e apaga o _index.json antigo. |
| 5333 | `_index_por_caminho(index)` | Índice do cache com os caminhos normalizados, para comparar sem diferença de maiúsculas e barras. |
| 5340 | `_registrar_varios_no_index(itens)` | Registra vários DBC no índice do cache numa única gravação, com trava. |
| 5354 | `_remover_do_index(dbcs)` | Retira do TabWon_Parquet.ini os DBC que não existem mais e apaga os Parquet que nenhum outro DBC usa. |
| 5375 | `_hash_rapido(caminho, chunk)` | Hash MD5 rápido (primeiro e último 1 MB) para identificar se um DBC mudou. |
| 5386 | `_limpar_orfaos(espera)` | Apaga Parquets sem DBC no índice e temporários antigos; com espera 0, não aguarda a trava (usado em segundo plano). |
| 5429 | `_codificacao_texto(caminho)` | Descobre a codificação de um DEF ou CNV: UTF-8 (com ou sem BOM) ou latin-1. |
| 5444 | `_limite_desc_cnv(cab)` | Tamanho máximo da descrição no CNV: 100 no formato novo (cabeçalho com N) e 50 no formato clássico. |
| 5449 | `_sequenciais_faltando(seqs, limite=16)` | Lista os primeiros sequenciais que faltam e conta o total, sem montar a faixa inteira (evita travar com números enormes). |
| 5460 | `_texto_uma_linha(v)` | Troca quebras de linha e tabulações por espaço, para que um texto colado não quebre a linha do CNV. |
| 5464 | `_coluna_codigos_cnv(linhas, largo)` | Coluna onde começam os códigos nas linhas do CNV (60 no formato clássico; detectada no formato novo). |
| 5477 | `_resolver_caminho(caminho, pasta_def)` | Encontra um arquivo citado no DEF (caminho absoluto, relativo ou só o nome). |
| 5493 | `_pasta_ci(pasta)` | Acha uma pasta sem diferenciar maiúsculas e minúsculas (útil em servidores de rede). |
| 5510 | `_arquivos_na_pasta(pasta, mascara)` | Lista os arquivos de uma pasta que batem com a máscara (* e ?), sem diferenciar maiúsculas e minúsculas. |
| 5528 | `_listar_arquivos_def(spec, pasta_def)` | Resolve a linha A do DEF: usa a pasta escrita no DEF e, só se ela não existir, procura na pasta do DEF e na pasta do TabWin. Não repete arquivos vistos por caminhos diferentes. |
| 5553 | `_dividir_spec(spec)` | Separa 'arquivo.cnv,posição' em caminho e posição. |
| 5558 | `_cnv_existe(spec)` | Verifica se o CNV de uma especificação existe. |
| 5566 | `_ler_dbf_estrutura(caminho)` | Lê uma tabela DBF inteira: cabeçalho, campos (nome, tipo, posição, tamanho), página de código e registros. |
| 5593 | `_ler_cabecalho_dbf(caminho)` | Lê só o cabeçalho de um DBF ou DBC (o do DBC não é compactado): campos, tipos, tamanhos, registros, data e codificação. |
| 5617 | `_tipo_sql_dbf(campo, dialeto)` | Converte o tipo de um campo DBF (C, N, D, L, M etc.) no tipo SQL do dialeto escolhido. |
| 5659 | `_ident_sql(nome, dialeto)` | Põe um identificador entre aspas, colchetes ou crases, conforme o dialeto SQL. |
| 5665 | `_sql_create_table(campos, tabela, dialeto, origem)` | Gera o CREATE TABLE de um DBF no formato escolhido (Ver estrutura DBF). |
| 5683 | `_pasta_de_rede(p)` | Diz se uma pasta é da rede (caminho UNC ou unidade mapeada), para a regra das Análises cruzadas. |
| 5696 | `_ler_dbf_dataframe(caminho)` | Lê os registros de um DBF num DataFrame (texto aparado, números, datas e lógicos), ignorando os excluídos. |
| 5740 | `_sql_analise(tabelas, ligacoes, opcoes)` | Monta o SQL das Análises cruzadas a partir das tabelas, ligações (tipos de junção) e campos marcados, com filtro, contagem (com condição de quantidade no HAVING), DISTINCT e limite. |
| 5813 | `_cond_literal(classe, valor)` | Converte o valor digitado numa condição em literal SQL: número (vírgula ou ponto), data dd/mm/aaaa ou texto entre aspas. |
| 5833 | `_cond_sql(ref, classe, op, v1, v2)` | Monta a expressão SQL de uma condição (igual, diferente, maior, entre, contém, começa, termina, na lista, vazio…). |
| 5858 | `_cond_juntar(atual, nova, conector)` | Junta uma condição às anteriores com AND ou OR, pondo parênteses quando misturam os dois. |
| 5868 | `_cond_ref(c)` | Referência SQL do campo de uma condição ("TABELA"."CAMPO") ou COUNT(*) para a quantidade. |
| 5873 | `_cond_expr(c)` | Expressão SQL de uma condição estruturada ou o texto de uma condição escrita à mão. |
| 5878 | `_condicoes_para_sql(conds)` | Transforma a lista de condições das Análises cruzadas no filtro (WHERE) e na condição de quantidade (HAVING). |
| 5897 | `_sql_nome(ident)` | Tira as aspas de um identificador SQL. |
| 5903 | `_sql_mascarar(texto)` | Esconde o que está entre aspas e entre parênteses, para achar palavras-chave do SQL só no nível de fora. |
| 5921 | `_sql_dividir(texto, padrao)` | Divide um trecho de SQL pelo padrão, sem cortar textos entre aspas nem parênteses. |
| 5930 | `_sql_dividir_logico(texto, so_and)` | Divide condições por AND/OR no nível de fora, mantendo o AND do BETWEEN. |
| 5943 | `_sql_tirar_parenteses(texto)` | Tira os parênteses que envolvem todo o trecho. |
| 5952 | `_sql_literal_valor(lit)` | Converte um literal SQL no valor como o usuário digita (data dd/mm/aaaa, número com vírgula, texto). |
| 5960 | `_sql_cond_simples(texto, tipos, qtd)` | Reconhece uma condição simples nos formatos que as Análises cruzadas geram e devolve a condição estruturada. |
| 6028 | `_sql_condicoes(texto, tipos, qtd)` | Converte um filtro SQL numa lista de condições com E/OU, quando a ordem de avaliação é a mesma; senão devolve None. |
| 6051 | `_condicoes_salvas(a, tipos)` | Lê as condições de uma análise salva; nas antigas, converte o filtro em SQL em condições ou o guarda como SQL escrito à mão. |
| 6068 | `_sql_para_desenho(sql, tipos)` | Lê um SELECT editado à mão e devolve tabelas, ligações (tipo de junção), campos marcados, contagem, sem repetidos, condições, limite e o que ficou de fora. |
| 6151 | `_ler_dbf_tabela(caminho)` | Devolve os nomes dos campos e os registros de uma tabela DBF. |
| 6156 | `_nova_estrutura_dbf(campos)` | Monta o cabeçalho de uma DBF nova com campos de texto (usado ao salvar um CNV como DBF). |
| 6173 | `_campos_dbf_edicao(estrutura, chave=None, desc=None)` | Escolhe o campo do código e o da descrição de uma DBF (os do DEF, ou o primeiro campo e o de descrição mais provável). |
| 6186 | `_ler_dbf_para_edicao(caminho, chave=None, desc=None)` | Abre uma tabela DBF no editor de CNV: cada registro vira uma linha com código e descrição. |
| 6198 | `_gravar_dbf_estrutura(caminho, estrutura, regs)` | Grava os registros numa DBF mantendo o cabeçalho e os campos originais (só a data e a contagem mudam). |
| 6217 | `_campos_do_dbc(caminho)` | Lê os nomes e tamanhos dos campos de um DBC sem descompactar os dados. |
| 6237 | `_expandir_codigo(p, n_chars, curto)` | Expande códigos e faixas do CNV (ex.: 01-05, A00-A09). |
| 6261 | `ler_cnv(spec)` | Lê e interpreta um CNV (ou DBF de-para) com cache: categorias, códigos, subtotais. Aceita o formato clássico e o novo do TabWin (cabeçalho com N, descrições de até 100 caracteres, UTF-8). Linhas com o mesmo número formam uma categoria com a descrição da última linha. Em tabela DBF, cada categoria vira "código - descrição" e o início do campo é comparado com o código. |
| 6392 | `parse_cnv(caminho_cnv)` | Atalho para ler_cnv devolvendo o mapa código → descrição. |
| 6398 | `_cnv_itens(spec)` | Lista as descrições do CNV na ordem do arquivo. |
| 6404 | `_cnv_rotulos_dos_codigos(spec, codigos)` | Descrições do CNV correspondentes a uma lista de códigos. |
| 6417 | `_por_valores_unicos(serie, funcao, minimo)` | Aplica uma conversão elemento a elemento só aos valores distintos e espalha o resultado (mesmo resultado, bem mais rápido em séries grandes). |
| 6435 | `_normalizar_codigos(serie, n_chars, pos)` | Normaliza códigos (posição, espaços, ".0", zeros à esquerda) uma vez por valor distinto. |
| 6439 | `_normalizar_codigos_direto(serie, n_chars, pos)` | Normalização de códigos aplicada a toda a série (usada pelos valores distintos). |
| 6452 | `aplicar_cnv(serie, caminho_cnv, pos)` | Troca os códigos de uma coluna pelas descrições do CNV (rápido, vetorizado). Nas faixas, códigos mais curtos são completados com espaços, como no TabWin. |
| 6503 | `_rotulos_validos_cnv(cnv)` | Conjunto das descrições válidas de um CNV. |
| 6514 | `_tratar_nao_classificados(serie, item, modo)` | Aplica a regra de não classificados (ignorar, incluir ou discriminar). |
| 6532 | `_resolver_descricoes_cnv(descs, spec)` | Converte descrições escolhidas em filtros nos códigos correspondentes. |
| 6584 | `_largura_cnv_item(item)` | Quantos caracteres o CNV de um item do DEF lê (largura da chave nos CNV com DBF); nenhum para CNV de faixas. |
| 6591 | `_campos_continuacao(item, campos)` | Lista os campos seguintes do registro que a leitura alcança quando posição + largura do CNV passam do tamanho do campo, como o TabWin faz. |
| 6608 | `_texto_bruto_campo(s, campo)` | Refaz o texto de largura fixa de um campo como está no registro: números à direita, texto à esquerda, datas aaaammdd e lógicos T/F. |
| 6626 | `_compor_bruto(df, campos)` | Junta o texto de largura fixa de campos vizinhos, montando o trecho do registro que o TabWin lê. |
| 6636 | `_campos_dos_dbcs(dbcs)` | Lê os campos (ordem, tipo e tamanho) do cabeçalho do primeiro DBC disponível. |
| 6644 | `_chave_continuacao(item)` | Chave (campo, posição, CNV) usada para reaproveitar a leitura de um item que avança sobre outros campos. |
| 6648 | `_mapa_continuacoes(itens, dbcs)` | Descobre os itens (linha, coluna e seleções) que precisam ler o registro além do próprio campo, ou campo numérico a partir de posição maior que 1. |
| 6668 | `_colunas_continuacoes(mapa)` | Campos extras que precisam ser lidos do DBC ou do Parquet para essas leituras. |
| 6672 | `_item_efetivo(item, mapa)` | Devolve o item apontando para a coluna montada com o trecho do registro, quando for o caso. |
| 6678 | `_montar_continuacoes(df, mapa)` | Acrescenta à tabela lida as colunas com o trecho do registro (sem alterar o cache). |
| 6684 | `_converter_serie(serie, item)` | Aplica o CNV ou a posição do item à série, calculando uma vez por valor distinto. |
| 6690 | `_converter_serie_direto(serie, item)` | Conversão pelo CNV ou posição aplicada a toda a série (usada pelos valores distintos). |
| 6697 | `_somar_sem_subtotais(df, subtotais)` | Soma uma coluna ignorando as linhas de subtotal. |
| 6709 | `_aplicar_subtotais(pivot, cnv)` | Insere as linhas de subtotal definidas no CNV. |

## Análise e edição de DEF/CNV

| Linha | Função | Descrição |
|---:|---|---|
| 6732 | `_arquivos_da_linha_a(padrao, pasta_def)` | Expande o padrão da linha A do DEF (com * e ?) na lista de DBCs (usa `_listar_arquivos_def`). |
| 6736 | `_validar_cnv_arquivo(caminho)` | Confere se um CNV pode ser lido e aponta o primeiro problema. |
| 6764 | `_analisar_def(texto, pasta_def)` | Analisa um DEF: arquivos, campos, CNVs, linhas repetidas; devolve problemas e sugestões. |
| 6876 | `_aplicar_unificacoes_def(texto, sugestoes)` | Une linhas L/C/S repetidas em uma linha X (sugestão do Analisar DEF). |
| 6893 | `_ler_cnv_para_edicao(caminho)` | Lê um CNV em estrutura editável (cabeçalho, formato, codificação e linhas) para o editor de CNV. |
| 6965 | `_montar_texto_cnv(cab, linhas, ncat)` | Monta o texto do CNV a partir do cabeçalho e das linhas editadas, no mesmo formato do original (clássico ou novo). |
| 6998 | `_validar_linhas_cnv(cab, linhas)` | Valida as linhas do CNV (códigos repetidos, tamanhos, sequenciais). |
| 7046 | `_aplicar_correcoes_def(texto, correcoes)` | Aplica no texto do DEF as correções aceitas na análise. |
| 7069 | `_problemas_linhas_cnv(cab, linhas)` | Lista os problemas de cada linha do CNV para destacar no editor. |
| 7132 | `_reunir_rotulos(pecas, rotulos)` | Reconstrói descrições que contêm vírgula quando vêm partidas em pedaços. |

## Consultor SQL e conversão log ⟺ SQL ⟺ DEF

| Linha | Função | Descrição |
|---:|---|---|
| 7168 | `_sql_sem_textos(sql, manter_identificadores)` | Retira strings e comentários do SQL para analisá-lo com segurança. |
| 7192 | `_validar_sql_leitura(sql)` | Garante que o SQL é só leitura (um único SELECT/WITH). |
| 7212 | `_sql_sintaxe_ok(sql)` | Confere só a sintaxe do SQL (sem ler as tabelas); falso quando o SQL tem erro de escrita. |
| 7225 | `_sql_sem_ponto_virgula(sql)` | Tira o ponto e vírgula final do SQL. |
| 7231 | `_nome_tabela_dbc(caminho, existentes)` | Cria um nome de tabela SQL válido e único a partir do nome do DBC. |
| 7241 | `_sql_ident(nome)` | Põe um identificador entre aspas duplas. |
| 7245 | `_sql_texto(v)` | Põe um texto entre aspas simples, escapando. |
| 7249 | `_sql_tabelas_usadas(sql, tabelas)` | Descobre quais tabelas (DBCs) o SQL usa. |
| 7258 | `_sql_tipo_duck(nome)` | Converte um nome de tipo em tipo do DuckDB. |
| 7263 | `_udf_cnv(valores, specs, posicoes)` | Função SQL que troca códigos por descrições de um CNV. |
| 7279 | `_udf_cnv_ordem(rotulos, specs)` | Função SQL que devolve a posição da descrição no CNV (ordem do CNV). |
| 7291 | `_sql_preparar_conexao(tabelas, cancelado, ao_converter)` | Abre o DuckDB, converte os DBCs para cache e registra tabelas e funções CNV. |
| 7320 | `_sql_valor(v, numerico)` | Formata um valor para o SQL (número ou texto). |
| 7330 | `_sql_lista_valores(valor)` | Separa uma lista de valores digitada. |
| 7335 | `_sql_coluna_expr(col)` | Monta a expressão SQL de uma coluna (campo, CNV, agregação, apelido). |
| 7348 | `_sql_coluna_valor(col)` | Expressão do valor de uma coluna (com ou sem CNV). |
| 7357 | `_sql_condicao(c, tipos)` | Monta uma condição WHERE (=, entre, contém, lista, faixa...). |
| 7388 | `_sql_de_modelo(modelo)` | Gera o SQL completo a partir dos passos do Consultor (arquivos, colunas, condições, ordem). |
| 7436 | `_ler_def_itens(caminho)` | Lê um DEF e devolve linhas, colunas, incrementos, seleções e DBCs. |
| 7474 | `_resolver_def_do_log(def_valor)` | Acha o DEF citado num log (caminho original ou pasta do TabWin). |
| 7481 | `_modelo_de_log(texto)` | Converte um log/consulta salva em passos do Consultor SQL. |
| 7548 | `_titulo_def_seguro(t)` | Limpa um título para usar em DEF. |
| 7553 | `_numero_br(v)` | Número em texto brasileiro, sem casas desnecessárias. |
| 7561 | `_faixas_para_condicao(c, dec)` | Converte faixas numéricas em condições para DEF/CNV. |
| 7586 | `_texto_cnv_faixas(titulo, cats)` | Gera o texto de um CNV de faixas. |
| 7594 | `_plano_def_de_modelo(modelo)` | Planeja um DEF (linhas e CNVs) a partir do que foi montado no Consultor. |
| 7671 | `_texto_def_do_plano(plano, caminhos_cnv)` | Gera o texto do DEF a partir do plano, substituindo os caminhos dos CNVs. |
| 7680 | `_log_de_modelo(modelo, def_path, selecoes_plano)` | Gera o log TabWon equivalente ao modelo do Consultor ('Virar consulta salva'). |
| 7733 | `_ler_sql_salvos()` | Lê o histórico de SQL. |
| 7749 | `_gravar_sql_salvos(itens)` | Grava o histórico de SQL. |
| 7766 | `_ler_analises()` | Lê as análises salvas das Análises cruzadas (`TabWon_analises.json`). |
| 7774 | `_gravar_analises(itens)` | Grava as análises salvas das Análises cruzadas com trava e troca atômica do arquivo. |
| 7788 | `_analise_visivel(a, usuario)` | Diz se uma análise salva aparece para o usuário (públicas para todos, privadas só para o dono). |
| 7792 | `_alterar_analises(funcao)` | Lê, altera e grava as análises salvas numa única operação travada. |
| 7800 | `_texto_consulta_sql(sql, tabelas, modelo)` | Monta o texto de uma consulta salva do tipo SQL (Q ▶). |
| 7808 | `_ler_consulta_sql(texto)` | Lê uma consulta salva do tipo SQL (SQL, tabelas e modelo). |

## Nomes de consultas salvas

| Linha | Função | Descrição |
|---:|---|---|
| 7827 | `_pedir_nome(pai, titulo, rotulo, inicial)` | Pequena janela para digitar um nome. |
| 7852 | `_aplicar_cfg_org(cfg)` | Aplica as opções globais lidas do INI: identificadores, quantidade de últimas pesquisas e se é permitido salvar como privado. |
| 7863 | `_montar_nome_consulta(ident, nome)` | Junta identificador e nome ('Equipe A - Nome'). |
| 7870 | `_separar_nome_consulta(completo)` | Separa identificador e nome de uma consulta salva. |
| 7878 | `_campos_nome_consulta(pai, inicial, fonte, …, descricao)` | Campos de identificador, nome e, quando pedida, descrição, usados nas janelas de salvar e editar. |
| 7967 | `_pedir_nome_consulta(pai, titulo, inicial, retornar_privado, descricao)` | Janela para escolher identificador e nome de uma consulta; com descricao, pede também a descrição. |
| 7993 | `_nome_livre(nome, ocupados)` | Devolve o nome ou uma variação com (2), (3)… que não esteja em uso. |
| 8004 | `_compartilhar_consulta(bloco, usuarios)` | Cria uma cópia privada da consulta para cada usuário escolhido. |
| 8020 | `_escolher_usuarios(pai, titulo, texto, usuarios, multiplos)` | Janela para escolher um ou mais usuários conhecidos. |
| 8052 | `_escolher_identificador(pai, titulo, texto, idents)` | Janela para escolher o identificador ao publicar itens. |

## Distribuições e cálculos estatísticos

| Linha | Função | Descrição |
|---:|---|---|
| 8075 | `_betacf(a, b, x)` | Fração contínua da função beta incompleta (cálculo estatístico interno). |
| 8098 | `_betainc(a, b, x)` | Função beta incompleta regularizada. |
| 8107 | `_gammainc_q(a, x)` | Função gama incompleta superior regularizada. |
| 8128 | `_t_p_bicaudal(t, gl)` | Valor-p bicaudal da distribuição t. |
| 8133 | `_t_cdf(t, gl)` | Distribuição acumulada t. |
| 8138 | `_t_ppf(p, gl)` | Quantil da distribuição t (para intervalos de confiança). |
| 8149 | `_f_sf(f, d1, d2)` | Cauda superior da distribuição F (valor-p da regressão). |
| 8154 | `_chi2_sf(x, k)` | Cauda superior do qui-quadrado. |
| 8158 | `_beta_ppf(p, a, b)` | Quantil da distribuição beta (intervalo de credibilidade bayesiano). |
| 8168 | `_fmt_p(p)` | Formata um valor-p. |
| 8174 | `_fmt_n(v, casas)` | Formata um número para os relatórios estatísticos. |
| 8233 | `_calc_num(df, c)` | Converte uma coluna em número (texto inválido vira vazio). |
| 8237 | `_calcular_coluna(chave, df_sem, cols, params)` | Calcula as Funções (sequência, acumular, normalizar, indicador, ranking, variação...). |
| 8295 | `_total_calculo(formula, cols, tot, df_sem, destino)` | Calcula o TOTAL de uma coluna criada por função (soma, recálculo do indicador etc.). |
| 8384 | `_matriz_num(df, cols)` | Matriz numérica das colunas escolhidas. |
| 8390 | `_estat_linhas(tipo, M, params)` | Calcula as estatísticas por linha (médias, mediana, moda, quartis, desvio, IC...). |
| 8484 | `_priori_beta(a, b, modo)` | Define a priori beta da análise bayesiana. |
| 8499 | `_validar_estat(tipo, n_cols, params)` | Verifica se a estatística escolhida tem colunas e parâmetros suficientes. |
| 8526 | `_relatorio_correlacao(df, cols, metodo)` | Relatório de correlação de Pearson ou Spearman. |
| 8556 | `_regressao(df, cols)` | Regressão linear (mínimos quadrados) entre colunas. |
| 8581 | `_relatorio_regressao(df, cols)` | Relatório da regressão (coeficientes, R², valor-p). |
| 8606 | `_relatorio_teste(df, cols, params)` | Relatório dos testes t (pareado, Welch, uma amostra) e qui-quadrado. |
| 8677 | `_relatorio_bayes(df, cols, params, alfa, beta, saidas)` | Relatório da análise bayesiana de taxas. |

## Auxiliares de gráficos e superlog

| Linha | Função | Descrição |
|---:|---|---|
| 8703 | `_abreviar(s, n)` | Encurta um texto com reticências. |
| 8708 | `_rotular_x(ax, labels, limite, max_rotulos)` | Coloca rótulos no eixo X evitando excesso. |
| 8716 | `_rotular_y(ax, labels, limite, max_rotulos)` | Coloca rótulos no eixo Y evitando excesso. |
| 8724 | `_folga_rotulos(a)` | Abre espaço para rótulos e valores dentro do gráfico. |
| 8759 | `_estilizar_eixos(fig)` | Aplica o estilo padrão de eixos aos gráficos. |
| 8771 | `_legenda_topo(fig, ax, titulo, mostrar)` | Posiciona a legenda no topo do gráfico. |
| 8800 | `_unir_atos(*listas)` | Junta listas de ajustes (superlog) sem duplicar o trecho comum. |

## Cache Parquet, compressão DCL e conversor DBF ⟺ DBC

| Linha | Função | Descrição |
|---:|---|---|
| 8829 | `class _TravaArquivo` | Trava genérica de arquivo (cache de DBC) com tempo de vencimento. |
| 8830 | `_TravaArquivo.__init__(caminho, espera, vencida)` | Guarda caminho, espera e vencimento. |
| 8834 | `_TravaArquivo.tentar()` | Tenta criar a trava; remove travas vencidas. |
| 8856 | `_TravaArquivo.liberar()` | Remove a trava. |
| 8863 | `_TravaArquivo.__enter__()` | Espera até conseguir a trava. |
| 8872 | `_TravaArquivo.__exit__(*a)` | Libera a trava. |
| 8881 | `_info_cache(dbc_path)` | Dados que identificam um DBC no cache (nome do Parquet, data, tamanho e hash). Na mesma sessão, reaproveita o hash enquanto a data/hora e o tamanho do DBC não mudam. |
| 8904 | `_cache_valido(dbc_path)` | Devolve o Parquet em cache do DBC que este usuário consegue ler: primeiro o da pasta TabWon_parquet, depois o cache local; `None` se não houver. Lembra na sessão os Parquet já abertos com sucesso. |
| 8897 | `_legivel(caminho)` | Diz se o arquivo pode ser aberto para leitura pelo usuário atual (detecta "Acesso negado"). |
| 8919 | `_criar_pasta_lote()` | Cria a pasta temporária de conversão herdando as permissões da pasta do cache (na rede ou, se não der, no cache local). |
| 8931 | `_guardar_local(parquet_gerado, info)` | Guarda o Parquet convertido no cache local do usuário, quando o cache da rede não pode ser usado. |
| 8944 | `_registrar_no_index(dbc_path, info)` | Registra um DBC convertido no índice do cache. |
| 8956 | `_guardar_no_cache(dbc_path, parquet_gerado, info)` | Move o Parquet convertido para o cache da rede e registra no índice; se a rede recusar a gravação ou a leitura, guarda no cache local. |
| 8983 | `_colunas_existentes(parquet_path, colunas)` | Filtra as colunas pedidas que existem no Parquet, guardando o esquema na sessão para não reabrir o arquivo. |
| 9000 | `_ler_parquet(caminho, colunas)` | Lê só as colunas necessárias de um Parquet. |
| 9006 | `_rodar_conversor(args, cancelado, timeout)` | Executa o TabWonDBC.exe com tempo limite e cancelamento. |
| 9024 | `_converter_lotes(dbcs, infos, cancelado)` | Converte vários DBCs para Parquet em paralelo (lotes por núcleo). |
| 9061 | `_garantir_no_index(validos)` | Registra no TabWon_Parquet.ini os DBC que já têm um Parquet válido mas ainda não estão no índice (por exemplo, Parquet de versões anteriores). |
| 9078 | `_converter_para_cache(dbcs, cancelado, ao_iniciar)` | Garante que os DBCs estejam no cache, convertendo os que faltam. |
| 9120 | `_ler_dbc_com_cache(dbc_path, colunas)` | Lê um DBC (via cache Parquet; sem cache, usa leitura direta). |
| 9155 | `_dcl_comprimentos(rep)` | Expande a tabela de comprimentos do algoritmo PKWARE DCL (compressão DBC). |
| 9162 | `_dcl_codigos(rep)` | Gera os códigos Huffman do DCL. |
| 9179 | `class _LeitorBits` | Lê bits de um buffer (descompressão DCL). |
| 9182 | `_LeitorBits.__init__(dados, pos)` | Inicia o leitor. |
| 9185 | `_LeitorBits.bits(k)` | Lê k bits. |
| 9192 | `_LeitorBits.decod(tabela)` | Decodifica um símbolo Huffman. |
| 9201 | `_dcl_explodir(dados, inicio, ao_progresso)` | Descompacta dados DCL (DBC → DBF em Python). |
| 9227 | `class _EscritorBits` | Escreve bits num buffer (compressão DCL). |
| 9230 | `_EscritorBits.__init__()` | Inicia o escritor. |
| 9233 | `_EscritorBits.put(v, k)` | Escreve k bits. |
| 9238 | `_EscritorBits.huff(code, L)` | Escreve um código Huffman. |
| 9244 | `_EscritorBits.fim()` | Fecha o buffer. |
| 9249 | `_dcl_tabelas_codificacao()` | Tabelas de codificação do DCL. |
| 9267 | `_dcl_implodir(dados, ao_progresso)` | Compacta dados com DCL (DBF → DBC em Python). |
| 9316 | `_cabecalho_dbase(caminho)` | Lê o cabeçalho de um DBF (registros, tamanho do cabeçalho e do registro). |
| 9325 | `_versao_arquivo_exe(caminho)` | Lê a versão de um .exe no Windows. |
| 9353 | `_info_conversor()` | Descobre o TabWonDBC.exe, sua versão e recursos. |
| 9375 | `_descricao_conversor()` | Texto 'Motor: TabWonDBC x.y' exibido no conversor. |
| 9385 | `_conversor_tem_dbf()` | Diz se o conversor sabe converter DBF ⟺ DBC. |
| 9390 | `_conversor_tem_teste()` | Diz se o conversor sabe testar CRC. |
| 9395 | `_conferir_parquet(dbc_path, registros)` | Confere o Parquet de um DBC: se existe, se é da versão atual do DBC (nome com data, tamanho e hash) e se tem o mesmo número de registros. |
| 9418 | `_descartar_parquet(dbc_path)` | Apaga o Parquet atual de um DBC e esquece as conferências guardadas na sessão, para que seja gerado de novo. |
| 9429 | `_testar_dbc(caminho, cancelado, ao_progresso)` | Testa a integridade de um DBC (CRC e tamanho). |
| 9479 | `_converter_dbf_dbc_python(origem, destino, para, ao_progresso)` | Conversão DBF ⟺ DBC em Python puro (alternativa lenta). |
| 9507 | `_acertar_caixa_nome(caminho)` | Garante que o arquivo gravado tenha exatamente as maiúsculas e minúsculas pedidas no nome (ex.: .dbc ou .DBC). |
| 9521 | `_converter_dbf_dbc(origem, destino, para, cancelado, ao_progresso)` | Converte DBF ⟺ DBC usando o TabWonDBC.exe (ou Python). |
| 9560 | `_dividir_caminho_a(c)` | Separa pasta e padrão de nome da linha A do DEF. |
| 9567 | `_regras_pastas_defs()` | Lê as pastas e padrões de nome de todos os DEFs da pasta do TabWin (para o conversor). |
| 9601 | `_caminho_local(pasta)` | Normaliza o caminho de uma pasta. |
| 9606 | `_prefixos_para(regras, ext)` | Prefixos de nome esperados para uma extensão numa pasta. |
| 9611 | `_nome_valido(stem)` | Verifica se o nome do arquivo tem só caracteres aceitos. |
| 9616 | `_nome_conforme(stem, prefixos)` | Verifica se o nome segue o padrão da pasta (arquivos em laranja no conversor). |
| 9624 | `_tam_legivel(n)` | Tamanho de arquivo legível (KB, MB, GB). |
| 9632 | `_manutencao_cache()` | Migra o cache antigo, se houver, e limpa o cache Parquet em segundo plano, sem esperar trava. |
| 9640 | `_tarefas_depois_de_abrir()` | Tarefas em segundo plano depois da abertura: pré-carga dos módulos e manutenção do cache. |

## Tipos de coluna, datas e calendário

| Linha | Função | Descrição |
|---:|---|---|
| 9645 | `_letra_coluna(n)` | Letra de coluna estilo Excel (A, B, ..., AA). |
| 9653 | `_tipo_coluna_serie(serie)` | Detecta se uma coluna é número, data ou texto. |
| 9676 | `_inferir_tipos_df(df)` | Detecta os tipos de todas as colunas. |
| 9680 | `_serie_para_data(s)` | Converte uma coluna em datas. |
| 9688 | `_converter_valor_num(v)` | Converte texto (formato brasileiro ou não) em número. |
| 9700 | `_validar_valores_para_tipo(valores, tipo)` | Confere se os valores servem para o tipo escolhido. |
| 9716 | `_aplicar_shift_data(d, qtd, unidade)` | Soma dias, meses ou anos a uma data. |
| 9732 | `_formatar_hhmmss(segundos)` | Segundos em hh:mm:ss. |
| 9737 | `_hex_para_rgb(hex_cor)` | Cor #rrggbb em tupla RGB. |
| 9742 | `abrir_calendario(parent, entry, formato)` | Calendário para escolher uma data num campo. |

## Painéis reutilizáveis

| Linha | Função | Descrição |
|---:|---|---|
| 9787 | `class FormatadorFrame` | Painel reutilizável para escolher formato de coluna (número, moeda, %, data, texto, autoincremento). |
| 9788 | `FormatadorFrame.__init__(master, fmt_inicial, titulo, tipos_permitidos, permitir_porcento, permitir_modo, modo_inicial, travar_porcentagem, travar_data)` | Monta os controles conforme os tipos permitidos. |
| 9868 | `FormatadorFrame._validar_numero_digitado(proposto)` | Aceita só números no campo de casas/valor. |
| 9872 | `FormatadorFrame._carregar(fmt)` | Preenche os controles com um formato existente. |
| 9892 | `FormatadorFrame._limpar_widgets_l1()` | Esconde os controles da primeira linha. |
| 9897 | `FormatadorFrame._atualizar_habilitacao_autoinc()` | Habilita/desabilita as opções de autoincremento. |
| 9908 | `FormatadorFrame._atualizar()` | Mostra os controles adequados ao tipo escolhido. |
| 9958 | `FormatadorFrame.get_formato()` | Devolve o formato escolhido como dicionário (e valida). |
| 10002 | `class ProgressPanel` | Tela de progresso da tabulação. |
| 10013 | `ProgressPanel.__init__(parent_frame, root, on_cancelar)` | Cobre a tela com logo, barra animada, frases, tempo e Cancelar. |
| 10055 | `ProgressPanel.atualizar_tempo()` | Atualiza o tempo decorrido a cada segundo. |
| 10061 | `ProgressPanel.atualizar_frase()` | Troca a frase de status periodicamente. |
| 10070 | `ProgressPanel.cancelar_imediato()` | Cancela o processamento. |
| 10076 | `ProgressPanel.close()` | Fecha a tela de progresso. |

## Leitura de log, superlog e treemap

| Linha | Função | Descrição |
|---:|---|---|
| 10083 | `_round_rect(canvas, x1, y1, x2, y2, r, **kwargs)` | Desenha retângulo arredondado num Canvas. |
| 10092 | `_parse_log_tabwin(texto, nomes_selecoes)` | Lê um log (TabWon ou TabWin): DEF, opções, seleções, arquivos e ajustes. |
| 10169 | `_parse_kv(valor)` | Lê os parâmetros chave=valor de um ato do superlog. |
| 10183 | `_parse_ato(linha)` | Separa um ato do superlog em nome e parâmetros. |
| 10285 | `_treemap_retangulos(valores, x, y, w, h)` | Calcula os retângulos do treemap (algoritmo squarified). |

## TabWonApp — inicialização, desfazer e superlog

| Linha | Função | Descrição |
|---:|---|---|
| 10326 | `class TabWonApp` | Classe principal: monta a janela, guarda o estado da consulta e implementa todas as telas. |
| 10327 | `TabWonApp.__init__(root, numero)` | Lê INI e preferências (ou usa os da instância já aberta), ativa tema, idioma e ícones, cria a interface, atalhos, sessão e estado inicial. |
| 10484 | `TabWonApp._atualizar_visual_dbcs()` | Mostra no título de Arquivos quando a escolha de DBCs está travada pelo log. |
| 10500 | `TabWonApp._travar_listbox_dbcs(lb)` | Bloqueia cliques na lista de DBCs quando a quantidade é exigida pelo log. |
| 10511 | `TabWonApp._recarregar_lista_dbcs()` | Relê os arquivos da linha A do DEF e atualiza a lista Arquivos, mantendo os selecionados. |
| 10551 | `TabWonApp._dbcs_todos()` | Seleciona todos os DBCs. |
| 10557 | `TabWonApp._dbcs_limpar()` | Desmarca todos os DBCs. |
| 10563 | `TabWonApp._qtd_dbcs_tabulados()` | Quantos arquivos o log atual usou. |
| 10577 | `TabWonApp._iniciar_sessao()` | Cria a sessão desta instância (grupo do processo, número e trava), inicia a gravação periódica e, na primeira instância, confere se há consulta para recuperar. |
| 10601 | `TabWonApp._estado_para_sessao()` | Monta o estado para a sessão: o log do resultado com ajustes, gráficos, condicionais e destaques, ou a seleção (em andamento quando há DEF escolhido). |
| 10627 | `TabWonApp._gravar_sessao(forcar)` | Grava o estado da sessão quando ele mudou (ou sempre, com forcar). |
| 10642 | `TabWonApp._ciclo_sessao()` | Grava a sessão a cada 3 segundos. |
| 10650 | `TabWonApp._encerrar_sessao()` | No fechamento normal, solta a trava e apaga os arquivos da sessão. |
| 10657 | `TabWonApp._membros_instancias()` | Instâncias abertas neste TabWon, com número e aplicação, em ordem. |
| 10668 | `TabWonApp._rotulo_instancia(n, curto)` | Texto da aba: "Instância 01" ou, curto, "01". |
| 10671 | `TabWonApp._montar_barra_instancias(pai, ref_baixados, ref_alt)` | Cria a barra de instâncias (abas e botão Nova instância) numa barra de ferramentas, à esquerda de Baixados. |
| 10680 | `TabWonApp._barra_instancias_curta(fr, n)` | Diz se as abas devem usar o rótulo curto por falta de espaço na barra. |
| 10687 | `TabWonApp._reavaliar_barra_instancias(fr)` | Refaz a barra de instâncias quando a largura disponível muda. |
| 10696 | `TabWonApp._posicionar_barra_instancias(fr)` | Posiciona a barra de instâncias à esquerda de Baixados (ou do botão vizinho quando Baixados está oculto). |
| 10706 | `TabWonApp._preencher_barra_instancias(fr, membros)` | Desenha as abas (só com 2 ou mais instâncias, da mesma altura dos botões), o × de cada uma e o botão Nova instância. |
| 10748 | `TabWonApp._atualizar_barras_instancias(forcar)` | Atualiza as barras de instâncias das telas e o título da janela. |
| 10766 | `TabWonApp._nova_instancia()` | Abre a próxima instância livre, respeitando o limite das Configurações avançadas (padrão 5). |
| 10779 | `TabWonApp._abrir_instancia(numero, estado, mostrar)` | Cria a instância de número dado no mesmo TabWon (janela própria), opcionalmente restaurando um estado recuperado, e a mostra no lugar da atual. |
| 10807 | `TabWonApp._app_da_instancia(numero)` | Aplicação da instância de número dado. |
| 10812 | `TabWonApp._ativar_instancia(numero)` | Mostra outra instância no mesmo lugar e tamanho e esconde a atual. |
| 10817 | `TabWonApp._fechar_instancia(numero)` | Pelo × da aba, pergunta só se deseja fechar aquela instância e a fecha. |
| 10825 | `TabWonApp._fechar_sem_perguntar()` | Fecha esta instância sem confirmação; se houver outras, mostra a vizinha no lugar; se era a última, encerra o TabWon. |
| 10841 | `TabWonApp._fechar_todas_instancias()` | Encerra as sessões de todas as instâncias e fecha o TabWon. |
| 10849 | `TabWonApp._verificar_recuperacao()` | Ao abrir, procura sessões encerradas sem fechar com consulta em andamento e limpa as antigas. |
| 10873 | `TabWonApp._oferecer_recuperacao(orfas)` | Mostra o aviso Consulta recuperada e, em Sim, reabre todas as instâncias tabuladas ou com seleção, cada uma no seu número. |
| 10900 | `TabWonApp._restaurar_estado_sessao(est)` | Aplica o estado recuperado: refaz a seleção e, se estava no resultado, agenda a nova tabulação. |
| 10929 | `TabWonApp._executar_recuperacao()` | Tabula de novo a consulta recuperada e reaplica as condicionais e os destaques. |
| 10961 | `TabWonApp._suspender_atalhos()` | Guarda e desliga os atalhos desta instância (usado pelas Análises cruzadas). |
| 10973 | `TabWonApp._restaurar_atalhos(salvos)` | Devolve os atalhos guardados por _suspender_atalhos. |
| 10985 | `TabWonApp._confirmar_fechamento()` | Pergunta antes de fechar o programa. |
| 11002 | `TabWonApp._perguntar_fechar_tabwon(ao_confirmar)` | Janela "Deseja realmente fechar o TabWon?"; em Sim, executa a ação dada. |
| 11029 | `TabWonApp._ref_coluna(nome)` | Referência de uma coluna do resultado (letra estilo Excel). |
| 11036 | `TabWonApp._rotulo_coluna(nome)` | Rótulo 'A: Nome' de uma coluna. |
| 11039 | `TabWonApp._snapshot_estado()` | Fotografa o estado do resultado (tabela, formatos, gráficos, ajustes) para desfazer. |
| 11067 | `TabWonApp._registrar_snapshot_base()` | Empilha uma fotografia no histórico (até 60). |
| 11079 | `TabWonApp._aplicar_snapshot(snap)` | Restaura uma fotografia do histórico. |
| 11120 | `TabWonApp._atualizar_botoes_undo_redo()` | Habilita/desabilita desfazer e refazer. |
| 11138 | `TabWonApp._desfazer_base()` | Desfazer (implementação base). |
| 11143 | `TabWonApp._refazer_base()` | Refazer (implementação base). |
| 11148 | `TabWonApp._registrar_ajuste(texto_ato, gravar_snapshot)` | Registra um ato no superlog e tira a fotografia para desfazer. |
| 11159 | `TabWonApp._atualizar_titulo_export()` | Atualiza o título exibido acima da tabela. |
| 11170 | `TabWonApp._atualizar_visibilidade_super_log()` | Mostra o botão Copiar Super Log só quando há ajustes ou gráficos. |
| 11180 | `TabWonApp._ato_criar_coluna(nome, tipo, valor, modo, fmt)` | Monta o texto do ato 'criar coluna'. |
| 11184 | `TabWonApp._ato_formatar_coluna(nome, fmt)` | Monta o ato 'formatar coluna'. |
| 11188 | `TabWonApp._ato_renomear_coluna(de, para)` | Monta o ato 'renomear coluna'. |
| 11191 | `TabWonApp._ato_mover_coluna(nome, posicao_1based)` | Monta o ato 'mover coluna'. |
| 11194 | `TabWonApp._ato_excluir_coluna(nome)` | Monta o ato 'excluir coluna'. |
| 11197 | `TabWonApp._ato_excluir_linha(idx_1based, rotulo)` | Monta o ato 'excluir linha'. |
| 11205 | `TabWonApp._ato_ordenar(nome, asc)` | Monta o ato 'ordenar'. |
| 11208 | `TabWonApp._ato_operacao(tipo, colunas, valor_extra, destino, fmt, acao_data, formula)` | Monta o ato de uma operação (+ − × ÷ % datas). |
| 11230 | `TabWonApp._ato_set_detalhes(chave, valor)` | Monta o ato de detalhes (título, cor, TOTAL...). |
| 11233 | `TabWonApp._ato_grafico_criar(cfg)` | Monta o ato 'criar gráfico'. |
| 11236 | `TabWonApp._ato_grafico_excluir(gid)` | Monta o ato 'excluir gráfico'. |
| 11239 | `TabWonApp._aplicar_ato_silencioso(linha_ato)` | Executa um ato do superlog sem abrir janelas (despacha para _ato_exec_*). |
| 11285 | `TabWonApp._ato_exec_grafico_criar(cfg)` | Recria um gráfico a partir do ato. |
| 11301 | `TabWonApp._ato_exec_grafico_excluir(kw)` | Exclui um gráfico a partir do ato. |
| 11307 | `TabWonApp._ato_exec_set_detalhes(kw)` | Aplica detalhes (título, cor, zebra, TOTAL...). |
| 11329 | `TabWonApp._ato_exec_renomear_primeira_coluna(kw)` | Renomeia a primeira coluna (categorias). |
| 11335 | `TabWonApp._ato_exec_mostrar_total(kw)` | Mostra/oculta a linha TOTAL. |
| 11349 | `TabWonApp._colunas_base_total()` | Colunas da tabulação (originais) que entram na soma da coluna Total. |
| 11355 | `TabWonApp._recalcular_coluna_total()` | Recalcula a coluna Total (soma de cada linha) e a recoloca depois das colunas da tabulação, se estiver visível. |
| 11371 | `TabWonApp._ato_exec_mostrar_coluna_total(kw)` | Mostra ou oculta a coluna Total (ato do superlog). |
| 11381 | `TabWonApp._alternar_coluna_total(mostrar)` | Mostra/oculta a coluna Total pelo menu de contexto e registra no superlog. |
| 11388 | `TabWonApp._recalcular_total()` | Recalcula a linha TOTAL (somas, fórmulas de colunas calculadas, tipos compatíveis). |
| 11447 | `TabWonApp._cols_da_formula(formula, df_sem)` | Colunas usadas numa fórmula de coluna calculada. |
| 11468 | `TabWonApp._calcular_total_formula(formula, destino_col, df_sem, totais_parciais)` | Calcula o TOTAL de uma coluna calculada pela fórmula (ex.: % recalculada). |
| 11531 | `TabWonApp._ato_exec_criar_coluna(kw)` | Cria coluna com valor fixo ou autoincremento. |
| 11578 | `TabWonApp._ato_exec_formatar_coluna(kw)` | Aplica formato a uma coluna (convertendo valores se preciso). |
| 11596 | `TabWonApp._ato_exec_renomear_coluna(kw)` | Renomeia coluna. |
| 11608 | `TabWonApp._ato_exec_mover_coluna(kw)` | Move coluna para outra posição. |
| 11621 | `TabWonApp._ato_exec_excluir_coluna(kw)` | Exclui coluna. |
| 11632 | `TabWonApp._ato_exec_excluir_linha(kw)` | Exclui linha (por posição/rótulo). |
| 11650 | `TabWonApp._ato_exec_excluir_total(kw)` | Exclui a linha TOTAL. |
| 11655 | `TabWonApp._ato_exec_ordenar(kw)` | Ordena a tabela por uma coluna, mantendo o TOTAL no fim. |
| 11675 | `TabWonApp._resolver_lista_colunas_por_nome_ou_pos(colunas)` | Converte referências de colunas (nome ou posição) nos nomes atuais. |
| 11699 | `TabWonApp._calcular_operacao_pura(tipo, colunas, valor_extra, fmt, acao_data)` | Calcula o resultado de uma operação entre colunas. |
| 11749 | `TabWonApp._ato_exec_operacao(kw)` | Cria a coluna de uma operação. |
| 11801 | `TabWonApp._aplicar_ajustes_silencioso(atos)` | Aplica uma lista de atos (reprodução do superlog). |

## TabWonApp — janela e painel de gráficos

| Linha | Função | Descrição |
|---:|---|---|
| 11808 | `TabWonApp._calcular_largura_painel()` | Largura do painel de gráficos. |
| 11811 | `TabWonApp._abrir_painel_graficos()` | Mostra o painel de gráficos ao lado da tabela. |
| 11834 | `TabWonApp._fechar_painel_graficos()` | Recolhe o painel de gráficos. |
| 11846 | `TabWonApp._reflow_barra(forcar)` | Reorganiza a barra de ferramentas do resultado conforme a largura da janela. |
| 11875 | `TabWonApp._atualizar_btn_ver_graficos()` | Mostra/esconde o botão Ver gráficos. |
| 11906 | `TabWonApp._atualizar_visibilidade_painel_graficos()` | Abre/fecha o painel conforme existam gráficos. |
| 11921 | `TabWonApp._habilitar_scroll_graficos()` | Liga a rolagem do mouse no painel de gráficos. |
| 11958 | `TabWonApp._on_window_configure(event)` | Reage ao redimensionamento/troca de monitor da janela. |
| 11980 | `TabWonApp._aplicar_restauracao_85()` | Ao sair de maximizado, restaura a janela em 85% da tela (ou no tamanho mínimo se arrastando). |
| 11993 | `TabWonApp._ajustar_ao_trocar_tela()` | Reajusta o tamanho ao mover a janela para outro monitor. |
| 12004 | `TabWonApp._monitor_da_janela()` | Identifica o monitor onde a janela está (Windows). |
| 12013 | `TabWonApp._botao_mouse_pressionado()` | Diz se o botão esquerdo do mouse está pressionado (Windows). |

## TabWonApp — editores, Consultor SQL e conversor

| Linha | Função | Descrição |
|---:|---|---|
| 12021 | `TabWonApp._preparar_popdown(combo, cor_item)` | Ajusta a altura da lista suspensa ao espaço da tela e colore os itens por grupo, no tema atual. |
| 12047 | `TabWonApp._cor_item_def(i, v, valores)` | Cor de um DEF na lista, pelo início do nome (antes do primeiro espaço, "_" ou "-"). |
| 12053 | `TabWonApp._descricao_item_consulta(i)` | Descrição da consulta do item i da lista Consultas salvas (o item 0 é "Selecione"). |
| 12058 | `TabWonApp._instalar_dica_popdown(combo, texto_de)` | Liga a dica com a descrição às linhas da lista aberta de um Combobox. |
| 12091 | `TabWonApp._cor_item_consulta(i, v, valores)` | Cor de uma consulta salva na lista, pelo identificador da equipe. |
| 12097 | `TabWonApp._atualizar_lista_defs()` | Recarrega a lista de DEFs (pasta do TabWin, em ordem alfabética). |
| 12105 | `TabWonApp.abrir_editor_def(texto_inicial, ao_salvar, pai)` | Editor de DEF completo (abrir, novo, gerar de DBC, inserir linha, analisar, salvar). |
| 12590 | `TabWonApp.abrir_editor_cnv(caminho, ao_fechar, pai)` | Editor de CNV completo (linhas, validação, correção guiada, gerar de DBC/DBF). |
| 13291 | `TabWonApp.abrir_consultor_sql(consulta)` | Consultor SQL passo a passo (início, arquivos, colunas, condições, ordem, SQL e resultado). |
| 14290 | `TabWonApp.abrir_conversor_dbf_dbc()` | Conversor DBF ⟺ DBC (listas, conversão, CRC, integridade, corrigir local, importar, botão Parquet com percentual para todos ou os selecionados, os que já têm Parquet em verde e o Cancelar ao lado da barra de progresso...). |
| 15411 | `TabWonApp.abrir_estrutura_dbf(caminho)` | Janela Ver estrutura DBF: campos do DBF ou DBC, tipos SQL, CREATE TABLE em SQL padrão ou no formato de cada banco, copiar e salvar .sql. |
| 15566 | `TabWonApp.abrir_analises_cruzadas()` | Tela Análises cruzadas, aberta sobre a janela principal (com o botão 🏠 para voltar e os atalhos da tabulação suspensos): tabelas arrastáveis, ligações por arraste com seta e tipo de junção, SQL gerado ou editado, resultado, exportação, condições numa lista própria (▽ Condições: tabela, campo, condição, valor, E/OU e quantidade QTD), painel do SQL à direita aberto por padrão (faixa Ocultar/Mostrar SQL, ⟲ Redefinir e ⤵ Aplicar no diagrama), desfazer e refazer, Salvar resultado em Excel, CSV ou texto alinhado e análises salvas com cores e privacidade. |
| 17317 | `TabWonApp._itens_menu_extra()` | Itens do menu ⚙ em grupos (chave, rótulo, ação, tecla do atalho Ctrl+Shift e se aparece), usados no menu e nos atalhos. |
| 17337 | `TabWonApp._atalho_menu(chave)` | Executa o item do menu ⚙ pedido pelo atalho Ctrl+Shift, se a tela principal estiver livre e o item estiver ativo. |

## TabWonApp — menu, tema, idioma, recentes, baixados e configurações

| Linha | Função | Descrição |
|---:|---|---|
| 17352 | `TabWonApp._abrir_menu_extra(event)` | Abre o menu ⚙ em grupos separados por linhas, mostrando ao lado de cada item o atalho Ctrl+Shift. |
| 17367 | `TabWonApp._aplicar_tema(arquivo, modo, salvar, propagar)` | Troca paleta/modo, recolore tudo, reaplica ícones, opcionalmente salva e leva a troca às outras instâncias. |
| 17392 | `TabWonApp._rerenderizar_tela()` | Redesenha a tela atual após troca de tema. |
| 17416 | `TabWonApp._atualizar_botao_tema()` | Atualiza o ícone de modo de cor (botão não exibido na barra). |
| 17429 | `TabWonApp._alternar_tema_visual()` | Alterna claro → escuro → automático. |
| 17433 | `TabWonApp._vigiar_tema_auto()` | No modo automático, confere o modo do Windows a cada hora. |
| 17444 | `TabWonApp._paletas_disponiveis()` | Paletas liberadas no INI. |
| 17452 | `TabWonApp._aplicar_idioma(propagar)` | Ativa o idioma escolhido, retraduz a interface e leva a troca às outras instâncias. |
| 17470 | `TabWonApp._montar_idioma_config(corpo, top)` | Bloco de idioma das Configurações do usuário. |
| 17517 | `TabWonApp._montar_aba_idioma(aba_, cfg)` | Aba Idioma das Configurações avançadas (idiomas disponíveis e padrão). |
| 17582 | `TabWonApp.finalizar_sucesso(*a, **k)` | Envolve _finalizar_sucesso_base: cria/reaproveita o registro de Últimas pesquisas. |
| 17595 | `TabWonApp._registrar_snapshot()` | Envolve a fotografia de desfazer e agenda salvar a pesquisa recente. |
| 17600 | `TabWonApp.desfazer()` | Desfazer (Ctrl+Z) e atualizar a pesquisa recente. |
| 17603 | `TabWonApp.refazer()` | Refazer (Ctrl+Y) e atualizar a pesquisa recente. |
| 17606 | `TabWonApp._agendar_recente()` | Agenda (com atraso) a gravação da pesquisa recente. |
| 17614 | `TabWonApp._salvar_recente()` | Grava a pesquisa atual (superlog completo) nas Últimas pesquisas. |
| 17637 | `TabWonApp.abrir_recentes()` | Janela Últimas pesquisas (executar, tirar da lista). |
| 17704 | `TabWonApp._executar_recente(e)` | Carrega o superlog de uma pesquisa recente e executa direto. |
| 17734 | `TabWonApp._registrar_baixado(caminho)` | Acrescenta um arquivo salvo à lista de Baixados. |
| 17744 | `TabWonApp._atualizar_botao_baixados()` | Mostra/esconde os botões Baixados (topo e tela de resultado). |
| 17761 | `TabWonApp.abrir_baixados()` | Janela Baixados (abrir arquivo/pasta, tirar da lista, limpar). |
| 17844 | `TabWonApp._montar_icones_config(f_ap, linha)` | Combobox de modelo de ícones com prévia nas Configurações. |
| 17890 | `TabWonApp.abrir_modal_configuracoes()` | Configurações do usuário (aparência, idioma, nome, excluir preferências). |

## TabWonApp — resultado SQL, Sobre e Ajuda

| Linha | Função | Descrição |
|---:|---|---|
| 18080 | `TabWonApp.executar_consulta_sql(nome, sql, tabelas, modelo)` | Executa uma consulta SQL salva e mostra o resultado na tela de tabulação. |
| 18124 | `TabWonApp._erro_consulta_sql(m)` | Mostra erro de consulta SQL. |
| 18131 | `TabWonApp._finalizar_consulta_sql(df, dt)` | Exibe o resultado de uma consulta SQL. |
| 18158 | `TabWonApp._sair_resultado_sql()` | Sai do modo resultado SQL e restaura a barra superior. |
| 18170 | `TabWonApp._salvar_resultado_sql()` | Exporta o resultado da consulta SQL. |
| 18189 | `TabWonApp._executar_entrada_sql(entry)` | Executa uma consulta salva do tipo Q ▶. |
| 18195 | `TabWonApp._abrir_sobre()` | Abre o Sobre no idioma ativo. |
| 18198 | `TabWonApp._abrir_ajuda()` | Abre a Ajuda no idioma ativo. |
| 18201 | `TabWonApp._abrir_modal_sobre(caminho)` | Janela Sobre (logo e texto do arquivo TabWon_sobre). |
| 18279 | `TabWonApp._abrir_modal_ajuda(caminho)` | Janela de Ajuda com seções, busca e negrito (*texto*). |

## TabWonApp — tela inicial, seleção e log

| Linha | Função | Descrição |
|---:|---|---|
| 18539 | `TabWonApp.setup_ui()` | Cria a estrutura principal da janela (barra superior, área central, rodapé). |
| 18611 | `TabWonApp._criar_botoes_tela_selecao()` | Cria os botões Limpar seleções e Início. |
| 18629 | `TabWonApp._remover_botoes_tela_selecao()` | Remove esses botões. |
| 18637 | `TabWonApp._superlog_ativo()` | Diz se há um superlog carregado (atos de origem, ajustes a aplicar ou modo travado). |
| 18640 | `TabWonApp._atualizar_btn_limpar()` | Mostra "Voltar ao log original" ou "Limpar seleções" no botão, conforme haja superlog, com a dica correspondente. |
| 18659 | `TabWonApp._voltar_ao_log_original()` | 1º clique do Limpar com superlog: tira ajustes e gráficos e mantém as seleções. |
| 18678 | `TabWonApp.limpar_selecoes()` | Limpar seleções: com superlog, o 1º clique volta ao log original (`_voltar_ao_log_original`); depois, volta ao DEF puro (zera ajustes, gráficos, seleções e travas). |
| 18748 | `TabWonApp.ir_para_inicio()` | Volta à tela inicial. |
| 18800 | `TabWonApp._texto_saudacao()` | Texto de saudação com o nome do usuário. |
| 18804 | `TabWonApp._atualizar_saudacao()` | Atualiza a saudação. |
| 18810 | `TabWonApp._erro_callback(tipo, valor, tb)` | Captura erros não tratados do Tk e grava no registro. |
| 18816 | `TabWonApp._exportacao_restrita(caminho)` | Diz se um destino de exportação está na pasta do TabWon ou do TabWin (proibido, salvo liberação nas Configurações avançadas). |
| 18822 | `TabWonApp._pasta_exportacao_inicial()` | Pasta em que a janela de salvar abre: a última usada (se permitida) ou Downloads. |
| 18827 | `TabWonApp._avisar_pasta_proibida(pasta, parent)` | Avisa que não é permitido salvar exportações naquela pasta. |
| 18831 | `TabWonApp._pedir_arquivo_exportacao(parent, **kw)` | Janela de salvar XLSX/CSV que recusa as pastas proibidas e lembra a última pasta usada. |
| 18846 | `TabWonApp._motivo_pedir_pasta_tabwin()` | Diz se é preciso pedir a pasta do TabWin: pasta configurada inacessível ou nenhum DEF na pasta do TabWon. |
| 18852 | `TabWonApp._migrar_dados_usuario(pasta_usuarios_ant, log_ant)` | Ao trocar a pasta do TabWin, copia as preferências do usuário e oferece copiar as consultas salvas, se a nova pasta não tiver. |
| 18875 | `TabWonApp._trocar_pasta_tabwin(valor)` | Troca a pasta do TabWin em uso e recarrega DEFs, consultas salvas, preferências, tema, idioma e ícones. |
| 18903 | `TabWonApp._pedir_pasta_tabwin(motivo, ao_concluir)` | Janela "Onde estão os arquivos do TabWin?": procura a pasta, confere os DEFs e a permissão de gravação e grava no INI. |
| 19015 | `TabWonApp._verificar_boas_vindas()` | No primeiro uso, pede a pasta do TabWin (se não houver DEFs na pasta do TabWon) e o nome do usuário. |
| 19087 | `TabWonApp.mostrar_welcome()` | Monta a tela inicial (logo, DEF, consultas salvas, colar log). |
| 19253 | `TabWonApp._criar_widgets_frame_main()` | Cria as listas de Linhas, Colunas, Incremento, Seleções, Arquivos e o log. |
| 19373 | `TabWonApp._travar_listbox(lb)` | Impede alterar uma lista (superlog travado). |
| 19386 | `TabWonApp._travar_dbcs_por_log(quantidade)` | Exige a quantidade de DBCs definida pelo log. |
| 19392 | `TabWonApp._destravar_dbcs()` | Libera a escolha de DBCs. |
| 19399 | `TabWonApp._aplicar_travamento_super_log(travado)` | Trava/destrava as listas quando um superlog está carregado. |
| 19441 | `TabWonApp._aplicar_cores_grupos()` | Aplica as cores de grupo definidas no DEF às listas. |
| 19467 | `TabWonApp._on_paste_log(event)` | Ao colar na caixa de log, aplica automaticamente. |
| 19470 | `TabWonApp._aplicar_log_do_texto()` | Aplica o log digitado/colado na tela inicial. |
| 19482 | `TabWonApp._atualizar_log_preview(force)` | Atualiza o log exibido conforme as escolhas da tela de seleção. |
| 19538 | `TabWonApp._reescrever_log_preview(texto)` | Atualiza o quadro do log mantendo a rolagem e o cursor onde o usuário deixou. |
| 19555 | `TabWonApp._match_incremento(nome_log)` | Acha na lista o incremento citado no log. |
| 19566 | `TabWonApp.aplicar_log(texto)` | Aplica um log/superlog: carrega o DEF, marca opções, seleções, arquivos e guarda os ajustes. |
| 19714 | `TabWonApp._tem_ajustes_no_texto(texto)` | Diz se um texto de log contém [Ajustes]. |
| 19718 | `TabWonApp.carregar_logs_salvos()` | Carrega a lista de consultas salvas no seletor. |
| 19749 | `TabWonApp.on_log_salvo_selected(event)` | Carrega a consulta salva escolhida. |
| 19792 | `TabWonApp._salvar_logs_arquivo()` | Regrava o arquivo de consultas salvas (com trava e backup). |

## TabWonApp — novidades, atalhos, zoom, relatório e lote

| Linha | Função | Descrição |
|---:|---|---|
| 19823 | `TabWonApp.abrir_novidades(automatico)` | Janela Novidades da versão. |
| 19843 | `TabWonApp._ver_novidades_se_preciso()` | Controle de exibição das novidades (hoje só pelo menu). |
| 19850 | `TabWonApp.abrir_atalhos()` | Janela de atalhos de teclado em colunas (três em telas largas, duas nas menores); um grupo longo continua na coluna seguinte, e a janela rola quando não cabe na tela. |
| 19920 | `TabWonApp._na_tela_principal()` | Diz se nenhuma janela modal está aberta. |
| 19927 | `TabWonApp._no_resultado()` | Diz se a instância está na tela de resultados, mesmo quando a janela dela está escondida atrás de outra aba. |
| 19938 | `TabWonApp._atalho(acao)` | Executa a ação de um atalho conforme a tela. |
| 19961 | `TabWonApp._buscar_proximo()` | F3: próximo resultado da busca. |
| 19969 | `TabWonApp._instalar_atalhos()` | Liga os atalhos de teclado. |
| 19988 | `TabWonApp._altura_linha()` | Altura da linha da tabela conforme o zoom. |
| 19991 | `TabWonApp._fonte_tabela()` | Fonte da tabela conforme o zoom. |
| 19994 | `TabWonApp._zoom_tabela(passo)` | Aumenta/diminui/restaura o zoom da tabela e salva. |
| 20003 | `TabWonApp.gerar_relatorio_problema()` | Gera o ZIP de relatório de problema. |
| 20051 | `TabWonApp._def_da_entrada(e)` | Caminho do DEF de uma consulta salva (ou do log da tela), se ele estiver na pasta do TabWin. |
| 20060 | `TabWonApp._dbcs_da_entrada(e)` | DBC que o DEF da consulta lista, para escolher no lote. |
| 20068 | `TabWonApp._dbcs_do_log(e)` | DBC gravados na seção [Arquivos] de uma consulta salva (vazio para SQL ou log sem DBC). |
| 20073 | `TabWonApp._tarefas_lote(entradas, modo, dbcs, trocar)` | Monta as tabulações do lote: as consultas sem DBC usam os DBC escolhidos (as outras, os delas, a não ser que se peça para trocar), juntando os DBC numa tabulação ou fazendo uma por DBC. |
| 20094 | `TabWonApp._nomes_saida_lote(n, nome, formato, um_arquivo)` | Nomes dos arquivos do lote: 01_nome, 02_nome… ou nome.xlsx com uma planilha por consulta. |
| 20100 | `TabWonApp._estado_tela_lote()` | Guarda o estado da tela de seleção (o log da prévia) antes de rodar as consultas em lote. |
| 20114 | `TabWonApp._restaurar_tela_lote(est)` | Volta a tela de seleção ao que era antes do lote, saindo do resultado e reaplicando o log guardado. |
| 20131 | `TabWonApp.abrir_lote()` | Janela Consultas em lote, em passos: consultas, DBC para as que não têm, como tabular (juntar ou cada DBC), formato (XLSX com log, CSV sem log ou TXT alinhado com log), nome, pasta e prévia dos arquivos. |
| 20409 | `TabWonApp._iniciar_lote(tarefas, pasta, abrir, saida)` | Começa o lote: cobre a janela principal, mostra o aviso centralizado para aguardar e roda as tabulações uma a uma. |
| 20454 | `TabWonApp._lote_cobrir()` | Mantém a cobertura da janela principal e o aviso do lote por cima, para as tabulações não aparecerem na tela. |
| 20462 | `TabWonApp._lote_proxima()` | Carrega a próxima tabulação do lote (consulta e, se for o caso, os DBCs escolhidos) e a executa. |
| 20512 | `TabWonApp._lote_gravar_resultado(st)` | Grava o resultado da tabulação atual do lote: arquivo XLSX/CSV numerado (via temporário) ou nova planilha no arquivo único. |
| 20531 | `TabWonApp._lote_vigiar()` | Acompanha o fim de cada tabulação do lote e grava o resultado. |
| 20562 | `TabWonApp._lote_concluiu(ok, msg)` | Registra o resultado de uma consulta do lote. |
| 20566 | `TabWonApp._lote_salvar_pasta_unica(st)` | Completa a planilha Índice e grava o arquivo único do lote. |
| 20600 | `TabWonApp._lote_fim()` | Grava o arquivo único (se escolhido), volta a tela de seleção ao que era antes e mostra o resumo, com a opção de abrir a pasta. |
| 20641 | `TabWonApp._abrir_arquivo_lote(cam)` | Abre o arquivo gravado pelas consultas em lote no programa padrão do sistema. |
| 20648 | `TabWonApp._abrir_pasta_lote(alvo)` | Abre a pasta dos arquivos do lote no explorador (selecionando o arquivo único, quando houver). |

## TabWonApp — consultas, DEF, seleções e processamento

| Linha | Função | Descrição |
|---:|---|---|
| 20658 | `TabWonApp.gerenciar_consultas_salvas()` | Janela Gerenciar (carregar, renomear, excluir, editar SQL). |
| 20891 | `TabWonApp.mostrar_campos(mostrar)` | Mostra/esconde a área de seleção. |
| 20902 | `TabWonApp.verificar_pendencias()` | Lista o que falta escolher para executar. |
| 20919 | `TabWonApp._ajustar_modo_incremento()` | Incremento múltiplo com Coluna 'Não ativa'; único com Coluna ativa. |
| 20931 | `TabWonApp.validar_botao_executar()` | Habilita o botão Executar Tabulação quando não há pendências. |
| 20937 | `TabWonApp.carregar_defs()` | Lista os DEFs da pasta do TabWin, em ordem alfabética. |
| 20945 | `TabWonApp.on_def_selected(event)` | Carrega o DEF escolhido e preenche todas as listas. |
| 21069 | `TabWonApp.on_coluna_selected(event)` | Reage à escolha de coluna. |
| 21076 | `TabWonApp.on_incremento_selected(event)` | Reage à escolha de incremento. |
| 21083 | `TabWonApp.atualizar_lista_ativa(idx)` | Atualiza a lista de seleções ativas. |
| 21099 | `TabWonApp.incluir_selecao()` | Move uma seleção para Ativas. |
| 21120 | `TabWonApp.excluir_selecao()` | Tira uma seleção de Ativas. |
| 21142 | `TabWonApp.configurar_filtro_ativo()` | Janela de valores de uma seleção (marcar categorias, buscar, colar códigos). |
| 21351 | `TabWonApp.executar_tabulacao()` | Valida e inicia o processamento em segundo plano com a tela de progresso. |
| 21422 | `TabWonApp._resetar_graficos()` | Apaga os gráficos. |
| 21429 | `TabWonApp._restaurar_estado()` | Repreenche as listas a partir do DEF carregado. |
| 21475 | `TabWonApp._serie_normalizada(df, coluna, n_chars, cache, pos)` | Coluna de códigos normalizada (com cache) para filtrar. |
| 21482 | `TabWonApp._serie_e_conjunto_filtro(df, item, nome_sel, cache_series, cache_codes)` | Coluna e conjunto de códigos aceitos de uma seleção. |
| 21509 | `TabWonApp._diagnostico_nao_classificados(df, linha_info, coluna_info, inv_l, inv_c, ef)` | Monta a mensagem de erro quando todos os registros ficam não classificados, com exemplos de valores do arquivo e de códigos do CNV. |
| 21529 | `TabWonApp._mostrar_debug_sem_registros()` | Mensagem "Mais informações" do aviso de tabela zerada: mostra o [Debug de Filtros] com o que conferir. |
| 21533 | `TabWonApp._pivot_zerado(linha_info, coluna_info, incrementos, ign_linhas, ign_colunas)` | Tabela com zeros, como no TabWin, para quando as seleções não deixam nenhum registro: categorias do CNV (se não forem suprimidas) e as colunas da tabulação. |
| 21550 | `TabWonApp._conferir_filtros_sem_cache(dbcs, colunas, seletividade, cancelado=None)` | Quando as seleções não deixam registros, lê os DBC de novo sem o cache Parquet; se o cache não correspondia, troca-o e pede nova leitura. |
| 21636 | `TabWonApp._codigos_do_filtro(nome_sel, cache_codes)` | Códigos aceitos de uma seleção. |
| 21642 | `TabWonApp._colunas_necessarias(linha_info, coluna_info, incrementos, filtros)` | Lista as colunas do DBC realmente necessárias (leitura mais rápida). |
| 21656 | `TabWonApp._avisar_conversao(qtd)` | Informa que DBCs estão sendo convertidos para o cache. |
| 21666 | `TabWonApp.processar_dados(linha_info, coluna_info, incrementos, dbcs_escolhidos, filtros, ign_linhas, ign_colunas)` | Lê os DBCs, aplica filtros e CNVs e monta a tabela cruzada, com a coluna Total quando há Coluna ativa e mais de uma coluna; se as seleções não deixam registros, mostra a tabela com zeros, como no TabWin, e confere uma vez por sessão os DBC sem o cache Parquet (roda em thread). |

## TabWonApp — tela de resultado e gráficos

| Linha | Função | Descrição |
|---:|---|---|
| 21881 | `TabWonApp._finalizar_sucesso_base(pivot, regs, tempo, erros, total_original, tempo_seg)` | Mostra a tela de resultado (barras, tabela, log, painel) e reaplica ajustes do superlog. |
| 22201 | `TabWonApp._render_graficos()` | Desenha todos os gráficos no painel. |
| 22235 | `TabWonApp._grafico_tem_incompatibilidade(cfg)` | Verifica se o gráfico aponta para colunas inexistentes ('Necessário editar'). |
| 22266 | `TabWonApp._normalizar_eixos_cfg(cfg)` | Ajusta a configuração de eixos do gráfico às colunas atuais. |
| 22310 | `TabWonApp._render_um_grafico_accordion(cfg)` | Cria o card de um gráfico (cabeçalho, editar, excluir, rodapé). |
| 22409 | `TabWonApp._preencher_rodape(txt_widget, texto)` | Escreve o rodapé do gráfico com negrito. |
| 22421 | `TabWonApp._obter_formato_label(coluna)` | Formato de uma coluna para rótulos do gráfico. |
| 22426 | `TabWonApp._desenhar_grafico_inline(cfg, ax, fig, canvas)` | Desenha os tipos clássicos (barras, pizza, área, linhas, dispersão, empilhadas...). |
| 22793 | `TabWonApp._desenhar_ref_estat(ax, cfg, tipo, serie, labels)` | Desenha média, mediana, faixa de desvio e tendência no gráfico. |
| 22820 | `TabWonApp._copiar_grafico_png_cfg(gid)` | Copia o gráfico como imagem com rodapé. |
| 22899 | `TabWonApp._excluir_grafico_cfg(gid)` | Exclui um gráfico. |
| 22910 | `TabWonApp._editar_grafico_cfg(gid)` | Abre o modal para editar um gráfico. |
| 22918 | `TabWonApp._obter_nomes_x()` | Opções de eixo X. |
| 22924 | `TabWonApp._obter_colunas_numericas()` | Colunas numéricas disponíveis para eixo Y. |
| 22929 | `TabWonApp._sugerir_nome_grafico(ignorar_id)` | Sugere 'Gráfico N' sem repetir. |
| 22941 | `TabWonApp._titulo_grafico_em_uso(titulo, ignorar_id)` | Verifica título de gráfico repetido. |
| 22950 | `TabWonApp.abrir_modal_grafico(cfg_editando)` | Modal Criar/Editar gráfico (tipos, eixos, opções, estatística, rodapé). |
| 23427 | `TabWonApp._dados_gauge(cfg, df_sem, cols_sel)` | Prepara os valores do velocímetro e do linear gauge. |
| 23468 | `TabWonApp._desenhar_grafico_novo(tipo, cfg, df_sem, ax, fig, canvas)` | Desenha os tipos novos (histograma, Pareto, mapa de calor, gauges, boxplot, pirâmide, treemap...). |

## TabWonApp — tabela de resultado

| Linha | Função | Descrição |
|---:|---|---|
| 23755 | `TabWonApp._refresh_log_text_widget()` | Atualiza a caixa de log do resultado. |
| 23765 | `TabWonApp._valor_para_exibir(valor, formato, index_eh_total)` | Texto de uma célula conforme o formato da coluna. |
| 23770 | `TabWonApp._autoajustar_colunas_tree()` | Ajusta a largura das colunas ao conteúdo. |
| 23786 | `TabWonApp._render_resultado()` | Preenche a tabela de resultado (formatos, zebra, destaques, TOTAL). |
| 23937 | `TabWonApp._on_tree_right_click(event)` | Menu de contexto da tabela. |
| 23997 | `TabWonApp._linhas_visiveis()` | Quantas linhas da tabela cabem na tela (usado no Page Up e no Page Down). |
| 24003 | `TabWonApp._sel_ver(r_, c_)` | Rola a tabela, na vertical e na horizontal, até a célula indicada. |
| 24018 | `TabWonApp._tecla_resultado(event, acao)` | Leva as teclas de navegação para a tabela de resultados quando o foco está em outro ponto da janela principal. |
| 24031 | `TabWonApp._sel_teclado(acao, event)` | Navegação pelo teclado na tabela: setas, Shift, Ctrl, Home, End, Page Up e Page Down. |
| 24075 | `TabWonApp._sel_pos(x, y)` | Linha e coluna da célula sob o ponteiro na tabela de resultados. |
| 24083 | `TabWonApp._sel_limites()` | Primeira e última linha e coluna do trecho selecionado. |
| 24089 | `TabWonApp._sel_contem(pos)` | Diz se a célula está dentro do trecho selecionado. |
| 24093 | `TabWonApp._sel_dimensoes()` | Quantidade de linhas e colunas do trecho selecionado. |
| 24097 | `TabWonApp._sel_limpar(*_)` | Desfaz a seleção de células (Esc). |
| 24100 | `TabWonApp._sel_tudo()` | Seleciona a tabela inteira (Ctrl+A). |
| 24106 | `TabWonApp._sel_press(event)` | Começa a seleção de células com o clique (Shift + clique estende a seleção). |
| 24121 | `TabWonApp._sel_motion(event)` | Estende a seleção enquanto o mouse é arrastado, rolando a tabela nas bordas. |
| 24137 | `TabWonApp._sel_release(event)` | Termina o arraste da seleção de células. |
| 24141 | `TabWonApp._sel_faixa(event, modo, inicio)` | Seleciona linhas ou colunas inteiras pelos números das linhas ou pelas letras das colunas. |
| 24165 | `TabWonApp._sel_menu_faixa(event)` | Menu do botão direito sobre os números e as letras, com "Copiar seleção". |
| 24174 | `TabWonApp._sel_texto()` | Monta o texto do trecho selecionado, com colunas separadas por tabulação (com `titulos=True`, acrescenta a linha de títulos das colunas). |
| 24187 | `TabWonApp._sel_copiar()` | Copia o trecho selecionado para a área de transferência (Ctrl+C; com títulos, Ctrl+Shift+C). |
| 24198 | `TabWonApp._sel_repassar(label, evento, acao)` | Repassa à tabela os cliques e a roda do mouse feitos sobre o realce da seleção. |
| 24214 | `TabWonApp._acompanhar_rolagem(faixa)` | Redesenha na hora a faixa de números/letras, a seleção e os destaques ao rolar a tabela, sem atraso em relação às linhas. |
| 24226 | `TabWonApp._ligar_rotulo_celula(lab)` | Repassa à tabela os cliques e a rolagem feitos sobre os rótulos desenhados por cima das células. |
| 24233 | `TabWonApp._regras_cond_ativas(cols_df)` | Regras condicionais que valem para as colunas atuais, com as colunas-alvo e os valores já lidos. |
| 24244 | `TabWonApp._avaliar_cond_linha(regras, vals, contar)` | Aplica as regras condicionais a uma linha: cor da linha inteira e cor de cada célula destacada. |
| 24260 | `TabWonApp._dest_cor_fundo(it)` | Cor de fundo atual de uma linha da tabela (TOTAL, destaque, regra ou zebra). |
| 24271 | `TabWonApp._dest_redesenhar()` | Desenha, nas linhas visíveis, as células destacadas pelas regras e o texto colorido das colunas destacadas. |
| 24321 | `TabWonApp._sel_redesenhar()` | Desenha o realce e a borda do trecho selecionado nas células visíveis. |
| 24380 | `TabWonApp._ctx_ocultar_total()` | Oculta/mostra o TOTAL pelo menu de contexto. |
| 24389 | `TabWonApp._ctx_excluir_linha(label_linha)` | Exclui linha pelo menu de contexto. |
| 24405 | `TabWonApp._ctx_excluir_coluna(nome_col)` | Exclui coluna pelo menu de contexto. |
| 24416 | `TabWonApp._ctx_formatar_coluna(nome_col)` | Formata coluna pelo menu de contexto. |
| 24420 | `TabWonApp._on_tree_double_click(event)` | Duplo clique no separador dos títulos: autoajusta a largura das colunas (nas células não abre edição). |
| 24428 | `TabWonApp._texto_celula(row_id, col_id)` | Texto exibido numa célula do resultado. |
| 24435 | `TabWonApp._copiar_valor_celula(row_id, col_id)` | Copia o valor de uma célula para a área de transferência. |
| 24440 | `TabWonApp._fechar_selecao_celula(*_)` | Fecha o campo de seleção de texto aberto sobre uma célula. |
| 24447 | `TabWonApp._on_heading_press(event)` | Início de clique/arraste no cabeçalho. |
| 24461 | `TabWonApp._segurar_cancelar()` | Cancela a espera do clique segurado no nome da coluna. |
| 24468 | `TabWonApp._segurar_disparou(ev)` | Marca o clique segurado no nome da coluna, para abrir o menu da coluna ao soltar. |
| 24475 | `TabWonApp._on_heading_motion(event)` | Arraste de coluna pelo cabeçalho. |
| 24485 | `TabWonApp._on_heading_release(event)` | Solta: ordena (clique) ou move a coluna (arraste). |
| 24524 | `TabWonApp._redesenhar_letras()` | Atualiza a linha de letras (A, B, C) acima da tabela. |
| 24559 | `TabWonApp._redesenhar_numeros()` | Atualiza a numeração das linhas. |

## TabWonApp — formatação, Funções, transposição e busca

| Linha | Função | Descrição |
|---:|---|---|
| 24581 | `TabWonApp._ordenar_pela_primeira(asc)` | Ordena pela primeira coluna (categorias), em ordem natural (números como números), mantendo o TOTAL no fim. |
| 24596 | `TabWonApp._ordenar_por(coluna)` | Ordena pela coluna clicada (alternando crescente/decrescente), inclusive a primeira coluna. |
| 24627 | `TabWonApp._opcoes_colunas_para(operacao)` | Colunas válidas para uma operação. |
| 24638 | `TabWonApp.abrir_modal_formatar_coluna_simples(col_nome)` | Modal rápido de formatação de uma coluna. |
| 24681 | `TabWonApp.abrir_modal_detalhes()` | Modal Detalhes da tabulação (título, 1ª coluna, linha TOTAL, coluna Total, troca de linhas e colunas, cores). |
| 24801 | `TabWonApp._ato_calculo(calc, colunas, params, destinos, fmt)` | Monta o ato de uma Função. |
| 24808 | `TabWonApp._nome_unico(base, reservados)` | Gera nome de coluna único (acrescenta 2, 3...). |
| 24816 | `TabWonApp._rotulo_primeira()` | Rótulo da primeira coluna. |
| 24820 | `TabWonApp._texto_da_coluna(df_sem, col)` | Valores de uma coluna como texto (inclui a 1ª coluna). |
| 24835 | `TabWonApp._calcular_texto(calc, df_sem, cols, params)` | Funções de texto (esquerda, direita, meio, concatenar). |
| 24858 | `TabWonApp._resolver_cols_calculo(cols)` | Resolve as colunas de uma Função. |
| 24867 | `TabWonApp._destinos_calculo(calc, nome, cols, params)` | Nomes das colunas criadas por uma Função. |
| 24873 | `TabWonApp._aplicar_calculo(calc, cols, params, destinos, fmt)` | Cria as colunas de uma Função. |
| 24896 | `TabWonApp._ato_exec_calculo(kw)` | Executa uma Função a partir do ato. |
| 24915 | `TabWonApp.abrir_modal_calculos()` | Abre as Funções (atalho). |
| 24918 | `TabWonApp.abrir_modal_funcoes()` | Modal Funções (ƒ). |
| 25260 | `TabWonApp._transpor_resultado(ativo)` | Troca linhas por colunas (e volta). |
| 25298 | `TabWonApp._ato_exec_transpor(kw)` | Executa a transposição a partir do ato. |
| 25303 | `TabWonApp._cor_nova_destaque_coluna()` | Próxima cor livre para destacar uma coluna (roxo, azul, verde…). |
| 25309 | `TabWonApp._definir_destaque_coluna(nome, ativo, cor, registrar, snapshot)` | Destaca ou tira o destaque de uma coluna e grava o Ato "destacar coluna" no superlog. |
| 25321 | `TabWonApp._alternar_destaque_coluna(nome, ativo)` | Destacar coluna / Remover destaque do menu da coluna. |
| 25326 | `TabWonApp._destacar_colunas_novas(antes, var)` | Destaca as colunas criadas por uma função quando a opção "Destacar coluna" está marcada. |
| 25338 | `TabWonApp._substituir_ultimo_snapshot()` | Atualiza o último ponto do desfazer com o estado atual. |
| 25345 | `TabWonApp._mover_destaque_coluna(de, para)` | Leva o destaque junto quando a coluna é renomeada. |
| 25349 | `TabWonApp._soltar_destaque_coluna(nome)` | Tira o destaque de uma coluna excluída. |
| 25352 | `TabWonApp._ato_exec_destacar_coluna(kw)` | Refaz o Ato "destacar coluna" ao aplicar um superlog. |
| 25361 | `TabWonApp._caixa_destacar_coluna(pai, **pack)` | Caixa "Destacar coluna", desmarcada, das janelas que criam colunas. |
| 25371 | `TabWonApp._tag_destaque(rotulo)` | Tag de cor de um destaque da busca. |
| 25377 | `TabWonApp._configurar_tags_destaque()` | Configura as cores dos destaques. |
| 25382 | `TabWonApp._atualizar_botoes_destaque()` | Mostra/esconde Limpar destaques e Subir/Descer destacados. |
| 25400 | `TabWonApp.limpar_destaques()` | Remove os destaques. |
| 25409 | `TabWonApp.mover_destacados()` | Leva as linhas destacadas para o topo/fim. |
| 25425 | `TabWonApp._mover_linhas(rotulos, posicao)` | Move linhas para o topo ou o fim. |
| 25437 | `TabWonApp._ato_exec_mover_linhas(kw)` | Executa o ato de mover linhas. |
| 25444 | `TabWonApp._remover_marca_busca()` | Tira a marca da célula encontrada. |
| 25452 | `TabWonApp._tela_resultado_ativa()` | Diz se a tela de resultado está visível (o Ctrl+F só funciona nela). |
| 25458 | `TabWonApp._marcar_celula(item, coluna_idx, texto)` | Destaca em laranja a célula encontrada pela busca, rola a tabela até ela e acompanha a rolagem. |
| 25473 | `TabWonApp._reposicionar_marca_busca()` | Reposiciona o destaque da célula encontrada ao rolar a tabela, escondendo-o quando sai da área visível. |
| 25484 | `TabWonApp.abrir_busca(aba)` | Janela Buscar na tabela, com as abas Pesquisa e Condicional (regras que destacam células ou linhas pelo valor). |

## TabWonApp — configurações avançadas e Estatística

| Linha | Função | Descrição |
|---:|---|---|
| 25818 | `TabWonApp.abrir_config_avancadas()` | Configurações avançadas (pasta do TabWin, menu, consultas, identificadores, cores, ícones, usuários, idioma). |
| 26394 | `TabWonApp._exportar_configuracoes(parent)` | Exporta num ZIP as configurações, consultas, análises, últimas pesquisas e preferências (sem DBC, DBF ou Parquet). |
| 26422 | `TabWonApp._importar_configuracoes(parent, caminho, confirmar)` | Importa um ZIP de configurações: mostra o resumo, guarda uma cópia das atuais, junta o que falta e recarrega as consultas. |
| 26483 | `TabWonApp._ato_estatistica(est, colunas, params, destinos, fmt)` | Monta o ato de uma estatística. |
| 26491 | `TabWonApp._calcular_estat_saidas(est, cols_reais, params)` | Calcula as colunas de uma estatística. |
| 26511 | `TabWonApp._nomes_destinos(est, nome, params)` | Nomes das colunas criadas por uma estatística. |
| 26525 | `TabWonApp._aplicar_saidas_estat(est, cols_reais, params, destinos, fmt, saidas)` | Cria as colunas da estatística. |
| 26542 | `TabWonApp._ato_exec_estatistica(kw)` | Executa uma estatística a partir do ato. |
| 26560 | `TabWonApp._mostrar_relatorio_estat(titulo, texto, pai)` | Janela de relatório estatístico com Copiar. |
| 26588 | `TabWonApp.abrir_modal_estatistica()` | Modal Estatística (Ø). |

## TabWonApp — operações e edição de colunas

| Linha | Função | Descrição |
|---:|---|---|
| 26837 | `TabWonApp.abrir_modal_operacao(operacao)` | Modal de operação (+ − × ÷ % datas). |
| 27021 | `TabWonApp.abrir_modal_adicionar_coluna()` | Modal Adicionar coluna. |
| 27151 | `TabWonApp.abrir_modal_editar_colunas()` | Modal Editar/Mover colunas. |
| 27245 | `TabWonApp.abrir_modal_excluir()` | Modal Excluir linhas/colunas. |

## TabWonApp — log, cópia, exportação e nova consulta

| Linha | Função | Descrição |
|---:|---|---|
| 27312 | `TabWonApp._texto_log(incluir_ajustes, incluir_graficos)` | Texto do log com ou sem ajustes/gráficos. |
| 27324 | `TabWonApp._descricao_consulta_atual()` | Descrição da consulta salva carregada, se o superlog na tela ainda for o dela. |
| 27329 | `TabWonApp._avisar_exigencia_arquivos()` | Avisa quando a consulta exige uma quantidade fixa de arquivos. |
| 27372 | `TabWonApp._texto_log_sem_graficos()` | Log sem a seção de gráficos. |
| 27386 | `TabWonApp._texto_log_com_tag(incluir_ajustes, incluir_graficos)` | Log com a marcação de superlog. |
| 27395 | `TabWonApp._nome_ja_existe(nome, ignorar_idx)` | Verifica nome de consulta repetido. |
| 27401 | `TabWonApp.salvar_log()` | Janela Salvar consulta. |
| 27479 | `TabWonApp.copiar_log()` | Copia o log simples. |
| 27492 | `TabWonApp.copiar_super_log()` | Copia o superlog. |
| 27500 | `TabWonApp.abrir_modal_copiar()` | Menu/modal de cópia da tabela. |
| 27560 | `TabWonApp._texto_puro_vertical()` | Tabela como texto puro vertical (WhatsApp). |
| 27580 | `TabWonApp._copiar_imagem_tabela()` | Gera PNG da tabela + log e copia. |
| 27678 | `TabWonApp._montar_log(regs, tempo, erros)` | Monta o log da tabulação (opções, seleções, arquivos, registros, tempo). |
| 27719 | `TabWonApp._abrir_escolha_campos_registros()` | Janela Escolhe Campos de Salvar registros. |
| 27878 | `TabWonApp._executar_exportacao_registros(caminho, campos, tamanhos, ctx)` | Executa a gravação dos registros com progresso. |
| 27940 | `TabWonApp._filtrar_registros(df, ctx)` | Aplica os filtros da consulta aos registros. |
| 27965 | `TabWonApp._gravar_registros_xlsx(caminho, campos, tamanhos, ctx, progresso, cancelado)` | Grava os registros em XLSX. |
| 28045 | `TabWonApp._sanitizar_nome_planilha(nome)` | Limpa o nome da aba do Excel. |
| 28050 | `TabWonApp._celulas_resultado()` | Títulos e células formatadas da tabela de resultado, usados no CSV e no TXT alinhado. |
| 28064 | `TabWonApp._exportar_com_log(caminho, formato, com_log)` | Grava o resultado em XLSX (formatado, com o log), CSV ou TXT com as colunas alinhadas; no CSV e no TXT, o log é opcional. |
| 28089 | `TabWonApp._preencher_planilha_resultado(ws)` | Escreve a tabela de resultado (títulos, formatos, TOTAL e log) numa planilha do openpyxl; usado na exportação XLSX e no lote. |
| 28138 | `TabWonApp._aplicar_destaques_planilha(ws, df, cols, start_row)` | Leva para o XLSX as cores das linhas, células e colunas destacadas. |
| 28169 | `TabWonApp._mostrar_sucesso_export(caminho, abrir_arquivo, abrir_pasta, parent)` | Janela 'Salvo com sucesso' (abrir arquivo/diretório) e registra em Baixados. |
| 28192 | `TabWonApp.exportar_xlsx()` | Exportar XLSX (Ctrl+E). |
| 28209 | `TabWonApp.exportar_csv()` | Exportar CSV (Ctrl+Shift+E). |
| 28226 | `TabWonApp._html_tabela(incluir_log)` | Tabela em HTML (cópia formatada). |
| 28267 | `TabWonApp._html_clipboard(html)` | Coloca HTML na área de transferência do Windows. |
| 28290 | `TabWonApp.nova_consulta()` | Volta à seleção mantendo o superlog e os gráficos. |
| 28397 | `TabWonApp.finalizar_erro(msg)` | Mostra erro do processamento e volta à seleção. |
| 28422 | `_grupo_processo()` | Identificador do grupo de instâncias deste TabWon (processo e hora de abertura). |
| 28427 | `_limite_instancias(cfg)` | Quantas instâncias podem ficar abertas ao mesmo tempo, conforme o INI (padrão 5, de 1 a 9). |
| 28433 | `_pasta_sessoes()` | Pasta local onde ficam as sessões das instâncias abertas (LOCALAPPDATA\TabWon\sessoes no Windows); cria se não existir. |
| 28443 | `_travar_arquivo(caminho)` | Abre e trava o arquivo .lock da sessão; devolve o arquivo aberto ou None se outro processo já o trava. |
| 28463 | `_soltar_trava(f)` | Solta a trava e fecha o arquivo .lock. |
| 28478 | `_sessao_viva(ident)` | Diz se a sessão ainda pertence a um TabWon aberto (a trava do .lock está em uso). |
| 28487 | `_ler_json_sessao(caminho)` | Lê o JSON de uma sessão; None quando não existe ou está inválido. |
| 28493 | `_gravar_json_sessao(caminho, dados)` | Grava o JSON da sessão de forma segura (arquivo temporário, gravação em disco e troca). |
| 28503 | `_apagar_sessao(ident)` | Apaga os arquivos .json, .lock e .cmd de uma sessão. |
| 28510 | `_sessoes_do_disco()` | Lista as sessões gravadas na pasta de sessões, com grupo e número da instância. |
| 28521 | `_instancia_de(widget)` | Janela de instância a que pertence um widget (sobe pelos pais). |
| 28532 | `_app_viva(app)` | Diz se a janela da instância ainda existe e não foi fechada. |
| 28537 | `_janela_ativa()` | Janela visível da instância ativa (ou de outra instância), para servir de dona de diálogos. |
| 28546 | `_despachar_atalho(evento, seq)` | Entrega um atalho de teclado só à instância onde ele foi digitado. |
| 28560 | `_instalar_despachante(raiz, seq)` | Liga uma vez o atalho global que repassa a tecla à instância certa. |
| 28568 | `class _JanelaInstancia` | Janela de uma instância do TabWon no mesmo processo, com atalhos próprios e tarefas agendadas que param quando ela fecha. |
| 28569 | `_JanelaInstancia.__init__(raiz)` | Cria a janela da instância sobre a raiz oculta do TabWon. |
| 28574 | `_JanelaInstancia.bind_all(sequence, func, add)` | Registra um atalho só para esta instância (ou lista os atalhos dela). |
| 28583 | `_JanelaInstancia.unbind_all(sequence)` | Remove um atalho desta instância. |
| 28586 | `_JanelaInstancia.after(ms, func, *args)` | Agenda uma tarefa que não roda se a instância já foi fechada. |
| 28595 | `_JanelaInstancia.destroy()` | Fecha a janela e tira a instância da lista; fechada a última, encerra o TabWon. |
| 28601 | `_instancia_destruida(janela)` | Atualiza a lista de instâncias quando uma janela é fechada e encerra o TabWon se não sobrar nenhuma. |
| 28611 | `_mostrar_instancia(alvo, origem)` | Mostra a instância alvo no mesmo lugar e tamanho (ou maximizada) da origem e esconde a origem. |
| 28635 | `_atualizar_todas_barras()` | Redesenha as abas de instâncias de todas as instâncias abertas. |
| 28641 | `_segundos_desde_inicio_processo()` | Segundos desde o início do processo do TabWon, para o registro do tempo de abertura. |
| 28666 | `_fora_das_configuracoes(nome)` | Diz se um arquivo fica fora da exportação de configurações (DBC, DBF, Parquet, temporários e executáveis). |
| 28671 | `_pasta_backup_configs()` | Pasta das cópias das configurações feitas antes de cada importação. |
| 28675 | `_arquivos_configuracoes()` | Lista os arquivos que entram na exportação de configurações, com o caminho dentro do ZIP. |
| 28697 | `_caminho_importacao_valido(nome)` | Confere se um caminho do ZIP de configurações é permitido (sem sair das pastas previstas). |
| 28710 | `_data_br(texto)` | Data e hora AAAA-MM-DD HH:MM:SS em DD/MM/AAAA HH:MM. |
| 28715 | `_sufixo_livre(nome, ocupados)` | Acrescenta (2), (3)… ao nome enquanto ele já estiver em uso. |
| 28724 | `_plano_importacao(conteudo)` | Compara o ZIP com o que já existe e monta o que será importado (INI, consultas, SQL, análises e arquivos), com o resumo. |
| 28794 | `_copia_configuracoes_atuais()` | Grava um ZIP das configurações atuais antes de importar (guarda as 10 últimas). |
| 28815 | `_aplicar_importacao(plano)` | Grava o que foi importado, mantendo a pasta do TabWin local quando a do ZIP não existe neste computador. |

## Inicialização e loader

| Linha | Função | Descrição |
|---:|---|---|
| 28847 | `_avisar_loader()` | Avisa o loader (TabWon.exe) que a janela está pronta, acionando o evento cujo nome vem em `TABWON_LOADER_EVENTO`. Sem loader, não faz nada. |

_Total: 675 funções, métodos e classes._