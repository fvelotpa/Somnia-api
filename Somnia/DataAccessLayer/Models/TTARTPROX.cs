using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "apx_codart", "apx_fase", "codditt")]
[Table("TTARTPROX")]
public partial class TTARTPROX
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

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
    [Column(TypeName = "decimal(24, 6)")]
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
    /// Penultimo costo d&apos;acquisto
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
    public DateTime? apx_dtulcar { get; set; }

    /// <summary>
    /// Data ultimo scarico
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? apx_dtulsca { get; set; }

    /// <summary>
    /// Qta da ordinare
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal apx_daordi { get; set; }

    /// <summary>
    /// Valore ata da ordinare
    /// </summary>
    [Column(TypeName = "money")]
    public decimal apx_vdaordi { get; set; }

    /// <summary>
    /// fase
    /// </summary>
    [Key]
    public short apx_fase { get; set; }
}
