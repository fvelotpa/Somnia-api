using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Progressivi Correnti articoli per magazzino /comm/ubic. ecc, per taglie (TCO)
/// </summary>
[PrimaryKey("apt_codart", "apt_magaz", "apt_commeca", "apt_lotto", "apt_fase", "apt_ubicaz", "codditt")]
[Table("lotcprotc")]
[Index("apt_magaz", "apt_codart", Name = "lotcprotc_i245_98")]
public partial class lotcprotc
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice Articolo
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string apt_codart { get; set; } = null!;

    /// <summary>
    /// Cod. Magazzino
    /// </summary>
    [Key]
    public short apt_magaz { get; set; }

    /// <summary>
    /// commessa
    /// </summary>
    [Key]
    public int apt_commeca { get; set; }

    /// <summary>
    /// lotto
    /// </summary>
    [Key]
    public int apt_lotto { get; set; }

    /// <summary>
    /// fase
    /// </summary>
    [Key]
    public short apt_fase { get; set; }

    /// <summary>
    /// ubic. dinamica
    /// </summary>
    [Key]
    [StringLength(18)]
    [Unicode(false)]
    public string apt_ubicaz { get; set; } = null!;

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_esist01 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_esist02 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_esist03 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_esist04 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_esist05 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_esist06 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_esist07 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_esist08 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_esist09 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_esist10 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_esist11 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_esist12 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_esist13 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_esist14 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_esist15 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_esist16 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_esist17 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_esist18 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_esist19 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_esist20 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_esist21 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_esist22 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_esist23 { get; set; }

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_esist24 { get; set; }

    /// <summary>
    /// Prenotato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_prenot01 { get; set; }

    /// <summary>
    /// Prenotato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_prenot02 { get; set; }

    /// <summary>
    /// Prenotato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_prenot03 { get; set; }

    /// <summary>
    /// Prenotato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_prenot04 { get; set; }

    /// <summary>
    /// Prenotato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_prenot05 { get; set; }

    /// <summary>
    /// Prenotato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_prenot06 { get; set; }

    /// <summary>
    /// Prenotato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_prenot07 { get; set; }

    /// <summary>
    /// Prenotato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_prenot08 { get; set; }

    /// <summary>
    /// Prenotato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_prenot09 { get; set; }

    /// <summary>
    /// Prenotato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_prenot10 { get; set; }

    /// <summary>
    /// Prenotato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_prenot11 { get; set; }

    /// <summary>
    /// Prenotato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_prenot12 { get; set; }

    /// <summary>
    /// Prenotato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_prenot13 { get; set; }

    /// <summary>
    /// Prenotato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_prenot14 { get; set; }

    /// <summary>
    /// Prenotato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_prenot15 { get; set; }

    /// <summary>
    /// Prenotato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_prenot16 { get; set; }

    /// <summary>
    /// Prenotato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_prenot17 { get; set; }

    /// <summary>
    /// Prenotato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_prenot18 { get; set; }

    /// <summary>
    /// Prenotato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_prenot19 { get; set; }

    /// <summary>
    /// Prenotato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_prenot20 { get; set; }

    /// <summary>
    /// Prenotato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_prenot21 { get; set; }

    /// <summary>
    /// Prenotato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_prenot22 { get; set; }

    /// <summary>
    /// Prenotato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_prenot23 { get; set; }

    /// <summary>
    /// Prenotato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_prenot24 { get; set; }

    /// <summary>
    /// Ordinato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_ordin01 { get; set; }

    /// <summary>
    /// Ordinato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_ordin02 { get; set; }

    /// <summary>
    /// Ordinato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_ordin03 { get; set; }

    /// <summary>
    /// Ordinato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_ordin04 { get; set; }

    /// <summary>
    /// Ordinato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_ordin05 { get; set; }

    /// <summary>
    /// Ordinato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_ordin06 { get; set; }

    /// <summary>
    /// Ordinato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_ordin07 { get; set; }

    /// <summary>
    /// Ordinato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_ordin08 { get; set; }

    /// <summary>
    /// Ordinato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_ordin09 { get; set; }

    /// <summary>
    /// Ordinato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_ordin10 { get; set; }

    /// <summary>
    /// Ordinato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_ordin11 { get; set; }

    /// <summary>
    /// Ordinato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_ordin12 { get; set; }

    /// <summary>
    /// Ordinato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_ordin13 { get; set; }

    /// <summary>
    /// Ordinato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_ordin14 { get; set; }

    /// <summary>
    /// Ordinato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_ordin15 { get; set; }

    /// <summary>
    /// Ordinato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_ordin16 { get; set; }

    /// <summary>
    /// Ordinato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_ordin17 { get; set; }

    /// <summary>
    /// Ordinato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_ordin18 { get; set; }

    /// <summary>
    /// Ordinato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_ordin19 { get; set; }

    /// <summary>
    /// Ordinato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_ordin20 { get; set; }

    /// <summary>
    /// Ordinato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_ordin21 { get; set; }

    /// <summary>
    /// Ordinato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_ordin22 { get; set; }

    /// <summary>
    /// Ordinato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_ordin23 { get; set; }

    /// <summary>
    /// Ordinato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_ordin24 { get; set; }

    /// <summary>
    /// Impegnato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_impeg01 { get; set; }

    /// <summary>
    /// Impegnato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_impeg02 { get; set; }

    /// <summary>
    /// Impegnato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_impeg03 { get; set; }

    /// <summary>
    /// Impegnato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_impeg04 { get; set; }

    /// <summary>
    /// Impegnato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_impeg05 { get; set; }

    /// <summary>
    /// Impegnato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_impeg06 { get; set; }

    /// <summary>
    /// Impegnato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_impeg07 { get; set; }

    /// <summary>
    /// Impegnato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_impeg08 { get; set; }

    /// <summary>
    /// Impegnato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_impeg09 { get; set; }

    /// <summary>
    /// Impegnato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_impeg10 { get; set; }

    /// <summary>
    /// Impegnato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_impeg11 { get; set; }

    /// <summary>
    /// Impegnato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_impeg12 { get; set; }

    /// <summary>
    /// Impegnato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_impeg13 { get; set; }

    /// <summary>
    /// Impegnato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_impeg14 { get; set; }

    /// <summary>
    /// Impegnato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_impeg15 { get; set; }

    /// <summary>
    /// Impegnato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_impeg16 { get; set; }

    /// <summary>
    /// Impegnato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_impeg17 { get; set; }

    /// <summary>
    /// Impegnato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_impeg18 { get; set; }

    /// <summary>
    /// Impegnato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_impeg19 { get; set; }

    /// <summary>
    /// Impegnato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_impeg20 { get; set; }

    /// <summary>
    /// Impegnato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_impeg21 { get; set; }

    /// <summary>
    /// Impegnato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_impeg22 { get; set; }

    /// <summary>
    /// Impegnato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_impeg23 { get; set; }

    /// <summary>
    /// Impegnato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apt_impeg24 { get; set; }

    /// <summary>
    /// Data/ora ultimo aggiornamento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime apt_ultagg { get; set; }
}
