using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Lavorazioni eseguite
/// </summary>
[PrimaryKey("codditt", "lce_progr")]
[Table("avlavp")]
public partial class avlavp
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// n. progressivo attribuito
    /// </summary>
    [Key]
    public int lce_progr { get; set; }

    /// <summary>
    /// tipo rk movmag/lavcent generato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string lce_tipork { get; set; } = null!;

    /// <summary>
    /// anno movmag/lavcent generato
    /// </summary>
    public short lce_anno { get; set; }

    /// <summary>
    /// serie docum.  movmag/lavcent generato
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string lce_serie { get; set; } = null!;

    /// <summary>
    /// n. doc. di lav.  movmag/lavcent generato
    /// </summary>
    public int lce_numdoc { get; set; }

    /// <summary>
    /// riga movmag
    /// </summary>
    public int lce_riga { get; set; }

    /// <summary>
    /// riga progressivo  lavcent generato
    /// </summary>
    public int lce_rigaa { get; set; }

    /// <summary>
    /// barcode letto (identif. di attivit)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? lce_barcode { get; set; }

    /// <summary>
    /// tipo rif. ordine di lav. (attivit)(H sempre)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? lce_ortipo { get; set; }

    /// <summary>
    /// anno rif. ordine di lav. (attivit)
    /// </summary>
    public short lce_oranno { get; set; }

    /// <summary>
    /// serie rif. ordine di lav. (attivit)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? lce_orserie { get; set; }

    /// <summary>
    /// num. rif. ordine di lav. (attivit)
    /// </summary>
    public int lce_ornum { get; set; }

    /// <summary>
    /// riga rif. ordine di lav. (attivit)
    /// </summary>
    public int lce_orriga { get; set; }

    /// <summary>
    /// fase rif. ordine di lav. (attivit)
    /// </summary>
    public short lce_orfase { get; set; }

    /// <summary>
    /// cod. articolo prodotto
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string lce_codart { get; set; } = null!;

    /// <summary>
    /// cod. tipo lavorazione
    /// </summary>
    public short lce_codlavo { get; set; }

    /// <summary>
    /// attrezzaggio ? S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string lce_flattrezz { get; set; } = null!;

    /// <summary>
    /// data/ora inizio
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? lce_start { get; set; }

    /// <summary>
    /// data/ora fine lavor.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? lce_stop { get; set; }

    /// <summary>
    /// tempo  effettivo (ricavato o inputato da utente)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lce_tempese { get; set; }

    /// <summary>
    /// tempo totale di esecuzione disimpegnato su ordine
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lce_tempesees { get; set; }

    /// <summary>
    /// flag eseguito totalmente (S) o in conto (C)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string lce_flevas { get; set; } = null!;

    /// <summary>
    /// codice centro che ha eseguito la lav.
    /// </summary>
    public short lce_codcent { get; set; }

    /// <summary>
    /// Quantità effettiva lavorata buona (da versare)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lce_qtaesdav { get; set; }

    /// <summary>
    /// Quantità effettiva lavorata + scartati
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lce_qtaes { get; set; }

    /// <summary>
    /// Quantità scartata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lce_qtascart { get; set; }

    /// <summary>
    /// Commessa
    /// </summary>
    public int lce_commeca { get; set; }

    /// <summary>
    /// Sottocommessa
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string lce_subcommeca { get; set; } = null!;

    /// <summary>
    /// Note su riga
    /// </summary>
    [Unicode(false)]
    public string? lce_note { get; set; }

    /// <summary>
    /// Unità di lavoro
    /// </summary>
    public short lce_unlav { get; set; }

    /// <summary>
    /// cod. operaio
    /// </summary>
    public short lce_codcope { get; set; }

    /// <summary>
    /// stato A=avviato C=completato V=versato S=sospeso (chiuso con sospendsione)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string lce_stato { get; set; } = null!;

    /// <summary>
    /// fase finale ? S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string lce_flfinale { get; set; } = null!;

    /// <summary>
    /// descr. articolo (unbound)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? lce_desart { get; set; }

    /// <summary>
    /// descr. lavor.
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? lce_deslavo { get; set; }

    /// <summary>
    /// descr. commessa
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? lce_descomm { get; set; }

    /// <summary>
    /// descr. operaio
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? lce_descope { get; set; }

    /// <summary>
    /// descr. centro di lavoro
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? lce_descent { get; set; }

    /// <summary>
    /// Quantità versata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lce_qtavers { get; set; }

    /// <summary>
    /// tempo  versato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lce_tempvers { get; set; }

    /// <summary>
    /// descr.sottoommessa
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? lce_dessubc { get; set; }

    /// <summary>
    /// un.mis pr.
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? lce_ump { get; set; }

    /// <summary>
    /// Quantità residua di attivit, detratte altre righe di avlavp completate relatie alla stessa riga
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lce_qtaresi { get; set; }

    /// <summary>
    /// modifica ai materiali utilizzati ? S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string lce_modmat { get; set; } = null!;

    /// <summary>
    /// causale sospensione 0=niente  1= fine turno 2=cambio lavoro 3=fine lotto/sottolotto 4=fermo macchina per guasto 5=manca mat. 6=manca info 7=manca energia 8=sindacali 9=pausa panino 10=salute/permessi ecc
    /// </summary>
    public short lce_causosp { get; set; }

    /// <summary>
    /// cod. operaio a supporto (...)
    /// </summary>
    public short lce_codcopesup { get; set; }

    /// <summary>
    /// n. progressivo per il collegamento di più attività avviaten in contemporanea. Contiene lce_progr dell&apos;attività principale
    /// </summary>
    public int lce_progrgrup { get; set; }

    /// <summary>
    /// data/ora ultima modifica
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? lce_ultagg { get; set; }

    /// <summary>
    /// Inserito da gestione manuale tempi
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string lce_manuale { get; set; } = null!;

    /// <summary>
    /// Ripartizione tempi eseguita
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string lce_ripartita { get; set; } = null!;

    /// <summary>
    /// tempo  effettivo uomo (ricavato o inputato da utente)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lce_tempeseu { get; set; }

    /// <summary>
    /// n. operai per tempo effettivo
    /// </summary>
    public short lce_operese { get; set; }

    /// <summary>
    /// Percentuale ripartita tempo effettivo uomo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lce_perceseu { get; set; }

    /// <summary>
    /// Percentuale ripartita tempo effettivo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lce_percese { get; set; }

    /// <summary>
    /// tempo totale di esecuzione uomo disimpegnato su ordine
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lce_tempeseesu { get; set; }
}
