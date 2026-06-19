using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "codditt", "rtp_prograut")]
[Table("TTPESSCO")]
public partial class TTPESSCO
{
    [Key]
    public int instid { get; set; }

    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// progr. automatico per la elab. di stampa
    /// </summary>
    [Key]
    public int rtp_prograut { get; set; }

    /// <summary>
    /// progressivo di pagcomp/ritenut
    /// </summary>
    public int rtp_progr { get; set; }

    /// <summary>
    /// Cod. conto percipiente (d7percip.pe_7codperc) da ritenut
    /// </summary>
    public int rtp_conto { get; set; }

    /// <summary>
    /// tipo assogg.
    /// </summary>
    public short rtp_codtpco { get; set; }

    /// <summary>
    /// NT=notula FT = fattura (NA=nota accredito non a storno fattura; per ora trattato come FT con imprti negativi)
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string? rtp_tipodoc { get; set; }

    /// <summary>
    /// data doc. (o notula)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? rtp_datdoc { get; set; }

    /// <summary>
    /// Alfa doc (o notula)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string rtp_alfdoc { get; set; } = null!;

    /// <summary>
    /// Num. doc (o notula)
    /// </summary>
    public int rtp_numdoc { get; set; }

    /// <summary>
    /// imponibile per RA
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rtp_imponibile { get; set; }

    /// <summary>
    /// perc. ritenuta fiscale (0=non soggetto)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal rtp_perrite { get; set; }

    /// <summary>
    /// importo ritenuta fiscale da versare
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rtp_ritenut { get; set; }

    /// <summary>
    /// non soggetti
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rtp_nonsogg { get; set; }

    /// <summary>
    /// tot da pagare (in totale tra pagato e non pagato)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rtp_totdoc { get; set; }

    /// <summary>
    /// reisduo fattura da pagare
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rtp_fattura { get; set; }

    /// <summary>
    /// residuo notula da pagare
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rtp_notula { get; set; }

    /// <summary>
    /// abbuono...
    /// </summary>
    [Column(TypeName = "money")]
    public decimal rtp_7abbuo { get; set; }

    /// <summary>
    /// Data pagamento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? rtp_datpag { get; set; }

    /// <summary>
    /// pagato completamente  s/n/p (se N o non pagato P= pagato solo parzialemnte)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? rtp_pagato { get; set; }
}
