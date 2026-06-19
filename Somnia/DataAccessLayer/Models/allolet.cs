using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "al_codole", "al_progress")]
[Table("allolet")]
public partial class allolet
{
    /// <summary>
    /// Codice ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice ole
    /// </summary>
    [Key]
    public int al_codole { get; set; }

    /// <summary>
    /// Codice tag
    /// </summary>
    public short al_codtag { get; set; }

    /// <summary>
    /// Tipo oggetto ole
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string al_tipole { get; set; } = null!;

    /// <summary>
    /// Numero collegamento
    /// </summary>
    [Key]
    public int al_progress { get; set; }

    /// <summary>
    /// Valore predefinito
    /// </summary>
    [Unicode(false)]
    public string? al_default { get; set; }

    /// <summary>
    /// Descrizione tag
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? al_destag { get; set; }

    /// <summary>
    /// Valore numerico
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal al_valdouble { get; set; }

    /// <summary>
    /// Valore data
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? al_valdata { get; set; }

    /// <summary>
    /// Valore stringa
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? al_valtext { get; set; }

    /// <summary>
    /// Valore combo
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string al_valcombo { get; set; } = null!;

    /// <summary>
    /// Tipo campo
    /// </summary>
    public short al_tipcamp { get; set; }

    /// <summary>
    /// Campo gestito in lingua
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string al_gestling { get; set; } = null!;

    /// <summary>
    /// Codice lingua
    /// </summary>
    public short al_codling { get; set; }
}
