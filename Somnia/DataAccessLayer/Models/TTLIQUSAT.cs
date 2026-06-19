using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "instid", "lu_codatti", "lu_anno", "lu_tipo", "lu_codiva", "lu_percforf")]
[Table("TTLIQUSAT")]
public partial class TTLIQUSAT
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Codice attività Iva
    /// </summary>
    [Key]
    public short lu_codatti { get; set; }

    /// <summary>
    /// anno iva
    /// </summary>
    [Key]
    public short lu_anno { get; set; }

    /// <summary>
    /// G=globale A=analitico F=forfettario S=asta (non gestito)
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string lu_tipo { get; set; } = null!;

    /// <summary>
    /// codice IVA
    /// </summary>
    [Key]
    public int lu_codiva { get; set; }

    /// <summary>
    /// Descrizione Iva
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? lu_desciva { get; set; }

    /// <summary>
    /// Aliquota IVA
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lu_aliq { get; set; }

    /// <summary>
    /// Totale vendite
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lu_totvend { get; set; }

    /// <summary>
    /// Totale acquisti (no forfettari)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lu_totacq { get; set; }

    /// <summary>
    /// % da applicare alle vendite per ottenere il  margine (solo per forfettario)
    /// </summary>
    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lu_percforf { get; set; }

    /// <summary>
    /// % del margine totale diviso per aliquota (solo per globale)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lu_percaliq { get; set; }

    /// <summary>
    /// Margine da cui scorporare l&apos;IVA
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lu_margine { get; set; }

    /// <summary>
    /// Imponibile
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lu_imponib { get; set; }

    /// <summary>
    /// Imposta
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lu_iva { get; set; }
}
