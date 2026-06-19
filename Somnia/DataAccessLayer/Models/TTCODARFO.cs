using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "caf_conto", "caf_codart", "codditt")]
[Table("TTCODARFO")]
[Index("caf_codart", "caf_conto", Name = "TTCODARFO_caf_key1")]
public partial class TTCODARFO
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Codice cliente/fornitore
    /// </summary>
    [Key]
    public int caf_conto { get; set; }

    /// <summary>
    /// Codice articolo
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string caf_codart { get; set; } = null!;

    /// <summary>
    /// Codice attribuito da cliente o fornitore
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? caf_codarfo { get; set; }

    /// <summary>
    /// Note
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? caf_desnote { get; set; }

    /// <summary>
    /// Ready to Release fence
    /// </summary>
    public short caf_rrfence { get; set; }

    /// <summary>
    /// Fattore correzione LeadTime/RRfence
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal caf_fcorrlt { get; set; }

    /// <summary>
    /// Data ultimo aggiorn.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? caf_ultagg { get; set; }

    /// <summary>
    /// Nome ultimo utente che ha ins/mod il record
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? caf_opnome { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? caf_descr1 { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? caf_desart { get; set; }

    /// <summary>
    /// % di ripartizione
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal caf_percrip { get; set; }
}
