using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Storico Lifo
/// </summary>
[PrimaryKey("al_codart", "al_anno", "al_fase", "codditt")]
[Table("artlif")]
public partial class artlif
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice articolo
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string al_codart { get; set; } = null!;

    /// <summary>
    /// Esercizio-anno
    /// </summary>
    [Key]
    public short al_anno { get; set; }

    /// <summary>
    /// Quantita&apos; esistente alla fine dell&apos;esercizio
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal al_esist { get; set; }

    /// <summary>
    /// Valore attribuito ai fini fiscali all&apos;sistenza finale
    /// </summary>
    [Column(TypeName = "money")]
    public decimal al_valore { get; set; }

    /// <summary>
    /// Valore del delta dell&apos;esercizio
    /// </summary>
    [Column(TypeName = "money")]
    public decimal al_valdelta { get; set; }

    /// <summary>
    /// Quantita&apos; del delta dell&apos;esercizio
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal al_qtadelta { get; set; }

    /// <summary>
    /// Tipo valorizzazione applicato alla fine dell&apos;esercizio
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string? al_tipval { get; set; }

    /// <summary>
    /// fase
    /// </summary>
    [Key]
    public short al_fase { get; set; }

    [ForeignKey("al_codart, codditt")]
    [InverseProperty("artlifs")]
    public virtual artico artico { get; set; } = null!;
}
