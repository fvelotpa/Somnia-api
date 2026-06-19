using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "mma_tipork", "mma_anno", "mma_serie", "mma_numdoc", "mma_riga", "mma_rigaa")]
[Table("TTMOVMATR")]
public partial class TTMOVMATR
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// inst. id
    /// </summary>
    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Tipo Documento
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string mma_tipork { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    [Key]
    public short mma_anno { get; set; }

    /// <summary>
    /// Serie documento
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string mma_serie { get; set; } = null!;

    /// <summary>
    /// Numero documento
    /// </summary>
    [Key]
    public int mma_numdoc { get; set; }

    /// <summary>
    /// Riga documento
    /// </summary>
    [Key]
    public int mma_riga { get; set; }

    /// <summary>
    /// Riga matricola
    /// </summary>
    [Key]
    public short mma_rigaa { get; set; }

    /// <summary>
    /// quantita&apos;
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mma_quant { get; set; }

    /// <summary>
    /// Matricola
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string mma_matric { get; set; } = null!;

    /// <summary>
    /// note
    /// </summary>
    [Unicode(false)]
    public string? mma_note { get; set; }
}
