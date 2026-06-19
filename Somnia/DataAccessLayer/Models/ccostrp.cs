using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tabella Struttura Pratiche CCIAA
/// </summary>
[PrimaryKey("codditt", "ccp_anno", "ccp_proga", "ccp_seq")]
[Table("ccostrp")]
public partial class ccostrp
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
    public short ccp_anno { get; set; }

    /// <summary>
    /// Progressivo all&apos;interno dell&apos;anno
    /// </summary>
    [Key]
    public short ccp_proga { get; set; }

    /// <summary>
    /// Sequenza di memorizzazione dei Modelli che compongono la Pratica
    /// </summary>
    [Key]
    [StringLength(32)]
    [Unicode(false)]
    public string ccp_seq { get; set; } = null!;

    /// <summary>
    /// Identificativo del Modello Base (Coordinata X)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ccp_coordx { get; set; } = null!;

    /// <summary>
    /// Riquadri Selezionati del Modello
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? ccp_riqs { get; set; }

    /// <summary>
    /// Identificativo sezione (0 = nulla; 1 = Istituzione; 2 = Modifica; 3 = Cancellaziione)
    /// </summary>
    public short ccp_progs { get; set; }
}
