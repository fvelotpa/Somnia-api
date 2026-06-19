using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "mf_progr")]
[Table("movf24")]
public partial class movf24
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// numero progressivo
    /// </summary>
    [Key]
    public int mf_progr { get; set; }

    /// <summary>
    /// Anno
    /// </summary>
    public short mf_anno { get; set; }

    /// <summary>
    /// Mese
    /// </summary>
    public short mf_mese { get; set; }

    /// <summary>
    /// Numero progressivo nel mese
    /// </summary>
    public int mf_num { get; set; }

    /// <summary>
    /// sezione di appartenenza: E = erario, I = inps, R= regioni, L = ici e locali, N = inail sez 1, P = inail sez 2 A=accise
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mf_sezione { get; set; } = null!;

    /// <summary>
    /// riga del tributo all&apos;interno di ogni sezione
    /// </summary>
    public short mf_riga { get; set; }

    /// <summary>
    /// codice tributo
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string mf_codtrib { get; set; } = null!;

    /// <summary>
    /// importo a debito/credito (negativi = credito)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mf_importo { get; set; }

    /// <summary>
    /// rateazione
    /// </summary>
    [StringLength(6)]
    [Unicode(false)]
    public string mf_rate { get; set; } = null!;

    /// <summary>
    /// anno di riferimento
    /// </summary>
    public short mf_annorif { get; set; }

    /// <summary>
    /// periodo di riferimento da  (anche mese/ANNO RIF. PER ACCISE)
    /// </summary>
    [StringLength(6)]
    [Unicode(false)]
    public string mf_periododa { get; set; } = null!;

    /// <summary>
    /// periodo di riferimento a
    /// </summary>
    [StringLength(6)]
    [Unicode(false)]
    public string mf_periodoa { get; set; } = null!;

    /// <summary>
    /// sede inps / inail / altri assicurativi
    /// </summary>
    [StringLength(6)]
    [Unicode(false)]
    public string mf_sede { get; set; } = null!;

    /// <summary>
    /// codice ente/ comune per ici o altri assicurativi, cod regione per regioni
    /// </summary>
    [StringLength(6)]
    [Unicode(false)]
    public string mf_ente { get; set; } = null!;

    /// <summary>
    /// codice ufficio
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string mf_ufficio { get; set; } = null!;

    /// <summary>
    /// codice atto per erario / matricola per inps / posiz assicurativa per inail e altri prev
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string mf_matr { get; set; } = null!;

    /// <summary>
    /// detrazione ICI prima casa
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mf_detrici { get; set; }

    /// <summary>
    /// posizione assicurativa inail - CC
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string mf_inailcc { get; set; } = null!;

    /// <summary>
    /// posizione assicurativa inail - numero di riferimento
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string mf_inailnum { get; set; } = null!;

    /// <summary>
    /// posizione assicurativa inail - causale
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mf_inailcaus { get; set; } = null!;

    /// <summary>
    /// ici Ravv
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mf_icirav { get; set; } = null!;

    /// <summary>
    /// ici immobile variato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mf_icivar { get; set; } = null!;

    /// <summary>
    /// ici acconto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mf_iciacc { get; set; } = null!;

    /// <summary>
    /// ici saldo
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mf_icisald { get; set; } = null!;

    /// <summary>
    /// ici numero di immobili
    /// </summary>
    public short mf_iciimm { get; set; }

    /// <summary>
    /// note di riga
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string mf_note { get; set; } = null!;

    /// <summary>
    /// accise : ente (da qui non gestiti per ora...)
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string mf_accente { get; set; } = null!;

    /// <summary>
    /// accise : provincia
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string mf_accprov { get; set; } = null!;

    /// <summary>
    /// accise : identificativo
    /// </summary>
    [StringLength(14)]
    [Unicode(false)]
    public string mf_accid { get; set; } = null!;

    [ForeignKey("mf_mese, mf_anno, mf_num, codditt")]
    [InverseProperty("movf24s")]
    public virtual testf24 testf24 { get; set; } = null!;
}
