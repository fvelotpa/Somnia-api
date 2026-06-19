using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Dati temporanei per studi di settore
/// </summary>
[PrimaryKey("codditt", "std_codista", "std_anno", "std_progr", "std_ctrltag", "std_sequenza", "std_tipred")]
[Table("studattmp")]
public partial class studattmp
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod.ISTAT attività
    /// </summary>
    [Key]
    [StringLength(6)]
    [Unicode(false)]
    public string std_codista { get; set; } = null!;

    /// <summary>
    /// anno
    /// </summary>
    [Key]
    public short std_anno { get; set; }

    /// <summary>
    /// identificativo progressivo studio
    /// </summary>
    [Key]
    public short std_progr { get; set; }

    /// <summary>
    /// tag del controllo associato
    /// </summary>
    [Key]
    [StringLength(32)]
    [Unicode(false)]
    public string std_ctrltag { get; set; } = null!;

    /// <summary>
    /// valore del campo
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? std_value { get; set; }

    /// <summary>
    /// Sequenza
    /// </summary>
    [Key]
    public int std_sequenza { get; set; }

    /// <summary>
    /// Flag che indica se annotazione separata o meno
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? std_annsep { get; set; }

    /// <summary>
    /// Identifica la tipologia di reddito (0 redditi, 1 contabilità)
    /// </summary>
    [Key]
    public int std_tipred { get; set; }
}
