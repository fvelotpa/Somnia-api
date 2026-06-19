using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "mma_tipork", "mma_anno", "mma_serie", "mma_numdoc", "mma_riga", "mma_rigaa")]
[Table("TTMOVCONA")]
public partial class TTMOVCONA
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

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
    /// Riga mat
    /// </summary>
    [Key]
    public short mma_rigaa { get; set; }

    /// <summary>
    /// cod. articolo materiale conai
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string mma_codart { get; set; } = null!;

    /// <summary>
    /// quantita&apos; (in ump)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mma_quant { get; set; }

    /// <summary>
    /// contributo unitario conai
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal mma_prezzo { get; set; }

    /// <summary>
    /// contributo unitario conai in valuta
    /// </summary>
    [Column(TypeName = "decimal(24, 6)")]
    public decimal mma_prezval { get; set; }

    /// <summary>
    /// % esenz. conai (da anagra)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mma_perescon { get; set; }

    /// <summary>
    /// note
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? mma_note { get; set; }

    /// <summary>
    /// moltipl. prz/qta
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mma_perqta { get; set; }

    /// <summary>
    /// descriz. articolo mat. conai
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? mma_desart { get; set; }
}
