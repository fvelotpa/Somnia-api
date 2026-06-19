using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tabella Elenco Pratiche CCIAA
/// </summary>
[PrimaryKey("codditt", "cce_anno", "cce_proga")]
[Table("ccoelep")]
public partial class ccoelep
{
    /// <summary>
    /// Codice Ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    [Key]
    public short cce_anno { get; set; }

    /// <summary>
    /// Progressivo all&apos;interno dell&apos;anno
    /// </summary>
    [Key]
    public short cce_proga { get; set; }

    /// <summary>
    /// Identificativo del Modello Base (Coordinata X)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cce_coordx { get; set; } = null!;

    /// <summary>
    /// Descrizione della Pratica
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? cce_desc { get; set; }

    /// <summary>
    /// Flag per Pratica Definitiva
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? cce_pdef { get; set; }

    /// <summary>
    /// Data di Ultima Modifica
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? cce_dtum { get; set; }

    /// <summary>
    /// Data di Generazione File Telematico (se = &quot;01/01=1900&quot; non ancora generato)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? cce_dtgt { get; set; }

    /// <summary>
    /// Data di Trasmissione File Telematico (se = &quot;01/01=1900&quot; non ancora trasmesso)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime cce_dttt { get; set; }

    /// <summary>
    /// Flag per indicare che la ditta è stata inserita da GIC (1 = GIC; 0 = Business)
    /// </summary>
    public short? cce_gic { get; set; }
}
