using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "dd_coddb", "dd_riga", "codditt")]
[Table("TTCICLI")]
public partial class TTCICLI
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// cod reparto
    /// </summary>
    public short dd_codrepa { get; set; }

    /// <summary>
    /// cod. centro di lavoro
    /// </summary>
    public short dd_codcent { get; set; }

    /// <summary>
    /// cod. distinta base
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string dd_coddb { get; set; } = null!;

    /// <summary>
    /// progr. riga
    /// </summary>
    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal dd_riga { get; set; }

    /// <summary>
    /// n. fase
    /// </summary>
    public short dd_fase { get; set; }

    /// <summary>
    /// tipo lavorazione
    /// </summary>
    public int dd_codlavo { get; set; }

    /// <summary>
    /// tempo di transito (attesa media di un lotto in coda) (non usato)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal dd_temptra { get; set; }

    /// <summary>
    /// tempo medio attrazzaggio di un lotto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal dd_tempatt { get; set; }

    /// <summary>
    /// tempo di esecuzione al pezzo/al kg
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal dd_tempese { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal dd_indfraz { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal dd_indsovr { get; set; }

    public short dd_livrecu { get; set; }

    /// <summary>
    /// n. di disegno tecnico o numero di programma PLC
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? dd_disegno { get; set; }

    /// <summary>
    /// data inizio valiità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime dd_dtinval { get; set; }

    /// <summary>
    /// Data fine validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime dd_dtfival { get; set; }

    /// <summary>
    /// Tempo attrezz. m.o. (non usato)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal dd_tempattmo { get; set; }

    /// <summary>
    /// Tempo esecuz. m.o. (non usato)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal dd_tempesemo { get; set; }

    /// <summary>
    /// note
    /// </summary>
    [Unicode(false)]
    public string? dd_note { get; set; }

    /// <summary>
    /// opzione per n. commessa (0=sempre)
    /// </summary>
    public int dd_commeca { get; set; }

    /// <summary>
    /// Solo per gli articoli (per opzioni /varianti)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string dd_filtart { get; set; } = null!;

    /// <summary>
    /// Solo per gli articoli padre finale (per varianti a propagzione)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string dd_filtart2 { get; set; } = null!;

    public int? dd_coclie { get; set; }

    /// <summary>
    /// relazione con fase successiva (FI=finish to start: fine-inizio)
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string dd_relazsuc { get; set; } = null!;

    /// <summary>
    /// tipo di lav. S=terzista N=interna, E=esterna a fasi I=interna a fasi
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string dd_terzista { get; set; } = null!;

    [Column(TypeName = "decimal(24, 6)")]
    public decimal dd_costopz { get; set; }

    public int? dd_codterz { get; set; }

    public int dd_lottoin { get; set; }

    public int dd_lottofi { get; set; }

    /// <summary>
    /// Per qta di prodotto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal dd_perqta { get; set; }

    /// <summary>
    /// Unità di lavoro
    /// </summary>
    public short dd_unlav { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? dd_deslavo { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? dd_descent { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? dd_descommeca { get; set; }

    /// <summary>
    /// Cod. Mag. ass. al centro (tb_magterz di tabcent)
    /// </summary>
    public short dd_magcent { get; set; }

    /// <summary>
    /// Mag. di transito (= di destin. al termine della fase)
    /// </summary>
    public short dd_magtran { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? dd_desmagcent { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? dd_desmagtran { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? dd_desfase { get; set; }
}
