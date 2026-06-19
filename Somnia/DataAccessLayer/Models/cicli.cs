using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Cicli di lavorazione
/// </summary>
[PrimaryKey("dd_coddb", "dd_riga", "codditt")]
[Table("cicli")]
public partial class cicli
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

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
    public short dd_codlavo { get; set; }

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
    [StringLength(250)]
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
    /// Tipo lav. S=terzista N=interna, E=esterna a fasi I=interna a fasi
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

    /// <summary>
    /// Cod. Mag. ass. al centro (tb_magterz di tabcent)
    /// </summary>
    public short dd_magcent { get; set; }

    /// <summary>
    /// Mag. di transito (= di destin. al termine della fase)
    /// </summary>
    public short dd_magtran { get; set; }

    /// <summary>
    /// Cod. Funzione (restituisce true/false) per validità legame nella configurazione (sostituisce ciclicas) --&gt; CONFPROC
    /// </summary>
    public int dd_fvallegame { get; set; }

    /// <summary>
    /// Cod. Funzione (restituisce stringa) per la descrizione del campo note della fase (dd_note) --&gt; CONFPROC
    /// </summary>
    public int dd_fdesnote { get; set; }

    /// <summary>
    /// Cod. Funzione (restituisce double) per il tempo attrezz. (sost. dd_tempatt HH,DDDD) --&gt; CONFPROC
    /// </summary>
    public int dd_ftempatt { get; set; }

    /// <summary>
    /// Cod. Funzione (restituisce double) per il tempo esecuzione. (sost. dd_tempese HH,DDDD) --&gt; CONFPROC
    /// </summary>
    public int dd_ftempese { get; set; }

    /// <summary>
    /// Aggiorna riga (CP2)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string dd_aggcp2 { get; set; } = null!;

    /// <summary>
    /// Valido dalla versione
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string dd_davers { get; set; } = null!;

    /// <summary>
    /// Valido fino alla versione
    /// </summary>
    [StringLength(10)]
    [Unicode(false)]
    public string dd_avers { get; set; } = null!;

    /// <summary>
    /// Istruzioni della lavorazione
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? dd_istrlavo { get; set; }

    /// <summary>
    /// Istruzioni per l&apos;attrezzaggio
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? dd_istrattr { get; set; }

    /// <summary>
    /// tempo medio uomo attrezzaggio di un lotto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal dd_tempattu { get; set; }

    /// <summary>
    /// n. operai per attrezzaggio di un lotto
    /// </summary>
    public short dd_operatt { get; set; }

    /// <summary>
    /// tempo uomo di esecuzione al pezzo/al kg
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal dd_tempeseu { get; set; }

    /// <summary>
    /// n. operai per esecuzione al pezzo/al kg
    /// </summary>
    public short dd_operese { get; set; }
}
