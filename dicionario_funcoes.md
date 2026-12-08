# TabWon 1.00.5 — Referência das funções do código-fonte

Referência rápida das funções e classes do `TabWon.py`, na ordem em que aparecem no arquivo. Os números de linha valem para a versão 1.00.5, entregue em 08/12/2026; funções internas (definidas dentro de outras) não estão listadas.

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
| 44 | `_carregar_mpl()` | Carrega o matplotlib só na primeira vez que um gráfico é desenhado (abertura mais rápida). |
| 61 | `class _DuckDBSobDemanda` | Substituto do módulo duckdb que só o importa no primeiro uso (Consultor SQL e consultas Q). |
| 62 | `_DuckDBSobDemanda.__getattr__(nome)` | Importa o duckdb de verdade, troca a variável global e devolve o atributo pedido. |
| 93 | `_migrar_cache_antigo(antigo, novo)` | Move o cache Parquet das versões anteriores (`TabWon_configs/.cache_dbc`) para a pasta visível `TabWon_parquet`, juntando os índices se as duas existirem. |
| 172 | `_log(msg)` | Registra uma mensagem com data/hora no registro de eventos da sessão (usado no relatório de problema). |
| 179 | `_normalizar_texto(texto)` | Remove acentos, deixa minúsculo e apara espaços; base de todas as comparações de texto. |
| 185 | `_prefixo_alinhado(prefixo, widget)` | Completa um prefixo (S ▶, L ▶, Q ▶) com espaços até a mesma largura em pixels, para alinhar listas. |
| 203 | `centralizar(janela, parent)` | Centraliza uma janela sobre a janela-mãe (ou na tela) e a traz para frente. |
| 223 | `_bind_escape(janela)` | Faz a tecla Esc fechar a janela. |

## Motor de tema (cores claro/escuro)

