using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Budget CA, righe istanza
/// </summary>
[Table("cabudget")]
[Index("bu_mese", Name = "cabudget_keycin")]
[Index("bu_codcfam", Name = "cabudget_keyqua")]
[Index("bu_commeca", Name = "cabudget_keysec")]
[Index("bu_escomp", Name = "cabudget_keysei")]
[Index("bu_codcena", Name = "cabudget_keyter")]
public partial class cabudget
{
    /// <summary>
    /// (DIM)
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// progressivo (contatore ) TSCEC
    /// </summary>
    [Key]
    public int bu_progr { get; set; }

    /// <summary>
    /// cod gruppo aziende
    /// </summary>
    public short bu_codgrua { get; set; }

    /// <summary>
    /// Tipo Budget ecc. (altre prevedere...) D=divisione, S=stab-fil  K=cliente A=articolo X =altro Y=azienda Z=cod. aggregaz. budget
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string bu_tipork { get; set; } = null!;

    /// <summary>
    /// Cod. aggregaz. budget (tabdica)
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string bu_coddica { get; set; } = null!;

    /// <summary>
    /// tipologia di centro di costo (come in testata)
    /// </summary>
    public short bu_codtcdc { get; set; }

    /// <summary>
    /// esercizio di gruppo
    /// </summary>
    public short bu_escompg { get; set; }

    /// <summary>
    /// n. revisione (0=base)
    /// </summary>
    public short bu_rev { get; set; }

    /// <summary>
    /// Riga (anche ins. tra una riga e l&apos;altra...) (di caschebud)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal bu_riga { get; set; }

    /// <summary>
    /// Esercizio
    /// </summary>
    public short bu_escomp { get; set; }

    /// <summary>
    /// anno defin del budget
    /// </summary>
    public short bu_anno { get; set; }

    /// <summary>
    /// mese di definiz. del budget (per il 1.o trimestre è 3)
    /// </summary>
    public short bu_mese { get; set; }

    /// <summary>
    /// Voce aggregaz. budget (tabdicv)
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string bu_coddicv { get; set; } = null!;

    /// <summary>
    /// Commessa
    /// </summary>
    public int bu_commeca { get; set; }

    /// <summary>
    /// cod. wbs (DIM)
    /// </summary>
    public int bu_idwbs { get; set; }

    /// <summary>
    ///             (non più gestito)
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string bu_subcommeca { get; set; } = null!;

    /// <summary>
    /// Cod. Centro
    /// </summary>
    public short bu_codcena { get; set; }

    /// <summary>
    /// cod. divisione (DIM)
    /// </summary>
    public short bu_coddivi { get; set; }

    /// <summary>
    /// Codice stabilimento/fil/negozio (DIM)
    /// </summary>
    public int bu_codstab { get; set; }

    /// <summary>
    /// Cod. Linea/prodotto (DIM
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string bu_codcfam { get; set; } = null!;

    /// <summary>
    /// Cod. Cliente (commessa) (per ditta) (dimensione cliente, non nec. da commessa)
    /// </summary>
    public int bu_codcli { get; set; }

    /// <summary>
    /// Cod. prodotto/articolo (DIM)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string bu_codart { get; set; } = null!;

    /// <summary>
    /// fase prodotto/articolo (DIM sub a sopra)
    /// </summary>
    public short bu_fase { get; set; }

    /// <summary>
    /// tipo voce : I=inputato R=ribaltato, input , da centri/altro   T=Totale   ;V=Sola Visualizzazione   ; F=Calcolata da formula
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string bu_tipovoc { get; set; } = null!;

    /// <summary>
    /// cod. driver per raggrupp.per ribaltam.  in uscita (per ragruppare  i costi della riga ad altre righe) (driverSorg)
    /// </summary>
    [StringLength(9)]
    [Unicode(false)]
    public string bu_coddriv { get; set; } = null!;

    /// <summary>
    /// Valore preventivo costo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal bu_val { get; set; }

    /// <summary>
    /// Quantità preventivo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal bu_qta { get; set; }

    /// <summary>
    /// Valore Consuntivo costo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal bu_valcon { get; set; }

    /// <summary>
    /// Quantità consuntivo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal bu_qtacon { get; set; }

    /// <summary>
    /// Note riga commessa
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? bu_note { get; set; }

    /// <summary>
    /// data/ora ultimo calcolo formule per budget  (da bncxriba e bncxbudg)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? bu_dtoracalfp { get; set; }

    /// <summary>
    /// data/ora ultimo calcolo formule per consuntivo (da bncxriba)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? bu_dtoracalfc { get; set; }

    /// <summary>
    /// data/ora ultimo calcolo ribaltamenti per budget  (da bncxriba)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? bu_dtoracalrp { get; set; }

    /// <summary>
    /// data/ora ultimo calcolo ribaltamenti per consuntivo  (da bncxriba)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? bu_dtoracalrc { get; set; }

    /// <summary>
    /// data/ora ultimo calcolo consuntivo per mesi (da bncxstbu)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? bu_dtoracalcons { get; set; }
}
