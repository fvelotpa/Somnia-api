using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Anagrafica Sottocommesse
/// </summary>
[PrimaryKey("sco_commeca", "sco_subcommeca", "codditt")]
[Table("subcomm")]
public partial class subcomm
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Commessa
    /// </summary>
    [Key]
    public int sco_commeca { get; set; }

    /// <summary>
    /// Sottocommessa
    /// </summary>
    [Key]
    [StringLength(2)]
    [Unicode(false)]
    public string sco_subcommeca { get; set; } = null!;

    /// <summary>
    /// Descrizione
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string sco_descr { get; set; } = null!;

    /// <summary>
    /// Note
    /// </summary>
    [Unicode(false)]
    public string? sco_note { get; set; }

    /// <summary>
    /// Tipo documento origine (IC)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string sco_tipork { get; set; } = null!;

    /// <summary>
    /// Anno doc orig
    /// </summary>
    public short sco_anno { get; set; }

    /// <summary>
    /// Serie numerazione documento orig
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string sco_serie { get; set; } = null!;

    /// <summary>
    /// Numero documento orig
    /// </summary>
    public int sco_numord { get; set; }

    /// <summary>
    /// Riga doc. orig
    /// </summary>
    public int sco_riga { get; set; }

    [ForeignKey("sco_commeca, codditt")]
    [InverseProperty("subcomms")]
    public virtual commess commess { get; set; } = null!;
}
