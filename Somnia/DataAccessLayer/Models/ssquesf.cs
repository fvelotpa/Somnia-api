using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// quesiti - righe - file associati alle righe (ss)
/// </summary>
[PrimaryKey("qsf_progr", "qsf_riga", "qsf_rigaf", "codditt")]
[Table("ssquesf")]
public partial class ssquesf
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// identificativo del quesito
    /// </summary>
    [Key]
    public int qsf_progr { get; set; }

    /// <summary>
    /// riga (progr. ) della riga
    /// </summary>
    [Key]
    public int qsf_riga { get; set; }

    /// <summary>
    /// riga (progr. ) id  file associato
    /// </summary>
    [Key]
    public int qsf_rigaf { get; set; }

    /// <summary>
    /// nome cartella sul f.s. (path relativa) (id  formattato del quesito)
    /// </summary>
    [StringLength(255)]
    public string qsf_folder { get; set; } = null!;

    /// <summary>
    /// nome del file fisico sul f.s.
    /// </summary>
    [StringLength(255)]
    public string qsf_nomfile { get; set; } = null!;

    /// <summary>
    /// descrizione breve del contenuto del file (non gestito)
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? qsf_descr { get; set; }
}
