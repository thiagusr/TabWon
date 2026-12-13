using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Windows.Forms;

[assembly: AssemblyTitle("TabWon")]
[assembly: AssemblyDescription("TabWon - Tabulador Livre de dados do SUS")]
[assembly: AssemblyCompany("Thiago Rodrigues")]
[assembly: AssemblyProduct("TabWon")]
[assembly: AssemblyCopyright("Copyright (C) 2026 Thiago Rodrigues - GNU GPL v3")]
[assembly: AssemblyTrademark("TabWon")]
[assembly: AssemblyVersion("1.0.7.0")]
[assembly: AssemblyFileVersion("1.0.7.0")]
[assembly: AssemblyInformationalVersion("1.00.7")]
[assembly: ComVisible(false)]

namespace TabWonLoader
{
    static class Programa
    {
        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new TelaCarregamento(args));
        }
    }

    sealed class TelaCarregamento : Form
    {
        const string Tabulador = "TabWon_tabulador.exe";
        const string VariavelEvento = "TABWON_LOADER_EVENTO";
        const string Subtitulo = "Tabulador de Código Aberto para os dados do SUS";
        const string Aviso = "A primeira abertura pode levar cerca de um minuto.";
        const string Iniciando = "Iniciando o TabWon...";
        const string Carregando = "Carregando as bibliotecas...";
        const string Demorando = "Ainda carregando: pela rede ou na primeira abertura demora mais.";
        const string Preparando = "Preparando a janela...";
        const string SemPermissao = "Seu usuário não tem permissão de escrita, contate o suporte técnico.";
        const string VariavelPasta = "TABWON_PASTA_PROGRAMA";
        const string PastaDependencias = "TabWon_dependencias";
        const string ListaDependencias = "TabWon_dependencias.lista";
        const string MarcaCopia = "TabWon_copia.ok";
        const string BloqueioCopia = "TabWon_copia.bloqueada";
        const int LimiteSegundos = 300;
        const float MolX = 245f / 580f, MolY = 1f / 211f, MolL = 248f / 580f, MolA = 206f / 211f;
        static readonly int[] CorteLetras = { 0, 69, 167, 300, 483, 580 };
        const int PosicaoMolecula = 3;
        const double CicloOndaMs = 2600, AtrasoLetraMs = 110, PuloMs = 420;
        const double CicloFundoMs = 5200;
        const int FolgaJanelaSegundos = 20;
        static readonly Color Azul = Color.FromArgb(31, 95, 168);
        static readonly Color AzulClaro = Color.FromArgb(220, 231, 241);
        static readonly Color FundoBase = Color.FromArgb(253, 249, 238);
        static readonly Color FundoBrilho = Color.FromArgb(240, 211, 128);

        [DllImport("user32.dll")]
        static extern bool AllowSetForegroundWindow(int processId);

        readonly string[] argumentos;
        readonly Stopwatch relogio = Stopwatch.StartNew();
        readonly System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
        readonly float esc = 1f;
        Process proc;
        EventWaitHandle pronto;
        Image logo, molecula;
        Font fonteSub, fonteAviso, fonteStatus;
        long janelaVistaEm = -1;
        long ultimaConsulta = -1000;
        int fase;
        bool iniciado;
        string pastaPrograma, idCopia;
        bool usandoCopia;

        public TelaCarregamento(string[] args)
        {
            argumentos = args;
            using (Graphics g = CreateGraphics()) esc = Math.Max(1f, g.DpiX / 96f);
            Text = "TabWon";
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            ShowInTaskbar = true;
            TopMost = true;
            BackColor = Color.White;
            DoubleBuffered = true;
            ClientSize = new Size(S(520), S(260));
            Centralizar();
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }
            try
            {
                Stream st = Assembly.GetExecutingAssembly().GetManifestResourceStream("TabWon_loader.png");
                if (st != null) logo = Image.FromStream(st);
                Stream sm = Assembly.GetExecutingAssembly().GetManifestResourceStream("TabWon_loader_molecula.png");
                if (sm != null) molecula = Image.FromStream(sm);
            }
            catch { logo = null; molecula = null; }
            fonteSub = new Font("Segoe UI", 11f);
            fonteAviso = new Font("Segoe UI", 8.5f);
            fonteStatus = new Font("Segoe UI", 9f);
            timer.Interval = 40;
            timer.Tick += Atualizar;
        }

        int S(float v) { return (int)Math.Round(v * esc); }

        void Centralizar()
        {
            Rectangle area;
            try { area = Screen.FromPoint(Cursor.Position).WorkingArea; }
            catch { area = Screen.PrimaryScreen.WorkingArea; }
            Location = new Point(area.Left + (area.Width - Width) / 2, area.Top + (area.Height - Height) / 2);
        }

        protected override void OnLoad(EventArgs e)
        {
            Centralizar();
            base.OnLoad(e);
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            Activate();
            Update();
            BeginInvoke(new MethodInvoker(IniciarTabulador));
        }

        void IniciarTabulador()
        {
            if (iniciado) return;
            iniciado = true;
            string pasta = AppDomain.CurrentDomain.BaseDirectory;
            if (pasta.Length > 3) pasta = pasta.TrimEnd('\\');
            pastaPrograma = pasta;
            string alvo = Path.Combine(pasta, Tabulador);
            if (!PodeGravar(pasta) || (Directory.Exists(Path.Combine(pasta, "TabWon_configs"))
                                       && !PodeGravar(Path.Combine(pasta, "TabWon_configs"))))
            {
                Hide();
                MessageBox.Show(SemPermissao, "TabWon", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
                return;
            }
            if (!File.Exists(alvo))
            {
                Hide();
                MessageBox.Show("Não encontrei o " + Tabulador + " nesta pasta:\n" + pasta + "\n\nInstale o TabWon novamente.",
                                "TabWon", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }
            if (!Directory.Exists(Path.Combine(pasta, PastaDependencias)))
            {
                Hide();
                MessageBox.Show("Não encontrei a pasta " + PastaDependencias + " nesta pasta:\n" + pasta +
                                "\n\nO zip Mini serve só para atualizar uma pasta que já tem a " + PastaDependencias +
                                ". Instale o TabWon novamente ou use o zip Completo.", "TabWon", MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                Close();
                return;
            }
            string nomeEvento = "Local\\TabWon_pronto_" + Guid.NewGuid().ToString("N");
            pronto = new EventWaitHandle(false, EventResetMode.ManualReset, nomeEvento);
            string local = CopiaLocal(pasta);
            if (local != null && Lancar(local, nomeEvento, true)) { usandoCopia = true; }
            else if (!Lancar(alvo, nomeEvento, false))
            {
                Close();
                return;
            }
            timer.Start();
        }

        bool Lancar(string exe, string nomeEvento, bool copia)
        {
            ProcessStartInfo psi = new ProcessStartInfo(exe, JuntarArgumentos(argumentos));
            psi.UseShellExecute = false;
            psi.WorkingDirectory = pastaPrograma;
            psi.EnvironmentVariables[VariavelEvento] = nomeEvento;
            if (copia) psi.EnvironmentVariables[VariavelPasta] = pastaPrograma;
            else if (psi.EnvironmentVariables.ContainsKey(VariavelPasta)) psi.EnvironmentVariables.Remove(VariavelPasta);
            try
            {
                proc = Process.Start(psi);
            }
            catch (Exception ex)
            {
                if (copia) { MarcarBloqueio(); return false; }
                Hide();
                MessageBox.Show("Não foi possível iniciar o " + Tabulador + ":\n" + ex.Message, "TabWon",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            try { AllowSetForegroundWindow(proc.Id); } catch { }
            return true;
        }

        static string PastaCopias()
        {
            return Path.Combine(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                                             "TabWon"), "TabWon_dependencias");
        }

        static bool NaRede(string pasta)
        {
            try
            {
                if (pasta.StartsWith(@"\\") || pasta.StartsWith("//")) return true;
                string raiz = Path.GetPathRoot(pasta);
                return !string.IsNullOrEmpty(raiz) && new DriveInfo(raiz).DriveType == DriveType.Network;
            }
            catch { return false; }
        }

        static bool CopiaAtivada(string pasta)
        {
            try
            {
                string ini = Path.Combine(Path.Combine(pasta, "TabWon_configs"), "TabWon_configs.ini");
                if (!File.Exists(ini)) return true;
                string secao = "";
                foreach (string bruta in File.ReadAllLines(ini, Encoding.UTF8))
                {
                    string linha = bruta.Trim();
                    if (linha.StartsWith("[") && linha.EndsWith("]")) { secao = linha.Substring(1, linha.Length - 2).Trim().ToLowerInvariant(); continue; }
                    if (secao != "abertura") continue;
                    int igual = linha.IndexOf('=');
                    if (igual <= 0 || linha.Substring(0, igual).Trim().ToLowerInvariant() != "copialocal") continue;
                    string v = linha.Substring(igual + 1);
                    int com = v.IndexOf('#');
                    if (com >= 0) v = v.Substring(0, com);
                    v = v.Trim().ToLowerInvariant();
                    if (v.Length == 0) return true;
                    return v != "0" && v != "false" && v != "nao" && v != "não" && v != "n" && v != "off";
                }
            }
            catch { }
            return true;
        }

        static string Hex(byte[] dados)
        {
            StringBuilder sb = new StringBuilder(dados.Length * 2);
            foreach (byte b in dados) sb.Append(b.ToString("x2"));
            return sb.ToString();
        }

        static string LerCurto(string caminho)
        {
            try { return File.Exists(caminho) ? File.ReadAllText(caminho, Encoding.UTF8).Trim() : null; }
            catch { return null; }
        }

        string CopiaLocal(string pasta)
        {
            try
            {
                if (!NaRede(pasta) || !CopiaAtivada(pasta)) return null;
                string lista = Path.Combine(Path.Combine(pasta, "TabWon_dependencias"), ListaDependencias);
                if (!File.Exists(lista)) return null;
                byte[] bruto = File.ReadAllBytes(lista);
                string texto = Encoding.UTF8.GetString(bruto);
                string prefixo = Tabulador + "|";
                string linhaExe = null;
                foreach (string l in texto.Split('\n'))
                    if (l.StartsWith(prefixo, StringComparison.OrdinalIgnoreCase)) { linhaExe = l.Trim(); break; }
                if (linhaExe == null) return null;
                string[] partes = linhaExe.Split('|');
                if (partes.Length != 3) return null;
                FileInfo fi = new FileInfo(Path.Combine(pasta, Tabulador));
                long ms = (fi.LastWriteTimeUtc - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).Ticks / 10000;
                if (fi.Length.ToString() != partes[1] || ms.ToString() != partes[2]) return null;
                string id;
                using (SHA256 h = SHA256.Create()) id = Hex(h.ComputeHash(bruto)).Substring(0, 16);
                string copias = PastaCopias();
                if (LerCurto(Path.Combine(copias, BloqueioCopia)) == id) return null;
                string dir = Path.Combine(copias, id);
                if (LerCurto(Path.Combine(dir, MarcaCopia)) != id) return null;
                string exe = Path.Combine(dir, Tabulador);
                if (!File.Exists(exe)) return null;
                idCopia = id;
                return exe;
            }
            catch { return null; }
        }

        void MarcarBloqueio()
        {
            try
            {
                if (idCopia == null) return;
                string copias = PastaCopias();
                Directory.CreateDirectory(copias);
                File.WriteAllText(Path.Combine(copias, BloqueioCopia), idCopia, new UTF8Encoding(false));
            }
            catch { }
        }

        static bool PodeGravar(string pasta)
        {
            string teste = Path.Combine(pasta, ".tabwon_permissao_" + Guid.NewGuid().ToString("N") + ".tmp");
            try
            {
                using (FileStream fs = new FileStream(teste, FileMode.CreateNew, FileAccess.Write, FileShare.None,
                                                      16, FileOptions.DeleteOnClose))
                {
                    fs.WriteByte(1);
                    fs.Flush();
                }
                return true;
            }
            catch
            {
                try { if (File.Exists(teste)) File.Delete(teste); } catch { }
                return false;
            }
        }

        static string JuntarArgumentos(string[] args)
        {
            StringBuilder sb = new StringBuilder();
            foreach (string a in args)
            {
                if (sb.Length > 0) sb.Append(' ');
                if (a.Length > 0 && a.IndexOfAny(new char[] { ' ', '\t', '"' }) < 0) { sb.Append(a); continue; }
                sb.Append('"');
                int barras = 0;
                foreach (char c in a)
                {
                    if (c == '\\') { barras++; continue; }
                    if (c == '"') sb.Append('\\', barras * 2 + 1);
                    else sb.Append('\\', barras);
                    barras = 0;
                    sb.Append(c);
                }
                sb.Append('\\', barras * 2);
                sb.Append('"');
            }
            return sb.ToString();
        }

        void Atualizar(object sender, EventArgs e)
        {
            fase = (fase + S(6)) % Math.Max(1, ClientSize.Width + ClientSize.Width / 3);
            long ms = relogio.ElapsedMilliseconds;
            if (proc == null) { Invalidate(); return; }
            if (pronto != null && pronto.WaitOne(0)) { Fechar(); return; }
            if (ms - ultimaConsulta >= 500)
            {
                ultimaConsulta = ms;
                try
                {
                    if (proc.HasExited)
                    {
                        if (usandoCopia && proc.ExitCode != 0 && janelaVistaEm < 0)
                        {
                            usandoCopia = false;
                            MarcarBloqueio();
                            if (Lancar(Path.Combine(pastaPrograma, Tabulador), PegarNomeEvento(), false)) return;
                        }
                        Fechar();
                        return;
                    }
                    proc.Refresh();
                    if (janelaVistaEm < 0 && proc.MainWindowHandle != IntPtr.Zero) janelaVistaEm = ms;
                }
                catch { Fechar(); return; }
                if (janelaVistaEm >= 0 && ms - janelaVistaEm > FolgaJanelaSegundos * 1000L) { Fechar(); return; }
                if (ms > LimiteSegundos * 1000L) { Fechar(); return; }
            }
            Invalidate();
        }

        void Fechar()
        {
            timer.Stop();
            Close();
        }

        string PegarNomeEvento()
        {
            string nome = "Local\\TabWon_pronto_" + Guid.NewGuid().ToString("N");
            if (pronto != null) pronto.Dispose();
            pronto = new EventWaitHandle(false, EventResetMode.ManualReset, nome);
            return nome;
        }

        string Status()
        {
            long s = relogio.ElapsedMilliseconds / 1000;
            if (janelaVistaEm >= 0) return Preparando;
            if (s < 2) return Iniciando;
            if (s < 20) return Carregando;
            return Demorando;
        }

        float Pulo(int ordem, int alturaLogo)
        {
            double p = (relogio.ElapsedMilliseconds - ordem * AtrasoLetraMs) % CicloOndaMs;
            if (p < 0 || p > PuloMs) return 0f;
            return (float)(Math.Sin(p / PuloMs * Math.PI) * alturaLogo * 0.12);
        }

        void PintarFundo(Graphics g, int w, int h)
        {
            if (w <= 0 || h <= 0) return;
            try
            {
                using (LinearGradientBrush baseFundo = new LinearGradientBrush(new Rectangle(0, 0, w + 1, h + 1),
                                                                               FundoBase, Color.White, -45f))
                    g.FillRectangle(baseFundo, 0, 0, w, h);
                double comp = Math.Sqrt((double)w * w + (double)h * h);
                float ux = (float)(w / comp), uy = (float)(-h / comp);
                float vx = uy, vy = -ux;
                float sMin = (float)(-(double)h * h / comp), sMax = (float)((double)w * w / comp);
                float faixa = (float)Math.Max(40.0, comp * 0.45);
                double p = (relogio.ElapsedMilliseconds % CicloFundoMs) / CicloFundoMs;
                double suave = 0.5 - 0.5 * Math.Cos(p * Math.PI);
                float centro = (float)(sMin - faixa / 2f + suave * (sMax - sMin + faixa));
                float s1 = centro - faixa / 2f, s2 = centro + faixa / 2f, t = (float)comp * 2f;
                PointF a = new PointF(s1 * ux, s1 * uy), b = new PointF(s2 * ux, s2 * uy);
                PointF[] area = new PointF[] {
                    new PointF(a.X - t * vx, a.Y - t * vy), new PointF(a.X + t * vx, a.Y + t * vy),
                    new PointF(b.X + t * vx, b.Y + t * vy), new PointF(b.X - t * vx, b.Y - t * vy) };
                using (LinearGradientBrush brilho = new LinearGradientBrush(a, b, Color.Transparent, Color.Transparent))
                {
                    ColorBlend mistura = new ColorBlend(3);
                    mistura.Colors = new Color[] { Color.FromArgb(0, FundoBrilho), Color.FromArgb(120, FundoBrilho),
                                                   Color.FromArgb(0, FundoBrilho) };
                    mistura.Positions = new float[] { 0f, 0.5f, 1f };
                    brilho.InterpolationColors = mistura;
                    brilho.WrapMode = WrapMode.TileFlipXY;
                    g.FillPolygon(brilho, area);
                }
            }
            catch { g.Clear(Color.White); }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            int w = ClientSize.Width, h = ClientSize.Height;
            PintarFundo(g, w, h);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
            int y = S(30);
            if (logo != null)
            {
                int lw = S(290);
                int lh = (int)Math.Round(lw * (double)logo.Height / logo.Width);
                int lx = (w - lw) / 2;
                float fx = (float)lw / logo.Width, fy = (float)lh / logo.Height;
                for (int i = 0; i + 1 < CorteLetras.Length; i++)
                {
                    int ordem = i < PosicaoMolecula ? i : i + 1;
                    int sx = CorteLetras[i], sl = CorteLetras[i + 1] - sx;
                    RectangleF destino = new RectangleF(lx + sx * fx, y - Pulo(ordem, lh), sl * fx, lh);
                    g.DrawImage(logo, destino, new RectangleF(sx, 0, sl, logo.Height), GraphicsUnit.Pixel);
                }
                if (molecula != null)
                {
                    float mx = lx + lw * MolX, my = y + lh * MolY - Pulo(PosicaoMolecula, lh), mw = lw * MolL, mh = lh * MolA;
                    double t = relogio.ElapsedMilliseconds / 1400.0 * 2 * Math.PI;
                    float escala = 1f + 0.05f * (float)(0.5 - 0.5 * Math.Cos(t));
                    float angulo = 4f * (float)Math.Sin(t / 2);
                    GraphicsState estado = g.Save();
                    g.TranslateTransform(mx + mw / 2, my + mh / 2);
                    g.RotateTransform(angulo);
                    g.ScaleTransform(escala, escala);
                    g.DrawImage(molecula, new RectangleF(-mw / 2, -mh / 2, mw, mh));
                    g.Restore(estado);
                }
                y += lh + S(12);
            }
            else
            {
                using (Font f = new Font("Segoe UI", 28f, FontStyle.Bold))
                using (SolidBrush b = new SolidBrush(Azul))
                {
                    SizeF sz = g.MeasureString("TabWon", f);
                    g.DrawString("TabWon", f, b, (w - sz.Width) / 2, y);
                    y += (int)sz.Height + S(8);
                }
            }
            using (SolidBrush cinza = new SolidBrush(Color.FromArgb(90, 90, 90)))
            using (SolidBrush cinzaClaro = new SolidBrush(Color.FromArgb(130, 130, 130)))
            using (SolidBrush azul = new SolidBrush(Azul))
            using (Pen linha = new Pen(Color.FromArgb(225, 225, 225)))
            using (Pen borda = new Pen(Color.FromArgb(200, 200, 200)))
            {
                SizeF s1 = g.MeasureString(Subtitulo, fonteSub);
                g.DrawString(Subtitulo, fonteSub, cinza, (w - s1.Width) / 2, y);
                y += (int)s1.Height + S(6);
                SizeF s2 = g.MeasureString(Aviso, fonteAviso);
                g.DrawString(Aviso, fonteAviso, cinzaClaro, (w - s2.Width) / 2, y);
                int yLinha = h - S(46);
                g.DrawLine(linha, S(20), yLinha, w - S(20), yLinha);
                string tempo = (relogio.ElapsedMilliseconds / 1000) + " s";
                SizeF st = g.MeasureString(tempo, fonteStatus);
                g.DrawString(tempo, fonteStatus, cinzaClaro, w - S(20) - st.Width, yLinha + S(9));
                RectangleF area = new RectangleF(S(20), yLinha + S(9), w - S(40) - st.Width - S(8), st.Height + S(2));
                using (StringFormat sf = new StringFormat(StringFormatFlags.NoWrap))
                {
                    sf.Trimming = StringTrimming.EllipsisCharacter;
                    g.DrawString(Status(), fonteStatus, azul, area, sf);
                }
                int alt = S(5);
                using (SolidBrush trilho = new SolidBrush(AzulClaro)) g.FillRectangle(trilho, 0, h - alt, w, alt);
                int seg = w / 3;
                g.FillRectangle(azul, fase - seg, h - alt, seg, alt);
                g.SmoothingMode = SmoothingMode.None;
                g.DrawRectangle(borda, 0, 0, w - 1, h - 1);
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            timer.Dispose();
            if (pronto != null) pronto.Dispose();
            if (logo != null) logo.Dispose();
            if (molecula != null) molecula.Dispose();
            fonteSub.Dispose(); fonteAviso.Dispose(); fonteStatus.Dispose();
            base.OnFormClosed(e);
        }
    }
}
