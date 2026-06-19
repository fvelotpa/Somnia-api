using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Solzuioni - file associati alle soluzioni (ss)
/// </summary>
[PrimaryKey("sof_codsolu", "sof_rigaf", "codditt")]
public partial class sssolfile
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// identificativo del quesito
    /// </summary>
    [Key]
    public int sof_codsolu { get; set; }

    /// <summary>
    /// riga (progr. ) id  file associato
    /// </summary>
    [Key]
    public int sof_rigaf { get; set; }

    /// <summary>
    /// nome cartella sul f.s. (path relativa) (es id della soluzione prefissato da &apos;SOL&apos;)
    /// </summary>
    [StringLength(255)]
    public string sof_folder { get; set; } = null!;

    /// <summary>
    /// nome del file fisico sul f.s.
    /// </summary>
    [StringLength(255)]
    public string sof_nomfile { get; set; } = null!;

    /// <summary>
    /// descrizione breve del contenuto del file (non gestito)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? sof_descr { get; set; }
}
