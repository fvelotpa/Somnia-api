using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "dn_codart", "dn_magaz", "codditt")]
[Table("TTDISPNETOP")]
public partial class TTDISPNETOP
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Codice articolo
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string dn_codart { get; set; } = null!;

    /// <summary>
    /// Codice magazzino
    /// </summary>
    [Key]
    public short dn_magaz { get; set; }

    /// <summary>
    /// Disponibiltà presa da artpro (ap_esist-ap_prenot) all&apos;inizio
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal dn_dispnet { get; set; }

    /// <summary>
    /// Unità di misura
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? dn_unmis { get; set; }

    /// <summary>
    /// 2° confezione
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? dn_confez2 { get; set; }

    /// <summary>
    /// 2° unità di misura
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? dn_unmis2 { get; set; }

    /// <summary>
    /// Quantità contenuta nella 2° confezione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal dn_qtacon2 { get; set; }

    /// <summary>
    /// Rapporto di conversione  fra 1° e 2° unità di misura
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal dn_conver { get; set; }

    /// <summary>
    /// Quantità assegnata ai fattibili
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal dn_qtaass { get; set; }

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? dn_descr { get; set; }

    /// <summary>
    /// Quantità assegnata nella fase di controllo fattibilità
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal dn_qtaasstmp { get; set; }
}
