using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Table("TTSTAVLAVP")]
public partial class TTSTAVLAVP
{
    public int instid { get; set; }

    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// n. progressivo automatico
    /// </summary>
    [Key]
    public int lce_prograut { get; set; }

    /// <summary>
    /// n. progressivo attribuito (non usato)
    /// </summary>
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
    /// tempo  effettivo (ricavato o inputato da utente)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lce_tempese { get; set; }

    /// <summary>
    /// tempo previsto su ordine di prod
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lce_tempop { get; set; }

    /// <summary>
    /// tempo previsto sucicli (da distinta base)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lce_tempcicli { get; set; }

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
    /// Quantità effettiva lavorata buona
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lce_qtaesdav { get; set; }

    /// <summary>
    /// Quantità scartata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lce_qtascart { get; set; }

    /// <summary>
    /// Quantità prev su ordine di prod.
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lce_qtaop { get; set; }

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

    public short lce_unlav { get; set; }

    /// <summary>
    /// cod. operaio
    /// </summary>
    public short lce_codcope { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string lce_stato { get; set; } = null!;

    /// <summary>
    /// un.mis pr.
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? lce_ump { get; set; }

    /// <summary>
    /// causale sospensione 0=niente  1= fine turno 2=cambio lavoro 3=fine lotto/sottolotto 4=fermo macchina per guasto 5=manca mat. 6=manca info 7=manca energia 8=sindacali 9=pausa panino 10=salute/permessi ecc
    /// </summary>
    public short lce_causosp { get; set; }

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
    /// data del carico di produzione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? lce_datcar { get; set; }

    /// <summary>
    /// tempo 1
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lce_temp1 { get; set; }

    /// <summary>
    /// tempo 2
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lce_temp2 { get; set; }

    /// <summary>
    /// tempo 3
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lce_temp3 { get; set; }

    /// <summary>
    /// tempo 3
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lce_temp4 { get; set; }

    /// <summary>
    /// tempo 3
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lce_temp5 { get; set; }

    /// <summary>
    /// tempo 3
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lce_temp6 { get; set; }

    /// <summary>
    /// tempo 3
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lce_temp7 { get; set; }

    /// <summary>
    /// tempo 3
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lce_temp8 { get; set; }

    /// <summary>
    /// tempo 3
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lce_temp9 { get; set; }

    /// <summary>
    /// tempo 3
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lce_temp10 { get; set; }

    /// <summary>
    /// tempo 3
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lce_temp11 { get; set; }

    /// <summary>
    /// tempo 3
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lce_temp12 { get; set; }

    /// <summary>
    /// tempo 3
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lce_temp13 { get; set; }

    /// <summary>
    /// tempo 3
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lce_temp14 { get; set; }

    /// <summary>
    /// tempo 3
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lce_temp15 { get; set; }

    /// <summary>
    /// delta tempo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lce_delta { get; set; }

    /// <summary>
    /// tempo orologio (sistema ril. cartellini)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lce_tempoorol { get; set; }

    /// <summary>
    /// data della lavorazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? lce_datalav { get; set; }

    /// <summary>
    /// delta tempo risp. al tempo orologio
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lce_deltaorol { get; set; }

    /// <summary>
    /// cod. operaio a supporto (...)
    /// </summary>
    public short lce_codcopesup { get; set; }

    /// <summary>
    /// valore effettivo costo lavoraz.
    /// </summary>
    [Column(TypeName = "money")]
    public decimal lce_valeff { get; set; }

    /// <summary>
    /// valore previsto costo lavoraz. (da ord.prod.)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal lce_valop { get; set; }

    /// <summary>
    /// tempo uomo effettivo (ricavato o inputato da utente)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lce_tempeseu { get; set; }

    /// <summary>
    /// n. operai per tempo effettivo
    /// </summary>
    public short lce_operese { get; set; }

    /// <summary>
    /// Inserito da gestione manuale tempi
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string lce_manuale { get; set; } = null!;

    /// <summary>
    /// tempo uomo previsto su cicli (da distinta base)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lce_tempcicliu { get; set; }

    /// <summary>
    /// n. operai previsto per cicli (da distinta base)
    /// </summary>
    public short lce_opercicli { get; set; }
}
