using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Post (accessi perrelazioni ) (SU)
/// </summary>
[PrimaryKey("spar_postid", "spar_relid")]
[Table("supostar")]
[Index("spar_postid", Name = "supostar_sur_relid")]
public partial class supostar
{
    /// <summary>
    /// id post  (globale del database azienda) con numeratore da bus (come per anagen)
    /// </summary>
    [Key]
    public int spar_postid { get; set; }

    /// <summary>
    /// cod. lista relazioni
    /// </summary>
    [Key]
    public int spar_relid { get; set; }

    /// <summary>
    /// Può fare commenti Si, No, D=Non Derogare
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string spar_cancomm { get; set; } = null!;

    /// <summary>
    /// Può dire mi piace Si, No, D=Non Derogare
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string spar_canilike { get; set; } = null!;

    /// <summary>
    /// Può modificare il file Si, No, D=Non Derogare
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string spar_canmodi { get; set; } = null!;
}
