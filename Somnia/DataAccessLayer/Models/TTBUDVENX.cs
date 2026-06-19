using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "bv_tipork", "bv_anno", "bv_mese", "bv_settim", "bv_magaz", "bv_codage", "bv_codcfam", "bv_conto", "bv_codgmer")]
[Table("TTBUDVENX")]
public partial class TTBUDVENX
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Tipo rk (mensile o settimanale)
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string bv_tipork { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    [Key]
    public short bv_anno { get; set; }

    /// <summary>
    /// Mese
    /// </summary>
    [Key]
    public short bv_mese { get; set; }

    /// <summary>
    /// Settimana dell&apos;anno
    /// </summary>
    [Key]
    public short bv_settim { get; set; }

    /// <summary>
    /// Magazzino
    /// </summary>
    [Key]
    public short bv_magaz { get; set; }

    /// <summary>
    /// Cod. agente
    /// </summary>
    [Key]
    public short bv_codage { get; set; }

    /// <summary>
    /// Cod. famiglia/linea
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string bv_codcfam { get; set; } = null!;

    /// <summary>
    /// cod. cliente
    /// </summary>
    [Key]
    public int bv_conto { get; set; }

    /// <summary>
    /// Cod. gruppo merc.
    /// </summary>
    [Key]
    public short bv_codgmer { get; set; }

    /// <summary>
    /// Quantità iniziale
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal bv_qtaini { get; set; }

    /// <summary>
    /// Valore iniziale
    /// </summary>
    [Column(TypeName = "money")]
    public decimal bv_valini { get; set; }

    /// <summary>
    /// Quantità revisionata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal bv_qtarev { get; set; }

    /// <summary>
    /// Valore revisionato
    /// </summary>
    [Column(TypeName = "money")]
    public decimal bv_valrev { get; set; }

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
}
