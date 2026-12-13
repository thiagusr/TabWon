// TabWonDBC — conversor de arquivos .dbc do DATASUS para Apache Parquet
// Copyright (C) 2026 Thiago Rodrigues (thiagusr)
//
// Este programa é software livre: você pode redistribuí-lo e/ou modificá-lo sob os termos
// da Licença Pública Geral GNU (GNU GPL), versão 3, publicada pela Free Software Foundation.
//
// Este programa é distribuído na esperança de que seja útil, mas SEM NENHUMA GARANTIA,
// nem mesmo a garantia implícita de COMERCIALIZAÇÃO ou de ADEQUAÇÃO A UM FIM ESPECÍFICO.
// Veja a GNU GPL para mais detalhes. Uma cópia dela acompanha este programa no arquivo
// LICENSE; se não, veja <https://www.gnu.org/licenses/>.
//
// Termo adicional (GPL-3.0, seção 7, alínea b): este aviso, com o nome do programa original
// (TabWonDBC) e de seu autor (Thiago Rodrigues - thiagusr), deve ser mantido em todas as cópias e
// versões modificadas deste código-fonte. Veja o arquivo AVISO.md.
//
// SPDX-License-Identifier: GPL-3.0-only

using System;
using System.IO;
using System.IO.Compression;
using K4os.Compression.LZ4;
using Snappier;
using ZstdSharp;

namespace TabWonDBC
{
    /// <summary>
    /// Compressão das páginas do Parquet. O codec e o nível valem para o processo inteiro
    /// (todas as colunas e todos os arquivos de um lote) e são definidos uma vez, na linha de comando.
    ///   zstd    -> ZSTD (padrão, nível 3; níveis 1 a 22)
    ///   snappy  -> SNAPPY (sem níveis; era o único codec até a versão 2.2)
    ///   lz4     -> LZ4_RAW (sem níveis)
    ///   gzip    -> GZIP (níveis 1, 6 ou 9: rápido, padrão ou máximo)
    ///   brotli  -> BROTLI (níveis 0 a 11)
    /// </summary>
    internal static class Compressao
    {
        public const int CodecSnappy = 1, CodecGzip = 2, CodecBrotli = 4, CodecZstd = 6, CodecLz4Raw = 7;

        public static int Codec { get; private set; } = CodecZstd;
        public static int Nivel { get; private set; } = 3;

        [ThreadStatic] private static Compressor _zstd;
        [ThreadStatic] private static int _zstdNivel;

        /// <summary>Nome do codec para mensagens e para o metadado "created_by".</summary>
        public static string Descricao => Codec switch
        {
            CodecSnappy => "snappy",
            CodecLz4Raw => "lz4",
            CodecGzip => $"gzip {Nivel}",
            CodecBrotli => $"brotli {Nivel}",
            _ => $"zstd {Nivel}",
        };

        /// <summary>
        /// Define o codec ("zstd", "snappy", "lz4", "gzip" ou "brotli") e o nível
        /// (null = nível padrão do codec). Lança ArgumentException se a combinação não for válida.
        /// </summary>
        public static void Definir(string nome, int? nivel)
        {
            switch ((nome ?? "zstd").Trim().ToLowerInvariant())
            {
                case "zstd": case "zstandard":
                    int z = nivel ?? 3;
                    if (z < 1 || z > 22) throw new ArgumentException("nível do zstd deve ser de 1 a 22");
                    Codec = CodecZstd; Nivel = z; break;
                case "snappy":
                    Codec = CodecSnappy; Nivel = 0; break;
                case "lz4": case "lz4_raw": case "lz4raw":
                    Codec = CodecLz4Raw; Nivel = 0; break;
                case "gzip":
                    int g = nivel ?? 6;
                    if (g != 1 && g != 6 && g != 9) throw new ArgumentException("nível do gzip deve ser 1, 6 ou 9");
                    Codec = CodecGzip; Nivel = g; break;
                case "brotli":
                    int b = nivel ?? 5;
                    if (b < 0 || b > 11) throw new ArgumentException("nível do brotli deve ser de 0 a 11");
                    Codec = CodecBrotli; Nivel = b; break;
                default:
                    throw new ArgumentException($"compressão desconhecida: {nome} (use zstd, snappy, lz4, gzip ou brotli)");
            }
        }

        /// <summary>Tamanho máximo que o resultado comprimido de <paramref name="n"/> bytes pode ter.</summary>
        public static int Limite(int n) => Codec switch
        {
            CodecSnappy => Snappy.GetMaxCompressedLength(n),
            CodecLz4Raw => LZ4Codec.MaximumOutputSize(n),
            CodecBrotli => BrotliEncoder.GetMaxCompressedLength(n),
            CodecGzip => n + (n >> 3) + 1024,
            _ => Compressor.GetCompressBound(n),
        };

        /// <summary>Comprime <paramref name="origem"/> em <paramref name="destino"/> (com pelo menos Limite bytes) e devolve o tamanho.</summary>
        public static int Comprimir(ReadOnlySpan<byte> origem, byte[] destino)
        {
            switch (Codec)
            {
                case CodecSnappy:
                    return Snappy.Compress(origem, destino);
                case CodecLz4Raw:
                    {
                        int n = LZ4Codec.Encode(origem, destino.AsSpan(), LZ4Level.L00_FAST);
                        if (n < 0) throw new InvalidOperationException("falha na compressão LZ4");
                        return n;
                    }
                case CodecBrotli:
                    if (!BrotliEncoder.TryCompress(origem, destino, out int nb, Nivel, 22))
                        throw new InvalidOperationException("falha na compressão Brotli");
                    return nb;
                case CodecGzip:
                    {
                        var nivel = Nivel switch
                        {
                            1 => CompressionLevel.Fastest,
                            9 => CompressionLevel.SmallestSize,
                            _ => CompressionLevel.Optimal,
                        };
                        using var ms = new MemoryStream(destino, 0, destino.Length, true);
                        using (var gz = new GZipStream(ms, nivel, true)) gz.Write(origem);
                        return checked((int)ms.Position);
                    }
                default:
                    if (_zstd == null || _zstdNivel != Nivel)
                    {
                        _zstd?.Dispose();
                        _zstd = new Compressor(Nivel);
                        _zstdNivel = Nivel;
                    }
                    return _zstd.Wrap(origem, destino);
            }
        }
    }
}
