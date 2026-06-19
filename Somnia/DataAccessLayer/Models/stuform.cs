using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Definizione struttura form studi di settore
/// </summary>
[PrimaryKey("stf_codstse", "stf_anno", "stf_panindex", "stf_pancom")]
[Table("stuform")]
public partial class stuform
{
    /// <summary>
    /// Cod. studio settore
    /// </summary>
    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string stf_codstse { get; set; } = null!;

    /// <summary>
    /// anno
    /// </summary>
    [Key]
    public short stf_anno { get; set; }

    /// <summary>
    /// N. identif. pannello (1-n = indice del tab) 0=relativa all&apos;intero studio
    /// </summary>
    [Key]
    public short stf_panindex { get; set; }

    /// <summary>
    /// codice pannello comune (macroaree) (blank per pannelli specifici dello studio)
    /// </summary>
    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string stf_pancom { get; set; } = null!;

    /// <summary>
    /// descr. del pannello (cioè del tab)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? stf_pandescr { get; set; }

    /// <summary>
    /// nome della routine di controllo dei dati del pannello
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? stf_ctrlfunc { get; set; }

    /// <summary>
    /// controlli da eseguire ad uscita del pannello
    /// </summary>
    [Unicode(false)]
    public string? stf_valida { get; set; }

    /// <summary>
    /// Flag vari
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? stf_flag { get; set; }
}
