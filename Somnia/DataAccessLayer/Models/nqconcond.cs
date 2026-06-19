using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("qcd_numcontr", "qcd_rev", "qcd_codsspr", "qcd_codssmo", "codditt")]
[Table("nqconcond")]
public partial class nqconcond
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// numero contratto
    /// </summary>
    [Key]
    public int qcd_numcontr { get; set; }

    /// <summary>
    /// revisione
    /// </summary>
    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal qcd_rev { get; set; }

    /// <summary>
    /// Prodotto
    /// </summary>
    [Key]
    [StringLength(15)]
    [Unicode(false)]
    public string qcd_codsspr { get; set; } = null!;

    /// <summary>
    /// cod. modulo
    /// </summary>
    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string qcd_codssmo { get; set; } = null!;

    /// <summary>
    /// sconto su canone (per gli S, cioè nuovi utenti e vendite normali)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal qcd_scontocan { get; set; }

    /// <summary>
    /// sconto su licenza (per gli S)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal qcd_scontolic { get; set; }

    /// <summary>
    /// sconto su canone PARCO concorrente (C)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal qcd_scontocpc { get; set; }

    /// <summary>
    /// sconto su licenza parco concorrente (altre condiz per gli sconti??? ) (C)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal qcd_scontolpc { get; set; }

    /// <summary>
    /// sconto su canone pregresso (P)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal qcd_scontocpr { get; set; }

    /// <summary>
    /// sconto su licenza pregresso( P)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal qcd_scontolpr { get; set; }

    /// <summary>
    /// Hail sorgente di questo modulo?
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string qcd_sorgente { get; set; } = null!;

    /// <summary>
    /// costo del sorgente (non compreso nel cab)
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal qcd_costosorg { get; set; }

    /// <summary>
    /// fa parte di un pack di moduli con addebito canoen l&apos;anno successivo (desktop comsole dwe e em ) ? S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string qcd_packdk { get; set; } = null!;

    /// <summary>
    /// prezzo canone a pdl 1.a fascia (10 euro)
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal qcd_przpdl1 { get; set; }

    /// <summary>
    /// prezzo canone pdl 2.a fascia (9 euro)
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal qcd_przpdl2 { get; set; }

    /// <summary>
    /// prezzo canone pdl 3.a fascia
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal qcd_przpdl3 { get; set; }

    /// <summary>
    /// prezzo canone pdl 4.a fascia
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal qcd_przpdl4 { get; set; }

    /// <summary>
    /// prezzo canone pdl 5.a fascia
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal qcd_przpdl5 { get; set; }

    /// <summary>
    /// prezzo canone pdl 6.a fascia
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal qcd_przpdl6 { get; set; }

    /// <summary>
    /// prezzo canone pdl 7.a fascia
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal qcd_przpdl7 { get; set; }
}
