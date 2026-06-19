using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Post (mi piace) (SU)
/// </summary>
[PrimaryKey("spk_postid", "spk_riga", "spk_opnome")]
[Table("supostlk")]
[Index("spk_postid", Name = "supostlk_sur_relid")]
public partial class supostlk
{
    /// <summary>
    /// id post  (globale del database azienda) con numeratore da bus (come per anagen)
    /// </summary>
    [Key]
    public int spk_postid { get; set; }

    /// <summary>
    /// riga del dettaglio, progressivo nel id post
    /// </summary>
    [Key]
    public int spk_riga { get; set; }

    /// <summary>
    /// id operat che ha creato il post
    /// </summary>
    [Key]
    [StringLength(20)]
    [Unicode(false)]
    public string spk_opnome { get; set; } = null!;

    /// <summary>
    /// data e ora creazione delcommento (pubblicazione)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime spk_dtorlikeit { get; set; }

    /// <summary>
    /// tipo di like S=mi piace N=non mi piace F=forse, potrebbe
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string spk_valore { get; set; } = null!;
}
