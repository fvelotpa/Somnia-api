using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Ripartiz. costi per centro linea
/// </summary>
[PrimaryKey("anc2_codpcon", "anc2_conto", "anc2_codpcca", "anc2_contoca", "anc2_codcena", "anc2_codcfam", "anc2_coddivi", "anc2_codstab", "codditt")]
[Table("anacent2")]
public partial class anacent2
{
    /// <summary>
    ///  NB: usato solo per validare centro, linea, stab e divisione , non per altri campi . gestito su riga .
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice PDC di cg
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string anc2_codpcon { get; set; } = null!;

    /// <summary>
    /// conto cg (del pdc di c.a.) -&gt; ANAGPC
    /// </summary>
    [Key]
    public int anc2_conto { get; set; }

    /// <summary>
    /// Codice PDC di ca (quello indicato nella ditta)
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string anc2_codpcca { get; set; } = null!;

    /// <summary>
    /// conto ca -&gt; ANAGCA2
    /// </summary>
    [Key]
    public int anc2_contoca { get; set; }

    /// <summary>
    /// cod. centro ca
    /// </summary>
    [Key]
    public short anc2_codcena { get; set; }

    /// <summary>
    /// cod. linea-famiglia/prodotto
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string anc2_codcfam { get; set; } = null!;

    /// <summary>
    /// percentuale di attribuzione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal anc2_perc { get; set; }

    /// <summary>
    /// cod. divisione
    /// </summary>
    [Key]
    public short anc2_coddivi { get; set; }

    /// <summary>
    /// Codice stabilimento/fil/negozio
    /// </summary>
    [Key]
    public int anc2_codstab { get; set; }
}
