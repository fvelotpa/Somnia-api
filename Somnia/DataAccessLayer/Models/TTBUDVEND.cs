using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "bvd_anno", "bvd_mese", "bvd_settim", "bvd_magaz", "bvd_codage", "bvd_codcfam", "bvd_conto", "bvd_codgmer", "bvd_codart")]
[Table("TTBUDVEND")]
public partial class TTBUDVEND
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Tipo rk (mensile o settimanale)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string bvd_tipork { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    [Key]
    public short bvd_anno { get; set; }

    /// <summary>
    /// Mese
    /// </summary>
    [Key]
    public short bvd_mese { get; set; }

    /// <summary>
    /// Settimana dell&apos;anno
    /// </summary>
    [Key]
    public short bvd_settim { get; set; }

    /// <summary>
    /// Magazzino
    /// </summary>
    [Key]
    public short bvd_magaz { get; set; }

    /// <summary>
    /// Cod. agente
    /// </summary>
    [Key]
    public short bvd_codage { get; set; }

    /// <summary>
    /// Cod. famiglia/linea
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string bvd_codcfam { get; set; } = null!;

    /// <summary>
    /// cod. cliente
    /// </summary>
    [Key]
    public int bvd_conto { get; set; }

    /// <summary>
    /// Cod. gruppo merc.
    /// </summary>
    [Key]
    public short bvd_codgmer { get; set; }

    /// <summary>
    /// cod. articolo
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string bvd_codart { get; set; } = null!;

    /// <summary>
    /// Quantità iniziale
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal bvd_qtaini { get; set; }

    /// <summary>
    /// Valore iniziale
    /// </summary>
    [Column(TypeName = "money")]
    public decimal bvd_valini { get; set; }

    /// <summary>
    /// Quantità revisionata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal bvd_qtarev { get; set; }

    /// <summary>
    /// Valore revisionato
    /// </summary>
    [Column(TypeName = "money")]
    public decimal bvd_valrev { get; set; }

    /// <summary>
    /// perc. provv. agg. per agente
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal bvd_perprovag { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? bv_desmaga { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? bv_descage { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? bv_descfam { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? bv_descr1 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? bv_desgmer { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? bv_desart { get; set; }
}
