using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "tn_idgruppo")]
[Table("testnest")]
public partial class testnest
{
    /// <summary>
    /// Cod. Ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Id. Gruppo Nesting
    /// </summary>
    [Key]
    public int tn_idgruppo { get; set; }

    /// <summary>
    /// Descrizione gruppo nesting
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tn_desgruppo { get; set; }

    /// <summary>
    /// Data inserimento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tn_datins { get; set; }

    /// <summary>
    /// Data esecuzione prevista
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tn_datesecpr { get; set; }

    /// <summary>
    /// Confermato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tn_confermato { get; set; } = null!;

    /// <summary>
    /// Eseguito
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tn_eseguito { get; set; } = null!;

    /// <summary>
    /// Data ult. aggiornamento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tn_ultagg { get; set; }

    /// <summary>
    /// Operatore ult. agg.
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string tn_opnome { get; set; } = null!;
}
