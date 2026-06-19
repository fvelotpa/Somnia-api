using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tabella Dati Pratiche CCIAA
/// </summary>
[PrimaryKey("codditt", "ccd_anno", "ccd_proga", "ccd_seq", "ccd_posr", "ccd_coordz", "ccd_nmoc", "ccd_nmso")]
[Table("ccodatp")]
public partial class ccodatp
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
    public short ccd_anno { get; set; }

    /// <summary>
    /// Progressivo all&apos;interno dell&apos;anno
    /// </summary>
    [Key]
    public short ccd_proga { get; set; }

    /// <summary>
    /// Sequenza di memorizzazione dei Modelli che compongono la Pratica
    /// </summary>
    [Key]
    [StringLength(32)]
    [Unicode(false)]
    public string ccd_seq { get; set; } = null!;

    /// <summary>
    /// Posizione ordinale del Riquadro
    /// </summary>
    [Key]
    public short ccd_posr { get; set; }

    /// <summary>
    /// Identificativo del Campo (Coordinata Z)
    /// </summary>
    [Key]
    public short ccd_coordz { get; set; }

    /// <summary>
    /// Numero Occorrenza ( = 1 se è prevista un sola occorrenza)
    /// </summary>
    [Key]
    public int ccd_nmoc { get; set; }

    /// <summary>
    /// Numero SottoOccorrenza ( = 0 se non è prevista sottooccorrenza)
    /// </summary>
    [Key]
    public short ccd_nmso { get; set; }

    /// <summary>
    /// Identificativo del Modello (Coordinata X)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ccd_coordx { get; set; } = null!;

    /// <summary>
    /// Identificativo del Riquadro (Coordinata Y)
    /// </summary>
    public short ccd_coordy { get; set; }

    /// <summary>
    /// Valore del Campo
    /// </summary>
    [Unicode(false)]
    public string? ccd_dato { get; set; }
}
