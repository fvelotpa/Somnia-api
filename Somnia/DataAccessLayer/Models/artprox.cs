using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Progressivi Articoli
/// </summary>
[PrimaryKey("apx_codart", "apx_fase", "codditt")]
[Table("artprox")]
public partial class artprox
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
    public string apx_codart { get; set; } = null!;

    /// <summary>
    /// Esistenza
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apx_esist { get; set; }

    /// <summary>
    /// Prenotato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apx_prenot { get; set; }

    /// <summary>
    /// Ordinato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apx_ordin { get; set; }

    /// <summary>
    /// Impegnato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apx_impeg { get; set; }

    /// <summary>
    /// Giacenza iniziale
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apx_giaini { get; set; }

    /// <summary>
    /// Valore Prenotato
    /// </summary>
    [Column(TypeName = "money")]
    public decimal apx_vprenot { get; set; }

    /// <summary>
    /// Valore Ordinato
    /// </summary>
    [Column(TypeName = "money")]
    public decimal apx_vordin { get; set; }

    /// <summary>
    /// Valore Impegnato
    /// </summary>
    [Column(TypeName = "money")]
    public decimal apx_vimpeg { get; set; }

    /// <summary>
    /// Valore Giacenza Iniziale
    /// </summary>
    [Column(TypeName = "money")]
    public decimal apx_vgiaini { get; set; }

    /// <summary>
    /// Quantita&apos; carichi per calcolo costo medio dell&apos;anno
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apx_qtalif { get; set; }

    /// <summary>
    /// Valore carichi per calcolo costo medio dell&apos;anno
    /// </summary>
    [Column(TypeName = "money")]
    public decimal apx_vqtalif { get; set; }

    /// <summary>
    /// Ultimo Costo d&apos;acquisto
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal apx_ultcos { get; set; }

    /// <summary>
    /// ultimo costo d&apos;acquisto comprese spese acc.
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal apx_peucos { get; set; }

    /// <summary>
    /// Ultimo prezzo di vendita
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal apx_ultpre { get; set; }

    /// <summary>
    /// Data ultimo carico
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime apx_dtulcar { get; set; }

    /// <summary>
    /// Data ultimo scarico
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime apx_dtulsca { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal apx_daordi { get; set; }

    [Column(TypeName = "money")]
    public decimal apx_vdaordi { get; set; }

    /// <summary>
    /// fase
    /// </summary>
    [Key]
    public short apx_fase { get; set; }

    /// <summary>
    /// Ultimo costo al netto degli sconti differiti
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal apx_ultcosdiff { get; set; }

    /// <summary>
    /// Data/ora ultimo aggiornamento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime apx_ultagg { get; set; }

    [ForeignKey("apx_codart, codditt")]
    [InverseProperty("artproxes")]
    public virtual artico artico { get; set; } = null!;
}
