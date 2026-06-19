using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "lce_riga", "lce_rigaa")]
[Table("MMLAVCE")]
[Index("lce_codart", Name = "MMLAVCE_keyter")]
public partial class MMLAVCE
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// riga movmag (o zero se agg. solo a testmag)
    /// </summary>
    [Key]
    public int lce_riga { get; set; }

    /// <summary>
    /// riga progressivo
    /// </summary>
    [Key]
    public int lce_rigaa { get; set; }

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
    /// cod. articolo prodotto (per quando manca riga movmag)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string lce_codart { get; set; } = null!;

    /// <summary>
    /// cod. tipo lavorazione
    /// </summary>
    public short lce_codlavo { get; set; }

    /// <summary>
    /// tempo totale di attrzzaggio effettivo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lce_tempatte { get; set; }

    /// <summary>
    /// tempo totale di esecuzione effettivo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lce_tempese { get; set; }

    /// <summary>
    /// tempo totale di attrzzaggio disimpegnato su ordine
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lce_tempattees { get; set; }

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
    /// Quantità effettiva lavorata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lce_qtaes { get; set; }

    /// <summary>
    /// Quantità scartata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lce_qtascart { get; set; }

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
    /// Valore della lavorazione
    /// </summary>
    [Column(TypeName = "money")]
    public decimal lce_valore { get; set; }

    /// <summary>
    /// Valore della manodopera
    /// </summary>
    [Column(TypeName = "money")]
    public decimal lce_valmo { get; set; }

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
    /// Cod. controp.
    /// </summary>
    public short lce_controp { get; set; }

    /// <summary>
    /// Conto Controp.
    /// </summary>
    public int lce_contocontr { get; set; }

    /// <summary>
    /// Cod. centro C.A.
    /// </summary>
    public short lce_codcena { get; set; }

    /// <summary>
    /// Cod. linea CA
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string lce_codcfam { get; set; } = null!;

    /// <summary>
    /// Rif. al record G
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string lce_gtipork { get; set; } = null!;

    /// <summary>
    /// Rif. al record G
    /// </summary>
    public short lce_ganno { get; set; }

    /// <summary>
    /// Rif. al record G
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string lce_gserie { get; set; } = null!;

    /// <summary>
    /// Rif. al record G
    /// </summary>
    public int lce_gnumdoc { get; set; }

    /// <summary>
    /// Rif. al record G
    /// </summary>
    public int lce_griga { get; set; }

    /// <summary>
    /// Rif. al record G
    /// </summary>
    public int lce_grigaa { get; set; }

    /// <summary>
    /// Qta. buona considerata nei T
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lce_grqtaeva { get; set; }

    /// <summary>
    /// Qta. scartata considerata nei T
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lce_grqtaevasca { get; set; }

    /// <summary>
    /// Tempo att. considerato nei T
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lce_grtatteva { get; set; }

    /// <summary>
    /// Tempo esec. considerato nei T
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lce_grteseeva { get; set; }

    /// <summary>
    /// Flag considerato totalmente (S) o in conto (C)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string lce_grflevas { get; set; } = null!;

    /// <summary>
    /// Costo macchina orario
    /// </summary>
    [Column(TypeName = "money")]
    public decimal lce_cmacora { get; set; }

    /// <summary>
    /// Costo manodopera orarrio
    /// </summary>
    [Column(TypeName = "money")]
    public decimal lce_pagaora { get; set; }

    /// <summary>
    /// Note su riga
    /// </summary>
    [Unicode(false)]
    public string? lce_note { get; set; }

    /// <summary>
    /// costo orario manodopera attrezzaggio (std)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal lce_pagaoratt { get; set; }

    /// <summary>
    /// costo orario macchina attrezzaggio (std)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal lce_cmacoratt { get; set; }

    /// <summary>
    /// Controllato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string lce_flelab { get; set; } = null!;

    /// <summary>
    /// Da controllare
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string lce_flcom { get; set; } = null!;

    /// <summary>
    /// Unità di lavoro
    /// </summary>
    public short lce_unlav { get; set; }

    /// <summary>
    /// cod. operaio
    /// </summary>
    public short lce_codcope { get; set; }

    /// <summary>
    /// Valore della lavorazione in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal lce_valorev { get; set; }

    /// <summary>
    /// Id del task di commessa
    /// </summary>
    public int lce_pmtaskid { get; set; }

    /// <summary>
    /// Saldo task commessa C/S
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string lce_pmsalcon { get; set; } = null!;

    /// <summary>
    /// Qta disimpegnata su commessa (lavoro)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lce_pmqtadis { get; set; }

    /// <summary>
    /// Valore disimpegno su commessa
    /// </summary>
    [Column(TypeName = "money")]
    public decimal lce_pmvaldis { get; set; }

    /// <summary>
    /// Qta disimpegnata su commessa da
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lce_pmqtadisda { get; set; }

    /// <summary>
    /// Valore disimpegno su commessa da
    /// </summary>
    [Column(TypeName = "money")]
    public decimal lce_pmvaldisda { get; set; }

    /// <summary>
    /// Qta residua  su commessa prima di ..
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lce_pmqtares { get; set; }

    /// <summary>
    /// Valore residuo su commessa prima di ..
    /// </summary>
    [Column(TypeName = "money")]
    public decimal lce_pmvalres { get; set; }

    /// <summary>
    /// Qta residua  su commessadopo di ..
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lce_pmqtarim { get; set; }

    /// <summary>
    /// Valore residuo su commessa dopo di ..
    /// </summary>
    [Column(TypeName = "money")]
    public decimal lce_pmvalrim { get; set; }

    /// <summary>
    /// descr. task (unbound)
    /// </summary>
    [StringLength(80)]
    [Unicode(false)]
    public string? lce_destask { get; set; }

    /// <summary>
    /// flag se preventivi a livello di gruppo (S/N/F=figlio di prev di gr.)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string lce_prevgrup { get; set; } = null!;

    /// <summary>
    /// tipo gest costi : 1=solo pianif 2=solo costo 3=costo e qta 4=costo e lavoro 5=costo,qta e lavoro
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string lce_gestcost { get; set; } = null!;

    /// <summary>
    /// Qta disimpegnata su commessa (qta vera)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lce_pmqtadisq { get; set; }

    /// <summary>
    /// Qta disimpegnata su commessa da (qta vera)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lce_pmqtadisqda { get; set; }

    /// <summary>
    /// Qta residua  su commessa prima di .. (qta vera)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lce_pmqtaresq { get; set; }

    /// <summary>
    /// Qta residua  su commessadopo di .. (qta vera)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lce_pmqtarimq { get; set; }

    /// <summary>
    /// quantità disimpegnata sull&apos;ordine
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lce_qtadisimp { get; set; }

    /// <summary>
    /// data ora ult. agg. del record
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime lce_ultagg { get; set; }

    /// <summary>
    /// tempo totale uomo di attrezzaggio effettivo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lce_tempatteu { get; set; }

    /// <summary>
    /// n. operai per attrezzaggio effettivo
    /// </summary>
    public short lce_operatte { get; set; }

    /// <summary>
    /// tempo totale uomo di esecuzione effettivo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lce_tempeseu { get; set; }

    /// <summary>
    /// n. operai per esecuzione effettivo
    /// </summary>
    public short lce_operese { get; set; }
}
