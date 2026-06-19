using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "codditt", "apa_codart", "apa_codartas")]
[Table("TTARTACCE")]
public partial class TTARTACCE
{
    [Key]
    public int instid { get; set; }

    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice Articolo
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string apa_codart { get; set; } = null!;

    /// <summary>
    /// Cod. articolo accessorio/succedaneo
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string apa_codartas { get; set; } = null!;

    /// <summary>
    /// tipo A=accessorio S=succedaneo
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string apa_tipo { get; set; } = null!;

    /// <summary>
    /// descrizione memo (es. condizioni di applicabilità della succedaneità)
    /// </summary>
    [Unicode(false)]
    public string? apa_note { get; set; }

    /// <summary>
    /// Data ultimo aggiorn.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? apa_ultagg { get; set; }

    /// <summary>
    /// Nome ultimo utente che ha ins/mod il record
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? apa_opnome { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string apa_flag { get; set; } = null!;
}