| Linha | Função | Descrição |
|---:|---|---|
| 355 | `_para_hex(v)` | Converte qualquer cor do Tk (nome ou #rgb) em #rrggbb. |
| 373 | `_cor_heuristica(tipo, h)` | Calcula a cor equivalente no tema atual quando a cor não está na paleta (clareia/escurece por tipo de uso). |
| 387 | `_traduzir_cor(tipo, v)` | Troca uma cor 'de fábrica' pela cor correspondente da paleta/modo ativos. |
| 398 | `_tipo_opcao(k)` | Classifica uma opção de widget (bg, fg, select, highlight...) para saber como recolorir. |
| 405 | `_traduzir_dict(d)` | Aplica _traduzir_cor a todas as opções de cor de um dicionário de configuração. |
| 421 | `_cores_de(d)` | Extrai apenas as opções de cor de um dicionário de configuração. |
| 437 | `_options_tema(cnf, kw)` | Gancho no _options do Tk: traduz as cores antes de criar/configurar qualquer widget. |
| 445 | `_configure_tema(cmd, cnf, kw)` | Gancho no configure: guarda as cores originais pedidas e aplica as do tema. |
| 462 | `_opcoes_cor_widget(w)` | Lista as opções de cor que um widget aceita. |
| 471 | `_cor_bruta(w, opcao, valor)` | Lê o valor de uma opção diretamente no Tcl, sem passar pelos ganchos. |
| 476 | `_tematizar_widget(w, recolorir)` | Recolore um widget segundo o tema atual, guardando as cores originais. |
| 487 | `_bw_init_tema(master, widgetName, cnf, kw, extra)` | Gancho na criação de widgets: registra cores originais e tematiza na hora. |
| 496 | `_tv_tag_tema(tagname, option, **kw)` | Gancho em Treeview.tag_configure: traduz as cores das tags (zebra, destaques). |
| 504 | `_create_text_tema(*args, **kw)` | Gancho em Canvas.create_text: traduz a cor do texto. |
| 517 | `_canvas_create_tema(itemType, args, kw)` | Gancho na criação de itens de Canvas: registra e traduz cores. |
| 528 | `_canvas_delete_tema(*args)` | Gancho em Canvas.delete: limpa o registro de cores dos itens apagados. |
| 540 | `_lb_delete_tema(first, last)` | Gancho em Listbox.delete: limpa as cores registradas por item. |

## Multilíngue (i18n)

| Linha | Função | Descrição |
|---:|---|---|
| 2670 | `_i18n_desescapar(v)` | Converte \n, \t e aspas escapadas de um texto do .lng. |
| 2681 | `_ler_lng(caminho)` | Lê um arquivo .lng e devolve o dicionário CHAVE → texto. |
| 2706 | `_nome_idioma(caminho)` | Lê o nome exibido do idioma (Idioma_nome) no cabeçalho de um .lng. |
| 2720 | `_codigo_idioma(arquivo)` | Extrai o código (PTBR, ENUS...) do nome do arquivo .lng. |
| 2725 | `_i18n_definir(arquivo)` | Ativa um idioma: monta a tabela de tradução a partir do .lng e dos textos embutidos. |
| 2754 | `_i18n_nucleo(s)` | Traduz um texto exato ou um modelo com variáveis ({1}, {2}). |
| 2774 | `_i18n_um(s)` | Traduz um texto preservando prefixos (emoji, espaços) e sufixos. |
| 2789 | `_t(s)` | Função principal de tradução; aceita textos com várias linhas e usa cache. |
| 2806 | `_i18n_livre(w)` | Indica se um widget está marcado para não ser traduzido (ex.: tabelas de dados). |
| 2827 | `_cb_get_i18n()` | Gancho em Combobox.get: devolve o valor original (em português) do item escolhido. |
| 2833 | `_cb_set_i18n(value)` | Gancho em Combobox.set: mostra o texto traduzido guardando o original. |
| 2841 | `_cb_valores_i18n(d)` | Traduz a lista de valores de um Combobox mantendo o mapa para os originais. |
| 2857 | `_options_i18n(cnf, kw)` | Gancho no _options: traduz text, values e afins antes de chegar ao Tk. |
| 2878 | `_cget_i18n(key)` | Gancho no cget: devolve o texto original quando o widget mostra a tradução. |
| 2888 | `_wm_title_i18n(string)` | Gancho no title() das janelas: traduz o título. |
| 2898 | `_tv_heading_i18n(column, option, **kw)` | Gancho em Treeview.heading: traduz títulos de colunas. |
| 2905 | `_tv_insert_i18n(parent, index, iid, **kw)` | Gancho em Treeview.insert: traduz o texto dos itens (exceto em tabelas de dados). |
| 2916 | `_tv_item_i18n(item, option, **kw)` | Gancho em Treeview.item: traduz o texto ao alterar um item. |
| 2927 | `_nb_reg(child, kw)` | Registra o texto original de uma aba de Notebook e o traduz. |
| 2936 | `_nb_add_i18n(child, **kw)` | Gancho em Notebook.add. |
| 2940 | `_nb_insert_i18n(pos, child, **kw)` | Gancho em Notebook.insert. |
| 2944 | `_nb_tab_i18n(tab_id, option, **kw)` | Gancho em Notebook.tab. |
| 2964 | `_retraduzir(w)` | Percorre a árvore de widgets e reaplica a tradução (troca de idioma sem reiniciar). |
| 2996 | `_idiomas_disponiveis(cfg)` | Lista os idiomas liberados no INI cujos arquivos existem. |
| 3006 | `_idioma_efetivo(cfg, prefs)` | Decide o idioma do usuário (preferência pessoal ou padrão da instalação). |
| 3017 | `_arquivo_por_idioma(caminho)` | Escolhe a versão do arquivo no idioma ativo (ex.: TabWon_ajuda_ENUS.txt). |

## Ícones PNG, Baixados e Últimas pesquisas

| Linha | Função | Descrição |
|---:|---|---|
| 3085 | `_norm_txt_ic(v)` | Normaliza o texto de um botão para procurar o ícone pelo texto (Fechar, Cancelar...). |
| 3091 | `_icone_espaco()` | Cria a imagem transparente de 1 px que iguala a altura de botões sem ícone. |
| 3103 | `_icone_fixo(w, nome)` | Força um ícone específico em um widget (ex.: tipos de gráfico). |
| 3110 | `_eh_simbolo_ic(tok)` | Diz se um trecho de texto é um símbolo/emoji (candidato a virar ícone PNG). |
| 3119 | `_modelos_icones_achados()` | Lista os modelos de ícones existentes na pasta icones (pelos *_claro.png). |
| 3127 | `_modelos_icones_disponiveis(cfg)` | Lista os modelos liberados no INI que existem na pasta. |
| 3135 | `_modelo_icones_efetivo(cfg, prefs)` | Decide o modelo de ícones do usuário (preferência, padrão da instalação ou Emoji). |
| 3146 | `_definir_modelo_icones(modelo)` | Ativa um modelo de ícones (vazio = emoji). |
| 3150 | `_folha_icones(modelo, escuro)` | Carrega (com cache) a folha PNG do modelo para o modo claro ou escuro. |
| 3163 | `_icone(nome, secao, modelo, escuro)` | Recorta e devolve um ícone de 24 px da folha (parte A, B ou C), com cache. |
| 3189 | `_icone_alerta(tipo)` | Devolve o ícone de 48 px de informação, aviso, erro ou pergunta. |
| 3211 | `_secao_cor(w, cor)` | Escolhe a parte da folha pela cor de fundo: A (neutro claro), B (escuro) ou C (colorido claro). |
| 3221 | `_secao_widget(w)` | Aplica _secao_cor à cor de fundo de um widget. |
| 3226 | `_icone_em_botao(btn, nome, texto)` | Transforma um botão em botão só com ícone (ou volta ao texto no modo Emoji). |
| 3248 | `_ic_aplicar_imagem(w)` | Coloca/retira a imagem automática de um widget, ajustando a largura em pixels. |
| 3286 | `_ic_cnf(d)` | Decide o ícone automático pelo texto (emoji no início/fim, seta sozinha, palavra como Fechar) ou espaçador. |
| 3343 | `_ic_menu(d)` | Troca o emoji dos itens de menu por ícone PNG. |
| 3357 | `_options_icones(cnf, kw)` | Gancho no _options que aplica a troca automática de emoji por ícone. |
| 3374 | `_bw_init_ic(*a, **k)` | Gancho na criação de widgets que aplica a imagem automática. |
| 3379 | `_configure_ic(cmd, cnf, kw)` | Gancho no configure que atualiza o ícone quando muda texto ou cor de fundo. |
| 3392 | `_cget_ic(key)` | Gancho no cget que devolve o texto original (com emoji) em vez do exibido. |
| 3412 | `_wm_title_ic(string)` | Gancho no title() que tira o emoji dos títulos das janelas quando há modelo de ícones. |
| 3422 | `_reaplicar_icones(raiz)` | Percorre as janelas e reaplica ícones (troca de modelo ou de modo de cor). |
| 3443 | `_vivo(w)` | Verifica se um widget ainda existe. |
| 3448 | `_arquivo_baixados()` | Caminho do JSON de arquivos baixados do usuário. |
| 3452 | `_ler_baixados()` | Lê a lista de arquivos salvos pelo TabWon. |
| 3460 | `_gravar_baixados(lista)` | Grava a lista de baixados (máximo 40). |
| 3469 | `_arquivo_recentes()` | Caminho do JSON de últimas pesquisas do usuário. |
| 3473 | `_ler_recentes()` | Lê as últimas pesquisas. |
| 3481 | `_gravar_recentes(lista)` | Grava as últimas pesquisas (máximo 10). |

## Paletas, tema e estilos ttk

| Linha | Função | Descrição |
|---:|---|---|
| 3490 | `_caminho_paleta(arquivo)` | Resolve o caminho de um arquivo de paleta de cores. |
| 3497 | `_ler_paleta(arquivo)` | Lê uma paleta (.ini de cores) com cache por data de modificação. |
| 3529 | `_sistema_escuro()` | Consulta o registro do Windows para saber se o sistema está em modo escuro. |
| 3541 | `_definir_tema(arquivo, modo)` | Ativa paleta e modo (claro, escuro, automático) no dicionário global de tema. |
| 3552 | `_retematizar(w)` | Recolore toda a árvore de widgets com o tema atual. |
| 3598 | `_cores_popdown()` | Cores de fundo, texto e seleção das listas suspensas no tema atual. |
| 3604 | `_recolorir_popdowns(root)` | Repinta as listas suspensas já abertas uma vez, para que acompanhem a troca entre claro e escuro. |
| 3622 | `_aplicar_estilos_ttk(root)` | Configura os estilos ttk (Treeview, Combobox, Notebook, Progressbar) com as cores do tema. |

## INI, consultas salvas e preferências do usuário

| Linha | Função | Descrição |
|---:|---|---|
| 3678 | `_ocultar_pasta(caminho)` | Marca uma pasta como oculta no Windows. |
| 3688 | `_ini_definir(texto, secao, chave, valor, comentario)` | Altera/insere uma chave numa seção do texto do INI, preservando comentários. |
| 3721 | `class _TravaConsultas` | Trava de arquivo para gravação simultânea do arquivo de consultas salvas. |
| 3722 | `_TravaConsultas.__init__(caminho, espera)` | Guarda o caminho da trava e o tempo máximo de espera. |
| 3725 | `_TravaConsultas.__enter__()` | Espera e cria o arquivo de trava (com PID e hora). |
| 3745 | `_TravaConsultas.__exit__(*a)` | Remove a trava. |
| 3755 | `_backup_consultas(forcar, manter)` | Copia o arquivo de consultas salvas para .backups_consultas (mantém as 40 últimas). |
| 3774 | `_ler_blocos_consultas()` | Lê o arquivo de consultas salvas e separa em blocos. |
| 3780 | `_anexar_consultas(texto)` | Acrescenta consultas ao arquivo com trava e backup. |
| 3790 | `_cor_entrada_consulta(entrada)` | Cor de uma consulta salva nas listas: a do identificador ou, se privada, fundo escuro com texto amarelo. |
| 3798 | `_colorir_lista_consultas(lb, entradas)` | Pinta as linhas de uma lista de consultas salvas com as cores dos identificadores e destaca as privadas. |
| 3816 | `_mesmo_usuario(a, b)` | Compara dois nomes de usuário do Windows sem diferenciar maiúsculas e minúsculas. |
| 3820 | `_meta_consulta(bloco)` | Lê o cabeçalho de uma consulta salva: nome (`identificacao:`), criador (`criador:`) e dono quando privada (`privado:`). |
| 3834 | `_corpo_consulta(bloco)` | Devolve o texto da consulta salva sem as linhas de cabeçalho (nome, criador e privacidade). |
| 3841 | `_cabecalho_consulta(nome, privado, criador, dono)` | Monta o cabeçalho de uma consulta nova: nome, criador e, se privada, o dono. |
| 3848 | `_remontar_consulta(bloco, nome, privado, dono, criador)` | Refaz o cabeçalho de uma consulta salva para renomear, publicar ou torná-la privada, mantendo o corpo. |
| 3861 | `_consulta_visivel(bloco, usuario)` | Diz se a consulta aparece para o usuário: as públicas para todos, as privadas só para o dono. |
| 3866 | `_nome_privado(nome)` | Troca o identificador do nome pelo identificador Particular. |
| 3870 | `_gravar_blocos_consultas(blocos)` | Regrava o arquivo de consultas salvas com trava e cópia de segurança. |
| 3880 | `_usuarios_conhecidos(incluir_eu)` | Lista os usuários que já usaram o TabWon na pasta (arquivos de `.usuarios`), com o nome de cada um. |
| 3901 | `_rotulo_usuario(us, nome)` | Texto de exibição de um usuário: "Nome (usuário)" ou só o usuário. |
| 3905 | `_contar_itens_privados_usuario(usuario)` | Conta as consultas e análises salvas privadas de um usuário. |
| 3915 | `_excluir_itens_privados_usuario(usuario)` | Apaga as consultas e análises salvas privadas de um usuário (usado em Excluir minhas configurações); públicos e cópias de outros ficam. |
| 4040 | `_pasta_downloads()` | Pasta Downloads do usuário (pelo Windows; se não houver, a pasta do usuário). |
| 4056 | `_formas_caminho(caminho)` | Formas normalizadas de um caminho (absoluto e real), para comparar unidades mapeadas e caminhos de rede. |
| 4064 | `_caminho_dentro(caminho, pasta)` | Diz se um caminho está dentro de uma pasta ou de uma subpasta dela. |
| 4071 | `_usuario_atual()` | Nome do usuário do Windows, limpo para nome de arquivo. |
| 4080 | `_arquivo_prefs()` | Caminho do INI de preferências do usuário. |
| 4083 | `_caminho_pasta_tabwin(valor)` | Converte o valor do INI no caminho da pasta do TabWin (vazio = pasta do TabWon; caminho relativo = a partir da pasta do TabWon). |
| 4090 | `_definir_pasta_tabwin(valor)` | Ativa a pasta do TabWin: troca `PASTA_TABWIN`, `PASTA_DADOS` e os caminhos das consultas salvas, das preferências, das cópias de segurança e do histórico SQL. |
| 4106 | `_contar_defs(pasta)` | Conta os arquivos DEF de uma pasta (-1 se não der para ler). |
| 4111 | `_pasta_gravavel(pasta)` | Testa se é possível gravar numa pasta (cria e apaga um arquivo de teste). |
| 4122 | `_gravar_pasta_tabwin_ini(valor)` | Grava a pasta do TabWin na seção [pastas] do TabWon_configs.ini. |
| 4133 | `_separador_valido(v)` | Valida o separador da marcação múltipla nas seleções (um caractere, sem letra, número, espaço ou #; padrão ;). |
| 4138 | `_ler_config_ini()` | Lê o TabWon_configs.ini (menu, consultas, organização, cores, idioma, ícones e pasta do TabWin), com padrões e migrações; na primeira execução, cria o arquivo com as configurações iniciais (o instalador não o grava). |
| 4353 | `_saudacao_por_horario(agora)` | Bom dia / Boa tarde / Boa noite. |
| 4361 | `_limpar_nome_usuario(nome)` | Limpa o nome digitado (uma linha, espaços simples, até 50 caracteres). |
| 4365 | `_ler_prefs_usuario()` | Lê as preferências do usuário (nome, paleta, modo, idioma, ícones, zoom...). |
| 4396 | `_gravar_prefs_usuario(prefs)` | Grava as preferências do usuário. |
| 4423 | `_excluir_prefs_usuario()` | Apaga o arquivo de preferências do usuário. |

## Dicas (tooltip) e diálogos

| Linha | Função | Descrição |
|---:|---|---|
| 4428 | `class Tooltip` | Dica flutuante exibida ao passar o mouse. |
| 4429 | `Tooltip.__init__(widget, texto, delay)` | Liga a dica a um widget. |
| 4437 | `Tooltip._enter(event)` | Agenda a exibição. |
| 4441 | `Tooltip._leave(event)` | Cancela/oculta. |
| 4443 | `Tooltip._cancel()` | Cancela o agendamento. |
| 4448 | `Tooltip._show()` | Cria a janelinha da dica posicionada perto do mouse, dentro da tela. |
| 4482 | `Tooltip._hide()` | Fecha a dica. |
| 4489 | `_adicionar_tooltip(widget, texto)` | Atalho para criar um Tooltip. |
| 4501 | `_janela_mae(parent)` | Descobre a janela que deve ser dona de um diálogo (a que tem foco/grab). |
| 4519 | `_dialogo(titulo, mensagem, botoes, icone, parent, padrao, cancelar, detalhe)` | Diálogo próprio do TabWon (substitui messagebox), com ícone PNG, botões e detalhe. |
| 4605 | `_mb_substituto(nome)` | Cria as versões de showinfo/askyesno etc. que usam _dialogo. |

## Datas e formatação de valores

| Linha | Função | Descrição |
|---:|---|---|
| 4650 | `parse_data_qualquer(txt)` | Converte texto em data aceitando vários formatos (dd/mm/aaaa, aaaa-mm-dd, aaaamm...). |
| 4673 | `formatar_br(valor)` | Formata número no padrão brasileiro (1.234,5). |
| 4683 | `_formatar_numero(num, casas, milhar)` | Formata número com casas decimais e separador de milhar. |
| 4696 | `_formatar_valor(valor, formato)` | Formata um valor conforme o formato da coluna (número, moeda, %, data, texto). |
| 4738 | `_texto_planilha(v)` | Tira de um texto os caracteres de controle que o Excel não aceita. |
| 4744 | `_gravar_txt_alinhado(df, destino)` | Grava um resultado em texto com as colunas alinhadas por espaços (números à direita, datas em dd/mm/aaaa). |
| 4774 | `_gravar_df_arquivo(df, destino)` | Grava um resultado em XLSX, CSV ou TXT (colunas alinhadas) sem caracteres de controle, num arquivo provisório trocado só no fim. |
| 4803 | `_openpyxl_format(fmt)` | Converte o formato de coluna do TabWon em formato numérico do Excel. |
| 4828 | `_descricao_formato_legivel(fmt)` | Descreve um formato em texto (ex.: 'Moeda, 2 casas'). |
| 4849 | `carregar_imagem_com_fundo(img_path, max_h, bg_hex)` | Carrega uma imagem (logo) redimensionada e mesclada com a cor de fundo. |
| 4872 | `_ler_index_ini(caminho)` | Lê o índice do cache Parquet (TabWon_Parquet.ini) e devolve um dicionário por DBC. |

## Cache, DBC e CNV

| Linha | Função | Descrição |
|---:|---|---|
| 4890 | `_carregar_index()` | Lê o índice do cache de DBC (TabWon_Parquet.ini; o _index.json antigo é lido e migrado). |
| 4902 | `_texto_index_ini(index)` | Monta o texto do TabWon_Parquet.ini: por DBC, nome, data/hora e tamanho, hash, data/hora da conversão e o Parquet. |
| 4927 | `_salvar_index(index)` | Grava o TabWon_Parquet.ini de forma atômica e apaga o _index.json antigo. |
| 4947 | `_index_por_caminho(index)` | Índice do cache com os caminhos normalizados, para comparar sem diferença de maiúsculas e barras. |
| 4954 | `_registrar_varios_no_index(itens)` | Registra vários DBC no índice do cache numa única gravação, com trava. |
| 4968 | `_remover_do_index(dbcs)` | Retira do TabWon_Parquet.ini os DBC que não existem mais e apaga os Parquet que nenhum outro DBC usa. |
| 4989 | `_hash_rapido(caminho, chunk)` | Hash MD5 rápido (primeiro e último 1 MB) para identificar se um DBC mudou. |
| 5000 | `_limpar_orfaos()` | Apaga arquivos de cache que não estão mais no índice. |
| 5042 | `_codificacao_texto(caminho)` | Descobre a codificação de um DEF ou CNV: UTF-8 (com ou sem BOM) ou latin-1. |
| 5057 | `_limite_desc_cnv(cab)` | Tamanho máximo da descrição no CNV: 100 no formato novo (cabeçalho com N) e 50 no formato clássico. |
| 5062 | `_sequenciais_faltando(seqs, limite=16)` | Lista os primeiros sequenciais que faltam e conta o total, sem montar a faixa inteira (evita travar com números enormes). |
| 5073 | `_texto_uma_linha(v)` | Troca quebras de linha e tabulações por espaço, para que um texto colado não quebre a linha do CNV. |
| 5077 | `_coluna_codigos_cnv(linhas, largo)` | Coluna onde começam os códigos nas linhas do CNV (60 no formato clássico; detectada no formato novo). |
| 5090 | `_resolver_caminho(caminho, pasta_def)` | Encontra um arquivo citado no DEF (caminho absoluto, relativo ou só o nome). |
| 5106 | `_pasta_ci(pasta)` | Acha uma pasta sem diferenciar maiúsculas e minúsculas (útil em servidores de rede). |
| 5123 | `_arquivos_na_pasta(pasta, mascara)` | Lista os arquivos de uma pasta que batem com a máscara (* e ?), sem diferenciar maiúsculas e minúsculas. |
| 5141 | `_listar_arquivos_def(spec, pasta_def)` | Resolve a linha A do DEF: usa a pasta escrita no DEF e, só se ela não existir, procura na pasta do DEF e na pasta do TabWin. Não repete arquivos vistos por caminhos diferentes. |
| 5166 | `_dividir_spec(spec)` | Separa 'arquivo.cnv,posição' em caminho e posição. |
| 5171 | `_cnv_existe(spec)` | Verifica se o CNV de uma especificação existe. |
| 5179 | `_ler_dbf_estrutura(caminho)` | Lê uma tabela DBF inteira: cabeçalho, campos (nome, tipo, posição, tamanho), página de código e registros. |
| 5206 | `_ler_cabecalho_dbf(caminho)` | Lê só o cabeçalho de um DBF ou DBC (o do DBC não é compactado): campos, tipos, tamanhos, registros, data e codificação. |
| 5230 | `_tipo_sql_dbf(campo, dialeto)` | Converte o tipo de um campo DBF (C, N, D, L, M etc.) no tipo SQL do dialeto escolhido. |
| 5272 | `_ident_sql(nome, dialeto)` | Põe um identificador entre aspas, colchetes ou crases, conforme o dialeto SQL. |
| 5278 | `_sql_create_table(campos, tabela, dialeto, origem)` | Gera o CREATE TABLE de um DBF no formato escolhido (Ver estrutura DBF). |
| 5296 | `_pasta_de_rede(p)` | Diz se uma pasta é da rede (caminho UNC ou unidade mapeada), para a regra das Análises cruzadas. |
| 5309 | `_ler_dbf_dataframe(caminho)` | Lê os registros de um DBF num DataFrame (texto aparado, números, datas e lógicos), ignorando os excluídos. |
| 5353 | `_sql_analise(tabelas, ligacoes, opcoes)` | Monta o SQL das Análises cruzadas a partir das tabelas, ligações (tipos de junção) e campos marcados, com filtro, contagem (com condição de quantidade no HAVING), DISTINCT e limite. |
| 5426 | `_cond_literal(classe, valor)` | Converte o valor digitado numa condição em literal SQL: número (vírgula ou ponto), data dd/mm/aaaa ou texto entre aspas. |
| 5446 | `_cond_sql(ref, classe, op, v1, v2)` | Monta a expressão SQL de uma condição (igual, diferente, maior, entre, contém, começa, termina, na lista, vazio…). |
| 5471 | `_cond_juntar(atual, nova, conector)` | Junta uma condição às anteriores com AND ou OR, pondo parênteses quando misturam os dois. |
| 5481 | `_cond_ref(c)` | Referência SQL do campo de uma condição ("TABELA"."CAMPO") ou COUNT(*) para a quantidade. |
| 5486 | `_cond_expr(c)` | Expressão SQL de uma condição estruturada ou o texto de uma condição escrita à mão. |
| 5491 | `_condicoes_para_sql(conds)` | Transforma a lista de condições das Análises cruzadas no filtro (WHERE) e na condição de quantidade (HAVING). |
| 5510 | `_sql_nome(ident)` | Tira as aspas de um identificador SQL. |
| 5516 | `_sql_mascarar(texto)` | Esconde o que está entre aspas e entre parênteses, para achar palavras-chave do SQL só no nível de fora. |
| 5534 | `_sql_dividir(texto, padrao)` | Divide um trecho de SQL pelo padrão, sem cortar textos entre aspas nem parênteses. |
| 5543 | `_sql_dividir_logico(texto, so_and)` | Divide condições por AND/OR no nível de fora, mantendo o AND do BETWEEN. |
| 5556 | `_sql_tirar_parenteses(texto)` | Tira os parênteses que envolvem todo o trecho. |
| 5565 | `_sql_literal_valor(lit)` | Converte um literal SQL no valor como o usuário digita (data dd/mm/aaaa, número com vírgula, texto). |
| 5573 | `_sql_cond_simples(texto, tipos, qtd)` | Reconhece uma condição simples nos formatos que as Análises cruzadas geram e devolve a condição estruturada. |
| 5641 | `_sql_condicoes(texto, tipos, qtd)` | Converte um filtro SQL numa lista de condições com E/OU, quando a ordem de avaliação é a mesma; senão devolve None. |
| 5664 | `_condicoes_salvas(a, tipos)` | Lê as condições de uma análise salva; nas antigas, converte o filtro em SQL em condições ou o guarda como SQL escrito à mão. |
| 5681 | `_sql_para_desenho(sql, tipos)` | Lê um SELECT editado à mão e devolve tabelas, ligações (tipo de junção), campos marcados, contagem, sem repetidos, condições, limite e o que ficou de fora. |
| 5764 | `_ler_dbf_tabela(caminho)` | Devolve os nomes dos campos e os registros de uma tabela DBF. |
| 5769 | `_nova_estrutura_dbf(campos)` | Monta o cabeçalho de uma DBF nova com campos de texto (usado ao salvar um CNV como DBF). |
| 5786 | `_campos_dbf_edicao(estrutura, chave=None, desc=None)` | Escolhe o campo do código e o da descrição de uma DBF (os do DEF, ou o primeiro campo e o de descrição mais provável). |
| 5799 | `_ler_dbf_para_edicao(caminho, chave=None, desc=None)` | Abre uma tabela DBF no editor de CNV: cada registro vira uma linha com código e descrição. |
| 5811 | `_gravar_dbf_estrutura(caminho, estrutura, regs)` | Grava os registros numa DBF mantendo o cabeçalho e os campos originais (só a data e a contagem mudam). |
| 5830 | `_campos_do_dbc(caminho)` | Lê os nomes e tamanhos dos campos de um DBC sem descompactar os dados. |
| 5850 | `_expandir_codigo(p, n_chars, curto)` | Expande códigos e faixas do CNV (ex.: 01-05, A00-A09). |
| 5874 | `ler_cnv(spec)` | Lê e interpreta um CNV (ou DBF de-para) com cache: categorias, códigos, subtotais. Aceita o formato clássico e o novo do TabWin (cabeçalho com N, descrições de até 100 caracteres, UTF-8). Linhas com o mesmo número formam uma categoria com a descrição da última linha. Em tabela DBF, cada categoria vira "código - descrição" e o início do campo é comparado com o código. |
| 6005 | `parse_cnv(caminho_cnv)` | Atalho para ler_cnv devolvendo o mapa código → descrição. |
| 6011 | `_cnv_itens(spec)` | Lista as descrições do CNV na ordem do arquivo. |
| 6017 | `_cnv_rotulos_dos_codigos(spec, codigos)` | Descrições do CNV correspondentes a uma lista de códigos. |
| 6030 | `_normalizar_codigos(serie, n_chars, pos)` | Ajusta códigos de uma coluna ao tamanho do CNV (zeros à esquerda, recorte). |
| 6043 | `aplicar_cnv(serie, caminho_cnv, pos)` | Troca os códigos de uma coluna pelas descrições do CNV (rápido, vetorizado). Nas faixas, códigos mais curtos são completados com espaços, como no TabWin. |
| 6094 | `_rotulos_validos_cnv(cnv)` | Conjunto das descrições válidas de um CNV. |
| 6105 | `_tratar_nao_classificados(serie, item, modo)` | Aplica a regra de não classificados (ignorar, incluir ou discriminar). |
| 6123 | `_resolver_descricoes_cnv(descs, spec)` | Converte descrições escolhidas em filtros nos códigos correspondentes. |
| 6175 | `_largura_cnv_item(item)` | Quantos caracteres o CNV de um item do DEF lê (largura da chave nos CNV com DBF); nenhum para CNV de faixas. |
| 6182 | `_campos_continuacao(item, campos)` | Lista os campos seguintes do registro que a leitura alcança quando posição + largura do CNV passam do tamanho do campo, como o TabWin faz. |
| 6199 | `_texto_bruto_campo(s, campo)` | Refaz o texto de largura fixa de um campo como está no registro: números à direita, texto à esquerda, datas aaaammdd e lógicos T/F. |
| 6217 | `_compor_bruto(df, campos)` | Junta o texto de largura fixa de campos vizinhos, montando o trecho do registro que o TabWin lê. |
| 6227 | `_campos_dos_dbcs(dbcs)` | Lê os campos (ordem, tipo e tamanho) do cabeçalho do primeiro DBC disponível. |
| 6235 | `_chave_continuacao(item)` | Chave (campo, posição, CNV) usada para reaproveitar a leitura de um item que avança sobre outros campos. |
| 6239 | `_mapa_continuacoes(itens, dbcs)` | Descobre os itens (linha, coluna e seleções) que precisam ler o registro além do próprio campo, ou campo numérico a partir de posição maior que 1. |
| 6259 | `_colunas_continuacoes(mapa)` | Campos extras que precisam ser lidos do DBC ou do Parquet para essas leituras. |
| 6263 | `_item_efetivo(item, mapa)` | Devolve o item apontando para a coluna montada com o trecho do registro, quando for o caso. |
| 6269 | `_montar_continuacoes(df, mapa)` | Acrescenta à tabela lida as colunas com o trecho do registro (sem alterar o cache). |
| 6275 | `_converter_serie(serie, item)` | Aplica CNV ou recorte a uma coluna conforme o item do DEF. |
| 6282 | `_somar_sem_subtotais(df, subtotais)` | Soma uma coluna ignorando as linhas de subtotal. |
| 6294 | `_aplicar_subtotais(pivot, cnv)` | Insere as linhas de subtotal definidas no CNV. |

## Análise e edição de DEF/CNV

| Linha | Função | Descrição |
|---:|---|---|
| 6317 | `_arquivos_da_linha_a(padrao, pasta_def)` | Expande o padrão da linha A do DEF (com * e ?) na lista de DBCs (usa `_listar_arquivos_def`). |
| 6321 | `_validar_cnv_arquivo(caminho)` | Confere se um CNV pode ser lido e aponta o primeiro problema. |
| 6349 | `_analisar_def(texto, pasta_def)` | Analisa um DEF: arquivos, campos, CNVs, linhas repetidas; devolve problemas e sugestões. |
| 6461 | `_aplicar_unificacoes_def(texto, sugestoes)` | Une linhas L/C/S repetidas em uma linha X (sugestão do Analisar DEF). |
| 6478 | `_ler_cnv_para_edicao(caminho)` | Lê um CNV em estrutura editável (cabeçalho, formato, codificação e linhas) para o editor de CNV. |
| 6550 | `_montar_texto_cnv(cab, linhas, ncat)` | Monta o texto do CNV a partir do cabeçalho e das linhas editadas, no mesmo formato do original (clássico ou novo). |
| 6583 | `_validar_linhas_cnv(cab, linhas)` | Valida as linhas do CNV (códigos repetidos, tamanhos, sequenciais). |
| 6631 | `_aplicar_correcoes_def(texto, correcoes)` | Aplica no texto do DEF as correções aceitas na análise. |
| 6654 | `_problemas_linhas_cnv(cab, linhas)` | Lista os problemas de cada linha do CNV para destacar no editor. |
| 6717 | `_reunir_rotulos(pecas, rotulos)` | Reconstrói descrições que contêm vírgula quando vêm partidas em pedaços. |

## Consultor SQL e conversão log ⟺ SQL ⟺ DEF

| Linha | Função | Descrição |
|---:|---|---|
| 6753 | `_sql_sem_textos(sql, manter_identificadores)` | Retira strings e comentários do SQL para analisá-lo com segurança. |
| 6777 | `_validar_sql_leitura(sql)` | Garante que o SQL é só leitura (um único SELECT/WITH). |
| 6797 | `_sql_sintaxe_ok(sql)` | Confere só a sintaxe do SQL (sem ler as tabelas); falso quando o SQL tem erro de escrita. |
| 6810 | `_sql_sem_ponto_virgula(sql)` | Tira o ponto e vírgula final do SQL. |
| 6816 | `_nome_tabela_dbc(caminho, existentes)` | Cria um nome de tabela SQL válido e único a partir do nome do DBC. |
| 6826 | `_sql_ident(nome)` | Põe um identificador entre aspas duplas. |
| 6830 | `_sql_texto(v)` | Põe um texto entre aspas simples, escapando. |
| 6834 | `_sql_tabelas_usadas(sql, tabelas)` | Descobre quais tabelas (DBCs) o SQL usa. |
| 6843 | `_sql_tipo_duck(nome)` | Converte um nome de tipo em tipo do DuckDB. |
| 6848 | `_udf_cnv(valores, specs, posicoes)` | Função SQL que troca códigos por descrições de um CNV. |
| 6864 | `_udf_cnv_ordem(rotulos, specs)` | Função SQL que devolve a posição da descrição no CNV (ordem do CNV). |
| 6876 | `_sql_preparar_conexao(tabelas, cancelado, ao_converter)` | Abre o DuckDB, converte os DBCs para cache e registra tabelas e funções CNV. |
| 6905 | `_sql_valor(v, numerico)` | Formata um valor para o SQL (número ou texto). |
| 6915 | `_sql_lista_valores(valor)` | Separa uma lista de valores digitada. |
| 6920 | `_sql_coluna_expr(col)` | Monta a expressão SQL de uma coluna (campo, CNV, agregação, apelido). |
| 6933 | `_sql_coluna_valor(col)` | Expressão do valor de uma coluna (com ou sem CNV). |
| 6942 | `_sql_condicao(c, tipos)` | Monta uma condição WHERE (=, entre, contém, lista, faixa...). |
| 6973 | `_sql_de_modelo(modelo)` | Gera o SQL completo a partir dos passos do Consultor (arquivos, colunas, condições, ordem). |
| 7021 | `_ler_def_itens(caminho)` | Lê um DEF e devolve linhas, colunas, incrementos, seleções e DBCs. |
| 7059 | `_resolver_def_do_log(def_valor)` | Acha o DEF citado num log (caminho original ou pasta do TabWin). |
| 7066 | `_modelo_de_log(texto)` | Converte um log/consulta salva em passos do Consultor SQL. |
| 7133 | `_titulo_def_seguro(t)` | Limpa um título para usar em DEF. |
| 7138 | `_numero_br(v)` | Número em texto brasileiro, sem casas desnecessárias. |
| 7146 | `_faixas_para_condicao(c, dec)` | Converte faixas numéricas em condições para DEF/CNV. |
| 7171 | `_texto_cnv_faixas(titulo, cats)` | Gera o texto de um CNV de faixas. |
| 7179 | `_plano_def_de_modelo(modelo)` | Planeja um DEF (linhas e CNVs) a partir do que foi montado no Consultor. |
| 7256 | `_texto_def_do_plano(plano, caminhos_cnv)` | Gera o texto do DEF a partir do plano, substituindo os caminhos dos CNVs. |
| 7265 | `_log_de_modelo(modelo, def_path, selecoes_plano)` | Gera o log TabWon equivalente ao modelo do Consultor ('Virar consulta salva'). |
| 7318 | `_ler_sql_salvos()` | Lê o histórico de SQL. |
| 7334 | `_gravar_sql_salvos(itens)` | Grava o histórico de SQL. |
| 7351 | `_ler_analises()` | Lê as análises salvas das Análises cruzadas (`TabWon_analises.json`). |
| 7359 | `_gravar_analises(itens)` | Grava as análises salvas das Análises cruzadas com trava e troca atômica do arquivo. |
| 7373 | `_analise_visivel(a, usuario)` | Diz se uma análise salva aparece para o usuário (públicas para todos, privadas só para o dono). |
| 7377 | `_alterar_analises(funcao)` | Lê, altera e grava as análises salvas numa única operação travada. |
| 7385 | `_texto_consulta_sql(sql, tabelas, modelo)` | Monta o texto de uma consulta salva do tipo SQL (Q ▶). |
| 7393 | `_ler_consulta_sql(texto)` | Lê uma consulta salva do tipo SQL (SQL, tabelas e modelo). |

## Nomes de consultas salvas

| Linha | Função | Descrição |
|---:|---|---|
| 7412 | `_pedir_nome(pai, titulo, rotulo, inicial)` | Pequena janela para digitar um nome. |
| 7437 | `_aplicar_cfg_org(cfg)` | Aplica as opções globais lidas do INI: identificadores, quantidade de últimas pesquisas e se é permitido salvar como privado. |
| 7448 | `_montar_nome_consulta(ident, nome)` | Junta identificador e nome ('Equipe A - Nome'). |
| 7455 | `_separar_nome_consulta(completo)` | Separa identificador e nome de uma consulta salva. |
| 7463 | `_campos_nome_consulta(pai, inicial, fonte)` | Campos de identificador + nome usados nas janelas de salvar/renomear. |
| 7530 | `_pedir_nome_consulta(pai, titulo, inicial)` | Janela para escolher identificador e nome de uma consulta. |
| 7555 | `_nome_livre(nome, ocupados)` | Devolve o nome ou uma variação com (2), (3)… que não esteja em uso. |
| 7566 | `_compartilhar_consulta(bloco, usuarios)` | Cria uma cópia privada da consulta para cada usuário escolhido. |
| 7582 | `_escolher_usuarios(pai, titulo, texto, usuarios, multiplos)` | Janela para escolher um ou mais usuários conhecidos. |
| 7614 | `_escolher_identificador(pai, titulo, texto, idents)` | Janela para escolher o identificador ao publicar itens. |

## Distribuições e cálculos estatísticos

| Linha | Função | Descrição |
|---:|---|---|
| 7637 | `_betacf(a, b, x)` | Fração contínua da função beta incompleta (cálculo estatístico interno). |
| 7660 | `_betainc(a, b, x)` | Função beta incompleta regularizada. |
| 7669 | `_gammainc_q(a, x)` | Função gama incompleta superior regularizada. |
| 7690 | `_t_p_bicaudal(t, gl)` | Valor-p bicaudal da distribuição t. |
| 7695 | `_t_cdf(t, gl)` | Distribuição acumulada t. |
| 7700 | `_t_ppf(p, gl)` | Quantil da distribuição t (para intervalos de confiança). |
| 7711 | `_f_sf(f, d1, d2)` | Cauda superior da distribuição F (valor-p da regressão). |
| 7716 | `_chi2_sf(x, k)` | Cauda superior do qui-quadrado. |
| 7720 | `_beta_ppf(p, a, b)` | Quantil da distribuição beta (intervalo de credibilidade bayesiano). |
| 7730 | `_fmt_p(p)` | Formata um valor-p. |
| 7736 | `_fmt_n(v, casas)` | Formata um número para os relatórios estatísticos. |
| 7795 | `_calc_num(df, c)` | Converte uma coluna em número (texto inválido vira vazio). |
| 7799 | `_calcular_coluna(chave, df_sem, cols, params)` | Calcula as Funções (sequência, acumular, normalizar, indicador, ranking, variação...). |
| 7857 | `_total_calculo(formula, cols, tot, df_sem, destino)` | Calcula o TOTAL de uma coluna criada por função (soma, recálculo do indicador etc.). |
| 7946 | `_matriz_num(df, cols)` | Matriz numérica das colunas escolhidas. |
| 7952 | `_estat_linhas(tipo, M, params)` | Calcula as estatísticas por linha (médias, mediana, moda, quartis, desvio, IC...). |
| 8046 | `_priori_beta(a, b, modo)` | Define a priori beta da análise bayesiana. |
| 8061 | `_validar_estat(tipo, n_cols, params)` | Verifica se a estatística escolhida tem colunas e parâmetros suficientes. |
| 8088 | `_relatorio_correlacao(df, cols, metodo)` | Relatório de correlação de Pearson ou Spearman. |
| 8118 | `_regressao(df, cols)` | Regressão linear (mínimos quadrados) entre colunas. |
| 8143 | `_relatorio_regressao(df, cols)` | Relatório da regressão (coeficientes, R², valor-p). |
| 8168 | `_relatorio_teste(df, cols, params)` | Relatório dos testes t (pareado, Welch, uma amostra) e qui-quadrado. |
| 8239 | `_relatorio_bayes(df, cols, params, alfa, beta, saidas)` | Relatório da análise bayesiana de taxas. |

## Auxiliares de gráficos e superlog

| Linha | Função | Descrição |
|---:|---|---|
| 8265 | `_abreviar(s, n)` | Encurta um texto com reticências. |
| 8270 | `_rotular_x(ax, labels, limite, max_rotulos)` | Coloca rótulos no eixo X evitando excesso. |
| 8278 | `_rotular_y(ax, labels, limite, max_rotulos)` | Coloca rótulos no eixo Y evitando excesso. |
| 8286 | `_folga_rotulos(a)` | Abre espaço para rótulos e valores dentro do gráfico. |
| 8321 | `_estilizar_eixos(fig)` | Aplica o estilo padrão de eixos aos gráficos. |
| 8333 | `_legenda_topo(fig, ax, titulo, mostrar)` | Posiciona a legenda no topo do gráfico. |
| 8362 | `_unir_atos(*listas)` | Junta listas de ajustes (superlog) sem duplicar o trecho comum. |

## Cache Parquet, compressão DCL e conversor DBF ⟺ DBC

| Linha | Função | Descrição |
|---:|---|---|
| 8390 | `class _TravaArquivo` | Trava genérica de arquivo (cache de DBC) com tempo de vencimento. |
| 8391 | `_TravaArquivo.__init__(caminho, espera, vencida)` | Guarda caminho, espera e vencimento. |
| 8395 | `_TravaArquivo.tentar()` | Tenta criar a trava; remove travas vencidas. |
| 8413 | `_TravaArquivo.liberar()` | Remove a trava. |
| 8419 | `_TravaArquivo.__enter__()` | Espera até conseguir a trava. |
| 8427 | `_TravaArquivo.__exit__(*a)` | Libera a trava. |
| 8436 | `_info_cache(dbc_path)` | Dados que identificam um DBC no cache (nome do Parquet, data, tamanho e hash). Na mesma sessão, reaproveita o hash enquanto a data/hora e o tamanho do DBC não mudam. |
| 8459 | `_cache_valido(dbc_path)` | Devolve o Parquet em cache do DBC que este usuário consegue ler: primeiro o da pasta TabWon_parquet, depois o cache local; `None` se não houver. Lembra na sessão os Parquet já abertos com sucesso. |
| 8452 | `_legivel(caminho)` | Diz se o arquivo pode ser aberto para leitura pelo usuário atual (detecta "Acesso negado"). |
| 8474 | `_criar_pasta_lote()` | Cria a pasta temporária de conversão herdando as permissões da pasta do cache (na rede ou, se não der, no cache local). |
| 8486 | `_guardar_local(parquet_gerado, info)` | Guarda o Parquet convertido no cache local do usuário, quando o cache da rede não pode ser usado. |
| 8499 | `_registrar_no_index(dbc_path, info)` | Registra um DBC convertido no índice do cache. |
| 8511 | `_guardar_no_cache(dbc_path, parquet_gerado, info)` | Move o Parquet convertido para o cache da rede e registra no índice; se a rede recusar a gravação ou a leitura, guarda no cache local. |
| 8538 | `_colunas_existentes(parquet_path, colunas)` | Filtra as colunas pedidas que existem no Parquet, guardando o esquema na sessão para não reabrir o arquivo. |
| 8555 | `_ler_parquet(caminho, colunas)` | Lê só as colunas necessárias de um Parquet. |
| 8561 | `_rodar_conversor(args, cancelado, timeout)` | Executa o TabWonDBC.exe com tempo limite e cancelamento. |
| 8579 | `_converter_lotes(dbcs, infos, cancelado)` | Converte vários DBCs para Parquet em paralelo (lotes por núcleo). |
| 8616 | `_garantir_no_index(validos)` | Registra no TabWon_Parquet.ini os DBC que já têm um Parquet válido mas ainda não estão no índice (por exemplo, Parquet de versões anteriores). |
| 8633 | `_converter_para_cache(dbcs, cancelado, ao_iniciar)` | Garante que os DBCs estejam no cache, convertendo os que faltam. |
| 8675 | `_ler_dbc_com_cache(dbc_path, colunas)` | Lê um DBC (via cache Parquet; sem cache, usa leitura direta). |
| 8710 | `_dcl_comprimentos(rep)` | Expande a tabela de comprimentos do algoritmo PKWARE DCL (compressão DBC). |
| 8717 | `_dcl_codigos(rep)` | Gera os códigos Huffman do DCL. |
| 8734 | `class _LeitorBits` | Lê bits de um buffer (descompressão DCL). |
| 8737 | `_LeitorBits.__init__(dados, pos)` | Inicia o leitor. |
| 8740 | `_LeitorBits.bits(k)` | Lê k bits. |
| 8747 | `_LeitorBits.decod(tabela)` | Decodifica um símbolo Huffman. |
| 8756 | `_dcl_explodir(dados, inicio, ao_progresso)` | Descompacta dados DCL (DBC → DBF em Python). |
| 8782 | `class _EscritorBits` | Escreve bits num buffer (compressão DCL). |
| 8785 | `_EscritorBits.__init__()` | Inicia o escritor. |
| 8788 | `_EscritorBits.put(v, k)` | Escreve k bits. |
| 8793 | `_EscritorBits.huff(code, L)` | Escreve um código Huffman. |
| 8799 | `_EscritorBits.fim()` | Fecha o buffer. |
| 8804 | `_dcl_tabelas_codificacao()` | Tabelas de codificação do DCL. |
| 8822 | `_dcl_implodir(dados, ao_progresso)` | Compacta dados com DCL (DBF → DBC em Python). |
| 8871 | `_cabecalho_dbase(caminho)` | Lê o cabeçalho de um DBF (registros, tamanho do cabeçalho e do registro). |
| 8880 | `_versao_arquivo_exe(caminho)` | Lê a versão de um .exe no Windows. |
| 8908 | `_info_conversor()` | Descobre o TabWonDBC.exe, sua versão e recursos. |
| 8930 | `_descricao_conversor()` | Texto 'Motor: TabWonDBC x.y' exibido no conversor. |
| 8940 | `_conversor_tem_dbf()` | Diz se o conversor sabe converter DBF ⟺ DBC. |
| 8945 | `_conversor_tem_teste()` | Diz se o conversor sabe testar CRC. |
| 8950 | `_conferir_parquet(dbc_path, registros)` | Confere o Parquet de um DBC: se existe, se é da versão atual do DBC (nome com data, tamanho e hash) e se tem o mesmo número de registros. |
| 8973 | `_descartar_parquet(dbc_path)` | Apaga o Parquet atual de um DBC e esquece as conferências guardadas na sessão, para que seja gerado de novo. |
| 8984 | `_testar_dbc(caminho, cancelado, ao_progresso)` | Testa a integridade de um DBC (CRC e tamanho). |
| 9034 | `_converter_dbf_dbc_python(origem, destino, para, ao_progresso)` | Conversão DBF ⟺ DBC em Python puro (alternativa lenta). |
| 9062 | `_acertar_caixa_nome(caminho)` | Garante que o arquivo gravado tenha exatamente as maiúsculas e minúsculas pedidas no nome (ex.: .dbc ou .DBC). |
| 9076 | `_converter_dbf_dbc(origem, destino, para, cancelado, ao_progresso)` | Converte DBF ⟺ DBC usando o TabWonDBC.exe (ou Python). |
| 9115 | `_dividir_caminho_a(c)` | Separa pasta e padrão de nome da linha A do DEF. |
| 9122 | `_regras_pastas_defs()` | Lê as pastas e padrões de nome de todos os DEFs da pasta do TabWin (para o conversor). |
| 9156 | `_caminho_local(pasta)` | Normaliza o caminho de uma pasta. |
| 9161 | `_prefixos_para(regras, ext)` | Prefixos de nome esperados para uma extensão numa pasta. |
| 9166 | `_nome_valido(stem)` | Verifica se o nome do arquivo tem só caracteres aceitos. |
| 9171 | `_nome_conforme(stem, prefixos)` | Verifica se o nome segue o padrão da pasta (arquivos em laranja no conversor). |
| 9179 | `_tam_legivel(n)` | Tamanho de arquivo legível (KB, MB, GB). |

## Tipos de coluna, datas e calendário

| Linha | Função | Descrição |
|---:|---|---|
| 9191 | `_letra_coluna(n)` | Letra de coluna estilo Excel (A, B, ..., AA). |
| 9199 | `_tipo_coluna_serie(serie)` | Detecta se uma coluna é número, data ou texto. |
| 9222 | `_inferir_tipos_df(df)` | Detecta os tipos de todas as colunas. |
| 9226 | `_serie_para_data(s)` | Converte uma coluna em datas. |
| 9234 | `_converter_valor_num(v)` | Converte texto (formato brasileiro ou não) em número. |
| 9246 | `_validar_valores_para_tipo(valores, tipo)` | Confere se os valores servem para o tipo escolhido. |
| 9262 | `_aplicar_shift_data(d, qtd, unidade)` | Soma dias, meses ou anos a uma data. |
| 9278 | `_formatar_hhmmss(segundos)` | Segundos em hh:mm:ss. |
| 9283 | `_hex_para_rgb(hex_cor)` | Cor #rrggbb em tupla RGB. |
| 9288 | `abrir_calendario(parent, entry, formato)` | Calendário para escolher uma data num campo. |

## Painéis reutilizáveis

| Linha | Função | Descrição |
|---:|---|---|
| 9333 | `class FormatadorFrame` | Painel reutilizável para escolher formato de coluna (número, moeda, %, data, texto, autoincremento). |
| 9334 | `FormatadorFrame.__init__(master, fmt_inicial, titulo, tipos_permitidos, permitir_porcento, permitir_modo, modo_inicial, travar_porcentagem, travar_data)` | Monta os controles conforme os tipos permitidos. |
| 9414 | `FormatadorFrame._validar_numero_digitado(proposto)` | Aceita só números no campo de casas/valor. |
| 9418 | `FormatadorFrame._carregar(fmt)` | Preenche os controles com um formato existente. |
| 9438 | `FormatadorFrame._limpar_widgets_l1()` | Esconde os controles da primeira linha. |
| 9443 | `FormatadorFrame._atualizar_habilitacao_autoinc()` | Habilita/desabilita as opções de autoincremento. |
| 9454 | `FormatadorFrame._atualizar()` | Mostra os controles adequados ao tipo escolhido. |
| 9504 | `FormatadorFrame.get_formato()` | Devolve o formato escolhido como dicionário (e valida). |
| 9548 | `class ProgressPanel` | Tela de progresso da tabulação. |
| 9559 | `ProgressPanel.__init__(parent_frame, root, on_cancelar)` | Cobre a tela com logo, barra animada, frases, tempo e Cancelar. |
| 9601 | `ProgressPanel.atualizar_tempo()` | Atualiza o tempo decorrido a cada segundo. |
| 9607 | `ProgressPanel.atualizar_frase()` | Troca a frase de status periodicamente. |
| 9616 | `ProgressPanel.cancelar_imediato()` | Cancela o processamento. |
| 9622 | `ProgressPanel.close()` | Fecha a tela de progresso. |

## Leitura de log, superlog e treemap

| Linha | Função | Descrição |
|---:|---|---|
| 9629 | `_round_rect(canvas, x1, y1, x2, y2, r, **kwargs)` | Desenha retângulo arredondado num Canvas. |
| 9638 | `_parse_log_tabwin(texto, nomes_selecoes)` | Lê um log (TabWon ou TabWin): DEF, opções, seleções, arquivos e ajustes. |
| 9715 | `_parse_kv(valor)` | Lê os parâmetros chave=valor de um ato do superlog. |
| 9729 | `_parse_ato(linha)` | Separa um ato do superlog em nome e parâmetros. |
| 9831 | `_treemap_retangulos(valores, x, y, w, h)` | Calcula os retângulos do treemap (algoritmo squarified). |

## TabWonApp — inicialização, desfazer e superlog

| Linha | Função | Descrição |
|---:|---|---|
| 9872 | `class TabWonApp` | Classe principal: monta a janela, guarda o estado da consulta e implementa todas as telas. |
| 9873 | `TabWonApp.__init__(root)` | Lê INI e preferências, ativa tema, idioma e ícones, cria a interface, atalhos e estado inicial. |
| 10009 | `TabWonApp._atualizar_visual_dbcs()` | Mostra no título de Arquivos quando a escolha de DBCs está travada pelo log. |
| 10025 | `TabWonApp._travar_listbox_dbcs(lb)` | Bloqueia cliques na lista de DBCs quando a quantidade é exigida pelo log. |
| 10036 | `TabWonApp._dbcs_todos()` | Seleciona todos os DBCs. |
| 10042 | `TabWonApp._dbcs_limpar()` | Desmarca todos os DBCs. |
| 10048 | `TabWonApp._qtd_dbcs_tabulados()` | Quantos arquivos o log atual usou. |
| 10062 | `TabWonApp._confirmar_fechamento()` | Pergunta antes de fechar o programa. |
| 10089 | `TabWonApp._ref_coluna(nome)` | Referência de uma coluna do resultado (letra estilo Excel). |
| 10096 | `TabWonApp._rotulo_coluna(nome)` | Rótulo 'A: Nome' de uma coluna. |
| 10099 | `TabWonApp._snapshot_estado()` | Fotografa o estado do resultado (tabela, formatos, gráficos, ajustes) para desfazer. |
| 10126 | `TabWonApp._registrar_snapshot_base()` | Empilha uma fotografia no histórico (até 60). |
| 10138 | `TabWonApp._aplicar_snapshot(snap)` | Restaura uma fotografia do histórico. |
| 10178 | `TabWonApp._atualizar_botoes_undo_redo()` | Habilita/desabilita desfazer e refazer. |
| 10196 | `TabWonApp._desfazer_base()` | Desfazer (implementação base). |
| 10201 | `TabWonApp._refazer_base()` | Refazer (implementação base). |
| 10206 | `TabWonApp._registrar_ajuste(texto_ato, gravar_snapshot)` | Registra um ato no superlog e tira a fotografia para desfazer. |
| 10217 | `TabWonApp._atualizar_titulo_export()` | Atualiza o título exibido acima da tabela. |
| 10228 | `TabWonApp._atualizar_visibilidade_super_log()` | Mostra o botão Copiar Super Log só quando há ajustes ou gráficos. |
| 10238 | `TabWonApp._ato_criar_coluna(nome, tipo, valor, modo, fmt)` | Monta o texto do ato 'criar coluna'. |
| 10242 | `TabWonApp._ato_formatar_coluna(nome, fmt)` | Monta o ato 'formatar coluna'. |
| 10246 | `TabWonApp._ato_renomear_coluna(de, para)` | Monta o ato 'renomear coluna'. |
| 10249 | `TabWonApp._ato_mover_coluna(nome, posicao_1based)` | Monta o ato 'mover coluna'. |
| 10252 | `TabWonApp._ato_excluir_coluna(nome)` | Monta o ato 'excluir coluna'. |
| 10255 | `TabWonApp._ato_excluir_linha(idx_1based, rotulo)` | Monta o ato 'excluir linha'. |
| 10263 | `TabWonApp._ato_ordenar(nome, asc)` | Monta o ato 'ordenar'. |
| 10266 | `TabWonApp._ato_operacao(tipo, colunas, valor_extra, destino, fmt, acao_data, formula)` | Monta o ato de uma operação (+ − × ÷ % datas). |
| 10288 | `TabWonApp._ato_set_detalhes(chave, valor)` | Monta o ato de detalhes (título, cor, TOTAL...). |
| 10291 | `TabWonApp._ato_grafico_criar(cfg)` | Monta o ato 'criar gráfico'. |
| 10294 | `TabWonApp._ato_grafico_excluir(gid)` | Monta o ato 'excluir gráfico'. |
| 10297 | `TabWonApp._aplicar_ato_silencioso(linha_ato)` | Executa um ato do superlog sem abrir janelas (despacha para _ato_exec_*). |
| 10342 | `TabWonApp._ato_exec_grafico_criar(cfg)` | Recria um gráfico a partir do ato. |
| 10358 | `TabWonApp._ato_exec_grafico_excluir(kw)` | Exclui um gráfico a partir do ato. |
| 10364 | `TabWonApp._ato_exec_set_detalhes(kw)` | Aplica detalhes (título, cor, zebra, TOTAL...). |
| 10386 | `TabWonApp._ato_exec_renomear_primeira_coluna(kw)` | Renomeia a primeira coluna (categorias). |
| 10392 | `TabWonApp._ato_exec_mostrar_total(kw)` | Mostra/oculta a linha TOTAL. |
| 10406 | `TabWonApp._colunas_base_total()` | Colunas da tabulação (originais) que entram na soma da coluna Total. |
| 10412 | `TabWonApp._recalcular_coluna_total()` | Recalcula a coluna Total (soma de cada linha) e a recoloca depois das colunas da tabulação, se estiver visível. |
| 10428 | `TabWonApp._ato_exec_mostrar_coluna_total(kw)` | Mostra ou oculta a coluna Total (ato do superlog). |
| 10438 | `TabWonApp._alternar_coluna_total(mostrar)` | Mostra/oculta a coluna Total pelo menu de contexto e registra no superlog. |
| 10445 | `TabWonApp._recalcular_total()` | Recalcula a linha TOTAL (somas, fórmulas de colunas calculadas, tipos compatíveis). |
| 10504 | `TabWonApp._cols_da_formula(formula, df_sem)` | Colunas usadas numa fórmula de coluna calculada. |
| 10525 | `TabWonApp._calcular_total_formula(formula, destino_col, df_sem, totais_parciais)` | Calcula o TOTAL de uma coluna calculada pela fórmula (ex.: % recalculada). |
| 10588 | `TabWonApp._ato_exec_criar_coluna(kw)` | Cria coluna com valor fixo ou autoincremento. |
| 10635 | `TabWonApp._ato_exec_formatar_coluna(kw)` | Aplica formato a uma coluna (convertendo valores se preciso). |
| 10653 | `TabWonApp._ato_exec_renomear_coluna(kw)` | Renomeia coluna. |
| 10664 | `TabWonApp._ato_exec_mover_coluna(kw)` | Move coluna para outra posição. |
| 10677 | `TabWonApp._ato_exec_excluir_coluna(kw)` | Exclui coluna. |
| 10688 | `TabWonApp._ato_exec_excluir_linha(kw)` | Exclui linha (por posição/rótulo). |
| 10706 | `TabWonApp._ato_exec_excluir_total(kw)` | Exclui a linha TOTAL. |
| 10711 | `TabWonApp._ato_exec_ordenar(kw)` | Ordena a tabela por uma coluna, mantendo o TOTAL no fim. |
| 10731 | `TabWonApp._resolver_lista_colunas_por_nome_ou_pos(colunas)` | Converte referências de colunas (nome ou posição) nos nomes atuais. |
| 10755 | `TabWonApp._calcular_operacao_pura(tipo, colunas, valor_extra, fmt, acao_data)` | Calcula o resultado de uma operação entre colunas. |
| 10805 | `TabWonApp._ato_exec_operacao(kw)` | Cria a coluna de uma operação. |
| 10857 | `TabWonApp._aplicar_ajustes_silencioso(atos)` | Aplica uma lista de atos (reprodução do superlog). |

## TabWonApp — janela e painel de gráficos

| Linha | Função | Descrição |
|---:|---|---|
| 10864 | `TabWonApp._calcular_largura_painel()` | Largura do painel de gráficos. |
| 10867 | `TabWonApp._abrir_painel_graficos()` | Mostra o painel de gráficos ao lado da tabela. |
| 10890 | `TabWonApp._fechar_painel_graficos()` | Recolhe o painel de gráficos. |
| 10902 | `TabWonApp._reflow_barra(forcar)` | Reorganiza a barra de ferramentas do resultado conforme a largura da janela. |
| 10931 | `TabWonApp._atualizar_btn_ver_graficos()` | Mostra/esconde o botão Ver gráficos. |
| 10962 | `TabWonApp._atualizar_visibilidade_painel_graficos()` | Abre/fecha o painel conforme existam gráficos. |
| 10977 | `TabWonApp._habilitar_scroll_graficos()` | Liga a rolagem do mouse no painel de gráficos. |
| 11014 | `TabWonApp._on_window_configure(event)` | Reage ao redimensionamento/troca de monitor da janela. |
| 11036 | `TabWonApp._aplicar_restauracao_85()` | Ao sair de maximizado, restaura a janela em 85% da tela (ou no tamanho mínimo se arrastando). |
| 11049 | `TabWonApp._ajustar_ao_trocar_tela()` | Reajusta o tamanho ao mover a janela para outro monitor. |
| 11060 | `TabWonApp._monitor_da_janela()` | Identifica o monitor onde a janela está (Windows). |
| 11069 | `TabWonApp._botao_mouse_pressionado()` | Diz se o botão esquerdo do mouse está pressionado (Windows). |

## TabWonApp — editores, Consultor SQL e conversor

| Linha | Função | Descrição |
|---:|---|---|
| 11077 | `TabWonApp._preparar_popdown(combo, cor_item)` | Ajusta a altura da lista suspensa ao espaço da tela e colore os itens por grupo, no tema atual. |
| 11103 | `TabWonApp._cor_item_def(i, v, valores)` | Cor de um DEF na lista, pelo início do nome (antes do primeiro espaço, "_" ou "-"). |
| 11109 | `TabWonApp._cor_item_consulta(i, v, valores)` | Cor de uma consulta salva na lista, pelo identificador da equipe. |
| 11115 | `TabWonApp._atualizar_lista_defs()` | Recarrega a lista de DEFs (pasta do TabWin, em ordem alfabética). |
| 11123 | `TabWonApp.abrir_editor_def(texto_inicial, ao_salvar, pai)` | Editor de DEF completo (abrir, novo, gerar de DBC, inserir linha, analisar, salvar). |
| 11608 | `TabWonApp.abrir_editor_cnv(caminho, ao_fechar, pai)` | Editor de CNV completo (linhas, validação, correção guiada, gerar de DBC/DBF). |
| 12309 | `TabWonApp.abrir_consultor_sql(consulta)` | Consultor SQL passo a passo (início, arquivos, colunas, condições, ordem, SQL e resultado). |
| 13304 | `TabWonApp.abrir_conversor_dbf_dbc()` | Conversor DBF ⟺ DBC (listas, conversão, CRC, integridade, corrigir local, importar, botão Parquet com percentual para todos ou os selecionados, os que já têm Parquet em verde e o Cancelar ao lado da barra de progresso...). |
| 14423 | `TabWonApp.abrir_estrutura_dbf(caminho)` | Janela Ver estrutura DBF: campos do DBF ou DBC, tipos SQL, CREATE TABLE em SQL padrão ou no formato de cada banco, copiar e salvar .sql. |
| 14578 | `TabWonApp.abrir_analises_cruzadas()` | Tela Análises cruzadas, aberta sobre a janela principal (com o botão 🏠 para voltar e os atalhos da tabulação suspensos): tabelas arrastáveis, ligações por arraste com seta e tipo de junção, SQL gerado ou editado, resultado, exportação, condições numa lista própria (▽ Condições: tabela, campo, condição, valor, E/OU e quantidade QTD), painel do SQL à direita aberto por padrão (faixa Ocultar/Mostrar SQL, ⟲ Redefinir e ⤵ Aplicar no diagrama), desfazer e refazer, Salvar resultado em Excel, CSV ou texto alinhado e análises salvas com cores e privacidade. |
| 16337 | `TabWonApp._itens_menu_extra()` | Itens do menu ⚙ em grupos (chave, rótulo, ação, tecla do atalho Ctrl+Shift e se aparece), usados no menu e nos atalhos. |
| 16357 | `TabWonApp._atalho_menu(chave)` | Executa o item do menu ⚙ pedido pelo atalho Ctrl+Shift, se a tela principal estiver livre e o item estiver ativo. |

## TabWonApp — menu, tema, idioma, recentes, baixados e configurações

| Linha | Função | Descrição |
|---:|---|---|
| 16372 | `TabWonApp._abrir_menu_extra(event)` | Abre o menu ⚙ em grupos separados por linhas, mostrando ao lado de cada item o atalho Ctrl+Shift. |
| 16387 | `TabWonApp._aplicar_tema(arquivo, modo, salvar)` | Troca paleta/modo, recolore tudo, reaplica ícones e opcionalmente salva. |
| 16407 | `TabWonApp._rerenderizar_tela()` | Redesenha a tela atual após troca de tema. |
| 16431 | `TabWonApp._atualizar_botao_tema()` | Atualiza o ícone de modo de cor (botão não exibido na barra). |
| 16444 | `TabWonApp._alternar_tema_visual()` | Alterna claro → escuro → automático. |
| 16448 | `TabWonApp._vigiar_tema_auto()` | No modo automático, confere o modo do Windows a cada hora. |
| 16459 | `TabWonApp._paletas_disponiveis()` | Paletas liberadas no INI. |
| 16467 | `TabWonApp._aplicar_idioma()` | Ativa o idioma escolhido e retraduz a interface. |
| 16480 | `TabWonApp._montar_idioma_config(corpo, top)` | Bloco de idioma das Configurações do usuário. |
| 16527 | `TabWonApp._montar_aba_idioma(aba_, cfg)` | Aba Idioma das Configurações avançadas (idiomas disponíveis e padrão). |
| 16592 | `TabWonApp.finalizar_sucesso(*a, **k)` | Envolve _finalizar_sucesso_base: cria/reaproveita o registro de Últimas pesquisas. |
| 16605 | `TabWonApp._registrar_snapshot()` | Envolve a fotografia de desfazer e agenda salvar a pesquisa recente. |
| 16610 | `TabWonApp.desfazer()` | Desfazer (Ctrl+Z) e atualizar a pesquisa recente. |
| 16613 | `TabWonApp.refazer()` | Refazer (Ctrl+Y) e atualizar a pesquisa recente. |
| 16616 | `TabWonApp._agendar_recente()` | Agenda (com atraso) a gravação da pesquisa recente. |
| 16624 | `TabWonApp._salvar_recente()` | Grava a pesquisa atual (superlog completo) nas Últimas pesquisas. |
| 16647 | `TabWonApp.abrir_recentes()` | Janela Últimas pesquisas (executar, tirar da lista). |
| 16714 | `TabWonApp._executar_recente(e)` | Carrega o superlog de uma pesquisa recente e executa direto. |
| 16744 | `TabWonApp._registrar_baixado(caminho)` | Acrescenta um arquivo salvo à lista de Baixados. |
| 16754 | `TabWonApp._atualizar_botao_baixados()` | Mostra/esconde os botões Baixados (topo e tela de resultado). |
| 16769 | `TabWonApp.abrir_baixados()` | Janela Baixados (abrir arquivo/pasta, tirar da lista, limpar). |
| 16852 | `TabWonApp._montar_icones_config(f_ap, linha)` | Combobox de modelo de ícones com prévia nas Configurações. |
| 16898 | `TabWonApp.abrir_modal_configuracoes()` | Configurações do usuário (aparência, idioma, nome, excluir preferências). |

## TabWonApp — resultado SQL, Sobre e Ajuda

| Linha | Função | Descrição |
|---:|---|---|
| 17088 | `TabWonApp.executar_consulta_sql(nome, sql, tabelas, modelo)` | Executa uma consulta SQL salva e mostra o resultado na tela de tabulação. |
| 17132 | `TabWonApp._erro_consulta_sql(m)` | Mostra erro de consulta SQL. |
| 17139 | `TabWonApp._finalizar_consulta_sql(df, dt)` | Exibe o resultado de uma consulta SQL. |
| 17166 | `TabWonApp._sair_resultado_sql()` | Sai do modo resultado SQL e restaura a barra superior. |
| 17178 | `TabWonApp._salvar_resultado_sql()` | Exporta o resultado da consulta SQL. |
| 17194 | `TabWonApp._executar_entrada_sql(entry)` | Executa uma consulta salva do tipo Q ▶. |
| 17200 | `TabWonApp._abrir_sobre()` | Abre o Sobre no idioma ativo. |
| 17203 | `TabWonApp._abrir_ajuda()` | Abre a Ajuda no idioma ativo. |
| 17206 | `TabWonApp._abrir_modal_sobre(caminho)` | Janela Sobre (logo e texto do arquivo TabWon_sobre). |
| 17284 | `TabWonApp._abrir_modal_ajuda(caminho)` | Janela de Ajuda com seções, busca e negrito (*texto*). |

## TabWonApp — tela inicial, seleção e log

| Linha | Função | Descrição |
|---:|---|---|
| 17544 | `TabWonApp.setup_ui()` | Cria a estrutura principal da janela (barra superior, área central, rodapé). |
| 17610 | `TabWonApp._criar_botoes_tela_selecao()` | Cria os botões Limpar seleções e Início. |
| 17628 | `TabWonApp._remover_botoes_tela_selecao()` | Remove esses botões. |
| 17636 | `TabWonApp._superlog_ativo()` | Diz se há um superlog carregado (atos de origem, ajustes a aplicar ou modo travado). |
| 17639 | `TabWonApp._atualizar_btn_limpar()` | Mostra "Voltar ao log original" ou "Limpar seleções" no botão, conforme haja superlog, com a dica correspondente. |
| 17658 | `TabWonApp._voltar_ao_log_original()` | 1º clique do Limpar com superlog: tira ajustes e gráficos e mantém as seleções. |
| 17677 | `TabWonApp.limpar_selecoes()` | Limpar seleções: com superlog, o 1º clique volta ao log original (`_voltar_ao_log_original`); depois, volta ao DEF puro (zera ajustes, gráficos, seleções e travas). |
| 17747 | `TabWonApp.ir_para_inicio()` | Volta à tela inicial. |
| 17799 | `TabWonApp._texto_saudacao()` | Texto de saudação com o nome do usuário. |
| 17803 | `TabWonApp._atualizar_saudacao()` | Atualiza a saudação. |
| 17809 | `TabWonApp._erro_callback(tipo, valor, tb)` | Captura erros não tratados do Tk e grava no registro. |
| 17815 | `TabWonApp._exportacao_restrita(caminho)` | Diz se um destino de exportação está na pasta do TabWon ou do TabWin (proibido, salvo liberação nas Configurações avançadas). |
| 17821 | `TabWonApp._pasta_exportacao_inicial()` | Pasta em que a janela de salvar abre: a última usada (se permitida) ou Downloads. |
| 17826 | `TabWonApp._avisar_pasta_proibida(pasta, parent)` | Avisa que não é permitido salvar exportações naquela pasta. |
| 17830 | `TabWonApp._pedir_arquivo_exportacao(parent, **kw)` | Janela de salvar XLSX/CSV que recusa as pastas proibidas e lembra a última pasta usada. |
| 17845 | `TabWonApp._motivo_pedir_pasta_tabwin()` | Diz se é preciso pedir a pasta do TabWin: pasta configurada inacessível ou nenhum DEF na pasta do TabWon. |
| 17851 | `TabWonApp._migrar_dados_usuario(pasta_usuarios_ant, log_ant)` | Ao trocar a pasta do TabWin, copia as preferências do usuário e oferece copiar as consultas salvas, se a nova pasta não tiver. |
| 17874 | `TabWonApp._trocar_pasta_tabwin(valor)` | Troca a pasta do TabWin em uso e recarrega DEFs, consultas salvas, preferências, tema, idioma e ícones. |
| 17902 | `TabWonApp._pedir_pasta_tabwin(motivo, ao_concluir)` | Janela "Onde estão os arquivos do TabWin?": procura a pasta, confere os DEFs e a permissão de gravação e grava no INI. |
| 18014 | `TabWonApp._verificar_boas_vindas()` | No primeiro uso, pede a pasta do TabWin (se não houver DEFs na pasta do TabWon) e o nome do usuário. |
| 18086 | `TabWonApp.mostrar_welcome()` | Monta a tela inicial (logo, DEF, consultas salvas, colar log). |
| 18252 | `TabWonApp._criar_widgets_frame_main()` | Cria as listas de Linhas, Colunas, Incremento, Seleções, Arquivos e o log. |
| 18372 | `TabWonApp._travar_listbox(lb)` | Impede alterar uma lista (superlog travado). |
| 18385 | `TabWonApp._travar_dbcs_por_log(quantidade)` | Exige a quantidade de DBCs definida pelo log. |
| 18391 | `TabWonApp._destravar_dbcs()` | Libera a escolha de DBCs. |
| 18398 | `TabWonApp._aplicar_travamento_super_log(travado)` | Trava/destrava as listas quando um superlog está carregado. |
| 18440 | `TabWonApp._aplicar_cores_grupos()` | Aplica as cores de grupo definidas no DEF às listas. |
| 18466 | `TabWonApp._on_paste_log(event)` | Ao colar na caixa de log, aplica automaticamente. |
| 18469 | `TabWonApp._aplicar_log_do_texto()` | Aplica o log digitado/colado na tela inicial. |
| 18481 | `TabWonApp._atualizar_log_preview(force)` | Atualiza o log exibido conforme as escolhas da tela de seleção. |
| 18537 | `TabWonApp._reescrever_log_preview(texto)` | Atualiza o quadro do log mantendo a rolagem e o cursor onde o usuário deixou. |
| 18554 | `TabWonApp._match_incremento(nome_log)` | Acha na lista o incremento citado no log. |
| 18565 | `TabWonApp.aplicar_log(texto)` | Aplica um log/superlog: carrega o DEF, marca opções, seleções, arquivos e guarda os ajustes. |
| 18713 | `TabWonApp._tem_ajustes_no_texto(texto)` | Diz se um texto de log contém [Ajustes]. |
| 18717 | `TabWonApp.carregar_logs_salvos()` | Carrega a lista de consultas salvas no seletor. |
| 18747 | `TabWonApp.on_log_salvo_selected(event)` | Carrega a consulta salva escolhida. |
| 18789 | `TabWonApp._salvar_logs_arquivo()` | Regrava o arquivo de consultas salvas (com trava e backup). |

## TabWonApp — novidades, atalhos, zoom, relatório e lote

| Linha | Função | Descrição |
|---:|---|---|
| 18820 | `TabWonApp.abrir_novidades(automatico)` | Janela Novidades da versão. |
| 18840 | `TabWonApp._ver_novidades_se_preciso()` | Controle de exibição das novidades (hoje só pelo menu). |
| 18847 | `TabWonApp.abrir_atalhos()` | Janela de atalhos de teclado, com os grupos distribuídos em colunas (três em telas largas, duas nas menores). |
| 18886 | `TabWonApp._na_tela_principal()` | Diz se nenhuma janela modal está aberta. |
| 18893 | `TabWonApp._no_resultado()` | Diz se a tela de resultado está ativa. |
| 18897 | `TabWonApp._atalho(acao)` | Executa a ação de um atalho conforme a tela. |
| 18920 | `TabWonApp._buscar_proximo()` | F3: próximo resultado da busca. |
| 18928 | `TabWonApp._instalar_atalhos()` | Liga os atalhos de teclado. |
| 18947 | `TabWonApp._altura_linha()` | Altura da linha da tabela conforme o zoom. |
| 18950 | `TabWonApp._fonte_tabela()` | Fonte da tabela conforme o zoom. |
| 18953 | `TabWonApp._zoom_tabela(passo)` | Aumenta/diminui/restaura o zoom da tabela e salva. |
| 18962 | `TabWonApp.gerar_relatorio_problema()` | Gera o ZIP de relatório de problema. |
| 19010 | `TabWonApp._def_da_entrada(e)` | Caminho do DEF de uma consulta salva (ou do log da tela), se ele estiver na pasta do TabWin. |
| 19019 | `TabWonApp._dbcs_da_entrada(e)` | DBC que o DEF da consulta lista, para escolher no lote. |
| 19027 | `TabWonApp._dbcs_do_log(e)` | DBC gravados na seção [Arquivos] de uma consulta salva (vazio para SQL ou log sem DBC). |
| 19032 | `TabWonApp._tarefas_lote(entradas, modo, dbcs, trocar)` | Monta as tabulações do lote: as consultas sem DBC usam os DBC escolhidos (as outras, os delas, a não ser que se peça para trocar), juntando os DBC numa tabulação ou fazendo uma por DBC. |
| 19053 | `TabWonApp._nomes_saida_lote(n, nome, formato, um_arquivo)` | Nomes dos arquivos do lote: 01_nome, 02_nome… ou nome.xlsx com uma planilha por consulta. |
| 19059 | `TabWonApp._estado_tela_lote()` | Guarda o estado da tela de seleção (o log da prévia) antes de rodar as consultas em lote. |
| 19073 | `TabWonApp._restaurar_tela_lote(est)` | Volta a tela de seleção ao que era antes do lote, saindo do resultado e reaplicando o log guardado. |
| 19090 | `TabWonApp.abrir_lote()` | Janela Consultas em lote, em passos: consultas, DBC para as que não têm, como tabular (juntar ou cada DBC), formato (XLSX com log, CSV sem log ou TXT alinhado com log), nome, pasta e prévia dos arquivos. |
| 19346 | `TabWonApp._iniciar_lote(tarefas, pasta, abrir, saida)` | Começa o lote: cobre a janela principal, mostra o aviso centralizado para aguardar e roda as tabulações uma a uma. |
| 19391 | `TabWonApp._lote_cobrir()` | Mantém a cobertura da janela principal e o aviso do lote por cima, para as tabulações não aparecerem na tela. |
| 19399 | `TabWonApp._lote_proxima()` | Carrega a próxima tabulação do lote (consulta e, se for o caso, os DBCs escolhidos) e a executa. |
| 19449 | `TabWonApp._lote_gravar_resultado(st)` | Grava o resultado da tabulação atual do lote: arquivo XLSX/CSV numerado (via temporário) ou nova planilha no arquivo único. |
| 19468 | `TabWonApp._lote_vigiar()` | Acompanha o fim de cada tabulação do lote e grava o resultado. |
| 19499 | `TabWonApp._lote_concluiu(ok, msg)` | Registra o resultado de uma consulta do lote. |
| 19503 | `TabWonApp._lote_salvar_pasta_unica(st)` | Completa a planilha Índice e grava o arquivo único do lote. |
| 19520 | `TabWonApp._lote_fim()` | Grava o arquivo único (se escolhido), volta a tela de seleção ao que era antes e mostra o resumo, com a opção de abrir a pasta. |
| 19555 | `TabWonApp._abrir_pasta_lote(alvo)` | Abre a pasta dos arquivos do lote no explorador (selecionando o arquivo único, quando houver). |

## TabWonApp — consultas, DEF, seleções e processamento

| Linha | Função | Descrição |
|---:|---|---|
| 19565 | `TabWonApp.gerenciar_consultas_salvas()` | Janela Gerenciar (carregar, renomear, excluir, editar SQL). |
| 19787 | `TabWonApp.mostrar_campos(mostrar)` | Mostra/esconde a área de seleção. |
| 19798 | `TabWonApp.verificar_pendencias()` | Lista o que falta escolher para executar. |
| 19815 | `TabWonApp._ajustar_modo_incremento()` | Incremento múltiplo com Coluna 'Não ativa'; único com Coluna ativa. |
| 19827 | `TabWonApp.validar_botao_executar()` | Habilita o botão Executar Tabulação quando não há pendências. |
| 19833 | `TabWonApp.carregar_defs()` | Lista os DEFs da pasta do TabWin, em ordem alfabética. |
| 19841 | `TabWonApp.on_def_selected(event)` | Carrega o DEF escolhido e preenche todas as listas. |
| 19963 | `TabWonApp.on_coluna_selected(event)` | Reage à escolha de coluna. |
| 19970 | `TabWonApp.on_incremento_selected(event)` | Reage à escolha de incremento. |
| 19977 | `TabWonApp.atualizar_lista_ativa(idx)` | Atualiza a lista de seleções ativas. |
| 19993 | `TabWonApp.incluir_selecao()` | Move uma seleção para Ativas. |
| 20014 | `TabWonApp.excluir_selecao()` | Tira uma seleção de Ativas. |
| 20036 | `TabWonApp.configurar_filtro_ativo()` | Janela de valores de uma seleção (marcar categorias, buscar, colar códigos). |
| 20245 | `TabWonApp.executar_tabulacao()` | Valida e inicia o processamento em segundo plano com a tela de progresso. |
| 20316 | `TabWonApp._resetar_graficos()` | Apaga os gráficos. |
| 20323 | `TabWonApp._restaurar_estado()` | Repreenche as listas a partir do DEF carregado. |
| 20369 | `TabWonApp._serie_normalizada(df, coluna, n_chars, cache, pos)` | Coluna de códigos normalizada (com cache) para filtrar. |
| 20376 | `TabWonApp._serie_e_conjunto_filtro(df, item, nome_sel, cache_series, cache_codes)` | Coluna e conjunto de códigos aceitos de uma seleção. |
| 20403 | `TabWonApp._diagnostico_nao_classificados(df, linha_info, coluna_info, inv_l, inv_c, ef)` | Monta a mensagem de erro quando todos os registros ficam não classificados, com exemplos de valores do arquivo e de códigos do CNV. |
| 20423 | `TabWonApp._mostrar_debug_sem_registros()` | Mensagem "Mais informações" do aviso de tabela zerada: mostra o [Debug de Filtros] com o que conferir. |
| 20427 | `TabWonApp._pivot_zerado(linha_info, coluna_info, incrementos, ign_linhas, ign_colunas)` | Tabela com zeros, como no TabWin, para quando as seleções não deixam nenhum registro: categorias do CNV (se não forem suprimidas) e as colunas da tabulação. |
| 20444 | `TabWonApp._conferir_filtros_sem_cache(dbcs, colunas, seletividade, cancelado=None)` | Quando as seleções não deixam registros, lê os DBC de novo sem o cache Parquet; se o cache não correspondia, troca-o e pede nova leitura. |
| 20530 | `TabWonApp._codigos_do_filtro(nome_sel, cache_codes)` | Códigos aceitos de uma seleção. |
| 20536 | `TabWonApp._colunas_necessarias(linha_info, coluna_info, incrementos, filtros)` | Lista as colunas do DBC realmente necessárias (leitura mais rápida). |
| 20550 | `TabWonApp._avisar_conversao(qtd)` | Informa que DBCs estão sendo convertidos para o cache. |
| 20560 | `TabWonApp.processar_dados(linha_info, coluna_info, incrementos, dbcs_escolhidos, filtros, ign_linhas, ign_colunas)` | Lê os DBCs, aplica filtros e CNVs e monta a tabela cruzada, com a coluna Total quando há Coluna ativa e mais de uma coluna; se as seleções não deixam registros, mostra a tabela com zeros, como no TabWin, e confere uma vez por sessão os DBC sem o cache Parquet (roda em thread). |

## TabWonApp — tela de resultado e gráficos

| Linha | Função | Descrição |
|---:|---|---|
| 20775 | `TabWonApp._finalizar_sucesso_base(pivot, regs, tempo, erros, total_original, tempo_seg)` | Mostra a tela de resultado (barras, tabela, log, painel) e reaplica ajustes do superlog. |
| 21089 | `TabWonApp._render_graficos()` | Desenha todos os gráficos no painel. |
| 21123 | `TabWonApp._grafico_tem_incompatibilidade(cfg)` | Verifica se o gráfico aponta para colunas inexistentes ('Necessário editar'). |
| 21154 | `TabWonApp._normalizar_eixos_cfg(cfg)` | Ajusta a configuração de eixos do gráfico às colunas atuais. |
| 21198 | `TabWonApp._render_um_grafico_accordion(cfg)` | Cria o card de um gráfico (cabeçalho, editar, excluir, rodapé). |
| 21297 | `TabWonApp._preencher_rodape(txt_widget, texto)` | Escreve o rodapé do gráfico com negrito. |
| 21309 | `TabWonApp._obter_formato_label(coluna)` | Formato de uma coluna para rótulos do gráfico. |
| 21314 | `TabWonApp._desenhar_grafico_inline(cfg, ax, fig, canvas)` | Desenha os tipos clássicos (barras, pizza, área, linhas, dispersão, empilhadas...). |
| 21681 | `TabWonApp._desenhar_ref_estat(ax, cfg, tipo, serie, labels)` | Desenha média, mediana, faixa de desvio e tendência no gráfico. |
| 21708 | `TabWonApp._copiar_grafico_png_cfg(gid)` | Copia o gráfico como imagem com rodapé. |
| 21787 | `TabWonApp._excluir_grafico_cfg(gid)` | Exclui um gráfico. |
| 21798 | `TabWonApp._editar_grafico_cfg(gid)` | Abre o modal para editar um gráfico. |
| 21806 | `TabWonApp._obter_nomes_x()` | Opções de eixo X. |
| 21812 | `TabWonApp._obter_colunas_numericas()` | Colunas numéricas disponíveis para eixo Y. |
| 21817 | `TabWonApp._sugerir_nome_grafico(ignorar_id)` | Sugere 'Gráfico N' sem repetir. |
| 21829 | `TabWonApp._titulo_grafico_em_uso(titulo, ignorar_id)` | Verifica título de gráfico repetido. |
| 21838 | `TabWonApp.abrir_modal_grafico(cfg_editando)` | Modal Criar/Editar gráfico (tipos, eixos, opções, estatística, rodapé). |
| 22315 | `TabWonApp._dados_gauge(cfg, df_sem, cols_sel)` | Prepara os valores do velocímetro e do linear gauge. |
| 22356 | `TabWonApp._desenhar_grafico_novo(tipo, cfg, df_sem, ax, fig, canvas)` | Desenha os tipos novos (histograma, Pareto, mapa de calor, gauges, boxplot, pirâmide, treemap...). |

## TabWonApp — tabela de resultado

| Linha | Função | Descrição |
|---:|---|---|
| 22643 | `TabWonApp._refresh_log_text_widget()` | Atualiza a caixa de log do resultado. |
| 22653 | `TabWonApp._valor_para_exibir(valor, formato, index_eh_total)` | Texto de uma célula conforme o formato da coluna. |
| 22658 | `TabWonApp._autoajustar_colunas_tree()` | Ajusta a largura das colunas ao conteúdo. |
| 22674 | `TabWonApp._render_resultado()` | Preenche a tabela de resultado (formatos, zebra, destaques, TOTAL). |
| 22803 | `TabWonApp._on_tree_right_click(event)` | Menu de contexto da tabela. |
| 22857 | `TabWonApp._sel_pos(x, y)` | Linha e coluna da célula sob o ponteiro na tabela de resultados. |
| 22865 | `TabWonApp._sel_limites()` | Primeira e última linha e coluna do trecho selecionado. |
| 22871 | `TabWonApp._sel_contem(pos)` | Diz se a célula está dentro do trecho selecionado. |
| 22875 | `TabWonApp._sel_dimensoes()` | Quantidade de linhas e colunas do trecho selecionado. |
| 22879 | `TabWonApp._sel_limpar(*_)` | Desfaz a seleção de células (Esc). |
| 22882 | `TabWonApp._sel_tudo()` | Seleciona a tabela inteira (Ctrl+A). |
| 22888 | `TabWonApp._sel_press(event)` | Começa a seleção de células com o clique (Shift + clique estende a seleção). |
| 22903 | `TabWonApp._sel_motion(event)` | Estende a seleção enquanto o mouse é arrastado, rolando a tabela nas bordas. |
| 22919 | `TabWonApp._sel_release(event)` | Termina o arraste da seleção de células. |
| 22923 | `TabWonApp._sel_faixa(event, modo, inicio)` | Seleciona linhas ou colunas inteiras pelos números das linhas ou pelas letras das colunas. |
| 22947 | `TabWonApp._sel_menu_faixa(event)` | Menu do botão direito sobre os números e as letras, com "Copiar seleção". |
| 22956 | `TabWonApp._sel_texto()` | Monta o texto do trecho selecionado, com colunas separadas por tabulação (com `titulos=True`, acrescenta a linha de títulos das colunas). |
| 22969 | `TabWonApp._sel_copiar()` | Copia o trecho selecionado para a área de transferência (Ctrl+C; com títulos, Ctrl+Shift+C). |
| 22980 | `TabWonApp._sel_repassar(label, evento, acao)` | Repassa à tabela os cliques e a roda do mouse feitos sobre o realce da seleção. |
| 22996 | `TabWonApp._sel_redesenhar()` | Desenha o realce e a borda do trecho selecionado nas células visíveis. |
| 23057 | `TabWonApp._ctx_ocultar_total()` | Oculta/mostra o TOTAL pelo menu de contexto. |
| 23066 | `TabWonApp._ctx_excluir_linha(label_linha)` | Exclui linha pelo menu de contexto. |
| 23082 | `TabWonApp._ctx_excluir_coluna(nome_col)` | Exclui coluna pelo menu de contexto. |
| 23093 | `TabWonApp._ctx_formatar_coluna(nome_col)` | Formata coluna pelo menu de contexto. |
| 23097 | `TabWonApp._on_tree_double_click(event)` | Duplo clique no separador dos títulos: autoajusta a largura das colunas (nas células não abre edição). |
| 23105 | `TabWonApp._texto_celula(row_id, col_id)` | Texto exibido numa célula do resultado. |
| 23112 | `TabWonApp._copiar_valor_celula(row_id, col_id)` | Copia o valor de uma célula para a área de transferência. |
| 23117 | `TabWonApp._fechar_selecao_celula(*_)` | Fecha o campo de seleção de texto aberto sobre uma célula. |
| 23124 | `TabWonApp._on_heading_press(event)` | Início de clique/arraste no cabeçalho. |
| 23134 | `TabWonApp._on_heading_motion(event)` | Arraste de coluna pelo cabeçalho. |
| 23143 | `TabWonApp._on_heading_release(event)` | Solta: ordena (clique) ou move a coluna (arraste). |
| 23172 | `TabWonApp._redesenhar_letras()` | Atualiza a linha de letras (A, B, C) acima da tabela. |
| 23201 | `TabWonApp._redesenhar_numeros()` | Atualiza a numeração das linhas. |

## TabWonApp — formatação, Funções, transposição e busca

| Linha | Função | Descrição |
|---:|---|---|
| 23223 | `TabWonApp._ordenar_pela_primeira(asc)` | Ordena pela primeira coluna (categorias), em ordem natural (números como números), mantendo o TOTAL no fim. |
| 23238 | `TabWonApp._ordenar_por(coluna)` | Ordena pela coluna clicada (alternando crescente/decrescente), inclusive a primeira coluna. |
| 23267 | `TabWonApp._opcoes_colunas_para(operacao)` | Colunas válidas para uma operação. |
| 23278 | `TabWonApp.abrir_modal_formatar_coluna_simples(col_nome)` | Modal rápido de formatação de uma coluna. |
| 23321 | `TabWonApp.abrir_modal_detalhes()` | Modal Detalhes da tabulação (título, 1ª coluna, linha TOTAL, coluna Total, troca de linhas e colunas, cores). |
| 23441 | `TabWonApp._ato_calculo(calc, colunas, params, destinos, fmt)` | Monta o ato de uma Função. |
| 23448 | `TabWonApp._nome_unico(base, reservados)` | Gera nome de coluna único (acrescenta 2, 3...). |
| 23456 | `TabWonApp._rotulo_primeira()` | Rótulo da primeira coluna. |
| 23460 | `TabWonApp._texto_da_coluna(df_sem, col)` | Valores de uma coluna como texto (inclui a 1ª coluna). |
| 23475 | `TabWonApp._calcular_texto(calc, df_sem, cols, params)` | Funções de texto (esquerda, direita, meio, concatenar). |
| 23498 | `TabWonApp._resolver_cols_calculo(cols)` | Resolve as colunas de uma Função. |
| 23507 | `TabWonApp._destinos_calculo(calc, nome, cols, params)` | Nomes das colunas criadas por uma Função. |
| 23513 | `TabWonApp._aplicar_calculo(calc, cols, params, destinos, fmt)` | Cria as colunas de uma Função. |
| 23536 | `TabWonApp._ato_exec_calculo(kw)` | Executa uma Função a partir do ato. |
| 23555 | `TabWonApp.abrir_modal_calculos()` | Abre as Funções (atalho). |
| 23558 | `TabWonApp.abrir_modal_funcoes()` | Modal Funções (ƒ). |
| 23896 | `TabWonApp._transpor_resultado(ativo)` | Troca linhas por colunas (e volta). |
| 23934 | `TabWonApp._ato_exec_transpor(kw)` | Executa a transposição a partir do ato. |
| 23939 | `TabWonApp._tag_destaque(rotulo)` | Tag de cor de um destaque da busca. |
| 23945 | `TabWonApp._configurar_tags_destaque()` | Configura as cores dos destaques. |
| 23950 | `TabWonApp._atualizar_botoes_destaque()` | Mostra/esconde Limpar destaques e Subir/Descer destacados. |
| 23968 | `TabWonApp.limpar_destaques()` | Remove os destaques. |
| 23973 | `TabWonApp.mover_destacados()` | Leva as linhas destacadas para o topo/fim. |
| 23988 | `TabWonApp._mover_linhas(rotulos, posicao)` | Move linhas para o topo ou o fim. |
| 24000 | `TabWonApp._ato_exec_mover_linhas(kw)` | Executa o ato de mover linhas. |
| 24007 | `TabWonApp._remover_marca_busca()` | Tira a marca da célula encontrada. |
| 24015 | `TabWonApp._tela_resultado_ativa()` | Diz se a tela de resultado está visível (o Ctrl+F só funciona nela). |
| 24021 | `TabWonApp._marcar_celula(item, coluna_idx, texto)` | Destaca em laranja a célula encontrada pela busca, rola a tabela até ela e acompanha a rolagem. |
| 24036 | `TabWonApp._reposicionar_marca_busca()` | Reposiciona o destaque da célula encontrada ao rolar a tabela, escondendo-o quando sai da área visível. |
| 24047 | `TabWonApp.abrir_busca()` | Janela Buscar na tabela. |

## TabWonApp — configurações avançadas e Estatística

| Linha | Função | Descrição |
|---:|---|---|
| 24160 | `TabWonApp.abrir_config_avancadas()` | Configurações avançadas (pasta do TabWin, menu, consultas, identificadores, cores, ícones, usuários, idioma). |
| 24701 | `TabWonApp._ato_estatistica(est, colunas, params, destinos, fmt)` | Monta o ato de uma estatística. |
| 24709 | `TabWonApp._calcular_estat_saidas(est, cols_reais, params)` | Calcula as colunas de uma estatística. |
| 24729 | `TabWonApp._nomes_destinos(est, nome, params)` | Nomes das colunas criadas por uma estatística. |
| 24743 | `TabWonApp._aplicar_saidas_estat(est, cols_reais, params, destinos, fmt, saidas)` | Cria as colunas da estatística. |
| 24760 | `TabWonApp._ato_exec_estatistica(kw)` | Executa uma estatística a partir do ato. |
| 24778 | `TabWonApp._mostrar_relatorio_estat(titulo, texto, pai)` | Janela de relatório estatístico com Copiar. |
| 24806 | `TabWonApp.abrir_modal_estatistica()` | Modal Estatística (Ø). |

## TabWonApp — operações e edição de colunas

| Linha | Função | Descrição |
|---:|---|---|
| 25052 | `TabWonApp.abrir_modal_operacao(operacao)` | Modal de operação (+ − × ÷ % datas). |
| 25233 | `TabWonApp.abrir_modal_adicionar_coluna()` | Modal Adicionar coluna. |
| 25360 | `TabWonApp.abrir_modal_editar_colunas()` | Modal Editar/Mover colunas. |
| 25453 | `TabWonApp.abrir_modal_excluir()` | Modal Excluir linhas/colunas. |

## TabWonApp — log, cópia, exportação e nova consulta

| Linha | Função | Descrição |
|---:|---|---|
| 25520 | `TabWonApp._texto_log(incluir_ajustes, incluir_graficos)` | Texto do log com ou sem ajustes/gráficos. |
| 25532 | `TabWonApp._avisar_exigencia_arquivos()` | Avisa quando a consulta exige uma quantidade fixa de arquivos. |
| 25567 | `TabWonApp._texto_log_sem_graficos()` | Log sem a seção de gráficos. |
| 25581 | `TabWonApp._texto_log_com_tag(incluir_ajustes, incluir_graficos)` | Log com a marcação de superlog. |
| 25590 | `TabWonApp._nome_ja_existe(nome, ignorar_idx)` | Verifica nome de consulta repetido. |
| 25596 | `TabWonApp.salvar_log()` | Janela Salvar consulta. |
| 25673 | `TabWonApp.copiar_log()` | Copia o log simples. |
| 25686 | `TabWonApp.copiar_super_log()` | Copia o superlog. |
| 25694 | `TabWonApp.abrir_modal_copiar()` | Menu/modal de cópia da tabela. |
| 25754 | `TabWonApp._texto_puro_vertical()` | Tabela como texto puro vertical (WhatsApp). |
| 25774 | `TabWonApp._copiar_imagem_tabela()` | Gera PNG da tabela + log e copia. |
| 25872 | `TabWonApp._montar_log(regs, tempo, erros)` | Monta o log da tabulação (opções, seleções, arquivos, registros, tempo). |
| 25913 | `TabWonApp._abrir_escolha_campos_registros()` | Janela Escolhe Campos de Salvar registros. |
| 26072 | `TabWonApp._executar_exportacao_registros(caminho, campos, tamanhos, ctx)` | Executa a gravação dos registros com progresso. |
| 26134 | `TabWonApp._filtrar_registros(df, ctx)` | Aplica os filtros da consulta aos registros. |
| 26159 | `TabWonApp._gravar_registros_xlsx(caminho, campos, tamanhos, ctx, progresso, cancelado)` | Grava os registros em XLSX. |
| 26239 | `TabWonApp._sanitizar_nome_planilha(nome)` | Limpa o nome da aba do Excel. |
| 26244 | `TabWonApp._celulas_resultado()` | Títulos e células formatadas da tabela de resultado, usados no CSV e no TXT alinhado. |
| 26258 | `TabWonApp._exportar_com_log(caminho, formato, com_log)` | Grava o resultado em XLSX (formatado, com o log), CSV ou TXT com as colunas alinhadas; no CSV e no TXT, o log é opcional. |
| 26283 | `TabWonApp._preencher_planilha_resultado(ws)` | Escreve a tabela de resultado (títulos, formatos, TOTAL e log) numa planilha do openpyxl; usado na exportação XLSX e no lote. |
| 26331 | `TabWonApp._mostrar_sucesso_export(caminho, abrir_arquivo, abrir_pasta, parent)` | Janela 'Salvo com sucesso' (abrir arquivo/diretório) e registra em Baixados. |
| 26354 | `TabWonApp.exportar_xlsx()` | Exportar XLSX (Ctrl+E). |
| 26371 | `TabWonApp.exportar_csv()` | Exportar CSV (Ctrl+Shift+E). |
| 26388 | `TabWonApp._html_tabela(incluir_log)` | Tabela em HTML (cópia formatada). |
| 26429 | `TabWonApp._html_clipboard(html)` | Coloca HTML na área de transferência do Windows. |
| 26452 | `TabWonApp.nova_consulta()` | Volta à seleção mantendo o superlog e os gráficos. |
| 26559 | `TabWonApp.finalizar_erro(msg)` | Mostra erro do processamento e volta à seleção. |

## Inicialização e loader

| Linha | Função | Descrição |
|---:|---|---|
| 26579 | `_avisar_loader()` | Avisa o loader (TabWon.exe) que a janela está pronta, acionando o evento cujo nome vem em `TABWON_LOADER_EVENTO`. Sem loader, não faz nada. |

_Total: 675 funções, métodos e classes._