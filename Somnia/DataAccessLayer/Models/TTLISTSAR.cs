using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "lsa_riga", "codditt")]
[Table("TTLISTSAR")]
public partial class TTLISTSAR
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Codice articolo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string lsa_codart { get; set; } = null!;

    /// <summary>
    /// Note
    /// </summary>
    [Unicode(false)]
    public string? lsa_note { get; set; }

    /// <summary>
    /// Progr. riga
    /// </summary>
    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lsa_riga { get; set; }

    /// <summary>
    /// Flag per salto pagina
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string lsa_flag { get; set; } = null!;

    /// <summary>
    /// descr articolo
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? lsa_descr { get; set; }

    /// <summary>
    /// descr interna
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? lsa_desint { get; set; }

    /// <summary>
    /// un misura principale
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? lsa_unmis { get; set; }

    /// <summary>
    /// fase (art. gest. a fase)
    /// </summary>
    public short lsa_fase { get; set; }

    /// <summary>
    /// descr fase
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? lsa_desfase { get; set; }
}
