using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "dbn_coddb", "dbn_dtinval", "dbn_lottoin", "dbn_commeca", "dbn_codclie", "dbn_codpadre", "codditt")]
[Table("TTDBNOTE")]
public partial class TTDBNOTE
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Cod. Distinta (cod. padre , se articolo particolare)
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string dbn_coddb { get; set; } = null!;

    /// <summary>
    /// Data inizio revisione
    /// </summary>
    [Key]
    [Column(TypeName = "datetime")]
    public DateTime dbn_dtinval { get; set; }

    /// <summary>
    /// Lotto inizio validità
    /// </summary>
    [Key]
    public int dbn_lottoin { get; set; }

    /// <summary>
    /// Commessa
    /// </summary>
    [Key]
    public int dbn_commeca { get; set; }

    [Key]
    public int dbn_codclie { get; set; }

    /// <summary>
    /// cod. filtro padre finale
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string dbn_codpadre { get; set; } = null!;

    /// <summary>
    /// Articolo fittizio/fantrasma (S/N)
    /// </summary>
    [Unicode(false)]
    public string? dbn_note { get; set; }
}
