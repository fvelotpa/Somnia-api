using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("ant_conto", "ant_codtric", "codditt", "instid")]
[Table("TTANATRIC")]
public partial class TTANATRIC
{
    [Key]
    public int instid { get; set; }

    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// conto di CG
    /// </summary>
    [Key]
    public int ant_conto { get; set; }

    /// <summary>
    /// tipo riclassificazione
    /// </summary>
    [Key]
    public short ant_codtric { get; set; }

    /// <summary>
    /// Rif. Piano conti riclassificato (dare)
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string? ant_kpcrd { get; set; }

    /// <summary>
    /// Rif. Piano conti riclassificato (avere)
    /// </summary>
    [StringLength(8)]
    [Unicode(false)]
    public string? ant_kpcra { get; set; }
}
